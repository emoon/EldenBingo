using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace EldenBingo.Util
{
    /// <summary>
    /// The Win32 an overlay window needs and WinForms does not offer. The pixels reach the compositor
    /// as a bitmap, not through WM_PAINT, which is what lets per-pixel alpha survive.
    /// </summary>
    internal static class LayeredWindowHelper
    {
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WM_GETMINMAXINFO = 0x0024;

        private const int GWL_EXSTYLE = -20;
        private const int ULW_ALPHA = 0x00000002;
        private const byte AC_SRC_OVER = 0x00;
        private const byte AC_SRC_ALPHA = 0x01;

        [StructLayout(LayoutKind.Sequential)]
        private struct BLENDFUNCTION
        {
            public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X, Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE
        {
            public int cx, cy;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved, ptMaxSize, ptMaxPosition, ptMinTrackSize, ptMaxTrackSize;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, IntPtr pptDst,
            ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObj);

        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObj);

        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hDC);

        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        /// <summary>
        /// Floors <see cref="WM_GETMINMAXINFO"/> at one pixel: Windows otherwise holds a window at
        /// <c>SM_CXMINTRACK</c> - 153px measured - so a saved 60px names column restores nearly three times too wide.
        /// </summary>
        public static void FloorMinimumTrackSize(IntPtr lParam)
        {
            var info = Marshal.PtrToStructure<MINMAXINFO>(lParam);
            info.ptMinTrackSize = new POINT { X = 1, Y = 1 };
            Marshal.StructureToPtr(info, lParam, false);
        }

        /// <summary>
        /// Click-through: WS_EX_TRANSPARENT skips hit-testing entirely, so a click passes however opaque
        /// the pixel is - the layered surface's own alpha test only lets one through where alpha is 0.
        /// </summary>
        public static void SetClickThrough(IntPtr hwnd, bool clickThrough)
        {
            var style = GetWindowLong(hwnd, GWL_EXSTYLE);
            var updated = clickThrough ? style | WS_EX_TRANSPARENT : style & ~WS_EX_TRANSPARENT;
            if (updated != style)
                SetWindowLong(hwnd, GWL_EXSTYLE, updated);
        }

        /// <summary>
        /// Bakes opacity into the surface, not the blend's constant alpha or Form.Opacity: both are
        /// composition-stage, downstream of the surface a window capture reads, so OBS never sees them.
        /// </summary>
        public static void ApplyOpacity(Bitmap surface, float opacity)
        {
            var scale = Math.Clamp(opacity, 0f, 1f);
            if (scale >= 1f)
                return;
            var scaled = new byte[256];
            for (int i = 0; i < scaled.Length; ++i)
                scaled[i] = (byte)Math.Round(i * scale);

            var data = surface.LockBits(new Rectangle(Point.Empty, surface.Size), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
            try
            {
                unsafe
                {
                    //Premultiplied, so scaling all four channels by one factor is the same color at a lower
                    //alpha: a 40% background at 50% opacity composites at 20%
                    var row = (byte*)data.Scan0;
                    var bytesPerRow = data.Width * 4;
                    for (int y = 0; y < data.Height; ++y, row += data.Stride)
                    {
                        for (int x = 0; x < bytesPerRow; ++x)
                            row[x] = scaled[row[x]];
                    }
                }
            }
            finally
            {
                surface.UnlockBits(data);
            }
        }

        /// <summary>
        /// Pushes a premultiplied 32bpp ARGB surface onto a <see cref="WS_EX_LAYERED"/> window,
        /// resizing it to the surface. Exclusive with a transparency key on the same window.
        /// </summary>
        public static void Push(IntPtr hwnd, Bitmap surface)
        {
            var screenDc = GetDC(IntPtr.Zero);
            var memDc = CreateCompatibleDC(screenDc);
            var hBitmap = IntPtr.Zero;
            var old = IntPtr.Zero;
            try
            {
                //Inside the try: GetHbitmap throws under GDI pressure, and a throw above it would
                //leak both DCs - the screen one system-wide - on a per-frame path
                hBitmap = surface.GetHbitmap(Color.FromArgb(0));
                old = SelectObject(memDc, hBitmap);
                var size = new SIZE { cx = surface.Width, cy = surface.Height };
                var srcLoc = new POINT();
                var blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    //Composition-stage, so OBS never sees it (#21) - the overlay's own opacity is
                    //baked into the surface's alpha instead
                    SourceConstantAlpha = 255,
                    AlphaFormat = AC_SRC_ALPHA,
                };
                //A null destination point leaves the window where it is, so a push can never race
                //with a drag and snap the window back to a stale position
                if (!UpdateLayeredWindow(hwnd, screenDc, IntPtr.Zero, ref size, memDc, ref srcLoc, 0, ref blend, ULW_ALPHA))
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }
            finally
            {
                SelectObject(memDc, old);
                DeleteObject(hBitmap);
                DeleteDC(memDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
        }
    }
}
