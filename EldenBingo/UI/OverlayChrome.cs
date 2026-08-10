using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace EldenBingo.UI
{
    /// <summary>
    /// What a chrome button does. Move, Resize and Opacity are held for the length of a drag, so
    /// "a gesture in progress" is a comparison against <see cref="None"/>; Close and Gear fire once.
    /// </summary>
    internal enum MouseAction { None, Move, Resize, Opacity, Close, Gear }

    /// <summary>
    /// The hover-revealed buttons on an overlay window, painted into the surface - the layered
    /// substrate hosts no child controls - with the classic popout's icons, tooltips and actions.
    /// </summary>
    internal static class OverlayChrome
    {
        //The classic panel's button box, and the size of the PNGs inside it
        private const int MaxButtonSize = 32;
        private const int IconSize = 30;

        //What a resize gesture paints, so the box being sized is visible at all. The popout floods its
        //BackColor with this same color, opaque (PopoutBoardForm.cs:263); here it draws at half alpha.
        public static readonly Color ResizeBackdrop = Color.FromArgb(0, 0, 30);

        //Field and glyph of the four shipped icons, matched by the gear because no art ships for it
        private static readonly Color FieldColor = Color.FromArgb(0x76, 0x6E, 0x61);
        private static readonly Color GlyphColor = Color.FromArgb(0x00, 0x00, 0x3C);

        //Left to right as _buttonPanel docks them, with the gear added before close. Never disposed:
        //one set serves every overlay window, and the classic popout holds its own instances.
        private static readonly (Image Icon, MouseAction Action, string Tooltip)[] Buttons = buildButtons();

        /// <summary>
        /// Paints over the top strip of the box and reserves nothing, so a 200x60 timer still solves
        /// its font against 60px.
        /// </summary>
        public static void Draw(Graphics g, Rectangle bounds)
        {
            var size = buttonSize(bounds);
            if (size < 1)
                return;
            var interpolation = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            for (int i = 0; i < Buttons.Length; ++i)
            {
                var rect = buttonRect(bounds, i, size);
                //Only the shrink resamples: at full size these are the PictureBox's own pixels, so
                //classic and new overlays cannot visibly diverge
                if (size >= IconSize)
                    g.DrawImageUnscaled(Buttons[i].Icon, rect.X, rect.Y);
                else
                    g.DrawImage(Buttons[i].Icon, rect.X, rect.Y, size, size);
            }
            g.InterpolationMode = interpolation;
        }

        /// <summary>
        /// Which button is under a point, or <see cref="MouseAction.None"/>. This is the one genuinely
        /// new part: a click is sorted here instead of arriving from the PictureBox that was hit.
        /// </summary>
        public static MouseAction HitTest(Rectangle bounds, Point point)
        {
            var size = buttonSize(bounds);
            if (size < 1)
                return MouseAction.None;
            for (int i = 0; i < Buttons.Length; ++i)
            {
                if (buttonRect(bounds, i, size).Contains(point))
                    return Buttons[i].Action;
            }
            return MouseAction.None;
        }

        /// <summary>
        /// Tooltips matter more here than on classic: there are five buttons and the size rule can
        /// shrink the icons to the point of guessing.
        /// </summary>
        public static string Tooltip(MouseAction action)
        {
            foreach (var button in Buttons)
            {
                if (button.Action == action)
                    return button.Tooltip;
            }
            return string.Empty;
        }

        /// <summary>
        /// One expression rather than layout logic, and it leaves nothing unreachable: five buttons
        /// still fit across a legitimately 60px-wide rotated names column.
        /// </summary>
        private static int buttonSize(Rectangle bounds)
        {
            return Math.Min(MaxButtonSize, Math.Min(bounds.Width / Buttons.Length, bounds.Height));
        }

        //Right-anchored on the top edge, in classic's order
        private static Rectangle buttonRect(Rectangle bounds, int index, int size)
        {
            return new Rectangle(bounds.Right - size * (Buttons.Length - index), bounds.Top, size, size);
        }

        private static (Image, MouseAction, string)[] buildButtons()
        {
            var resources = new ComponentResourceManager(typeof(PopoutBoardForm));
            Image shipped(string name) => (Image)resources.GetObject(name)!;
            return new (Image, MouseAction, string)[]
            {
                (shipped("_moveButton.Image"), MouseAction.Move, "Move"),
                (shipped("_resizeButton.Image"), MouseAction.Resize, "Resize"),
                (shipped("_opacityButton.Image"), MouseAction.Opacity, "Opacity"),
                (drawGear(), MouseAction.Gear, "Settings"),
                (shipped("_closeButton.Image"), MouseAction.Close, "Close"),
            };
        }

        /// <summary>
        /// The gear, drawn in the shipped palette because no fifth icon ships. Opaque over the whole
        /// tile like the other four, so it reads over any scene.
        /// </summary>
        private static Image drawGear()
        {
            var icon = new Bitmap(IconSize, IconSize);
            using var g = Graphics.FromImage(icon);
            g.Clear(FieldColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var glyph = new SolidBrush(GlyphColor);
            using var bore = new SolidBrush(FieldColor);
            g.TranslateTransform(IconSize / 2f, IconSize / 2f);
            for (int tooth = 0; tooth < 8; ++tooth)
            {
                g.FillRectangle(glyph, -2.5f, -12f, 5f, 6f);
                g.RotateTransform(45f);
            }
            g.FillEllipse(glyph, -8f, -8f, 16f, 16f);
            g.FillEllipse(bore, -3.5f, -3.5f, 7f, 7f);
            return icon;
        }
    }
}
