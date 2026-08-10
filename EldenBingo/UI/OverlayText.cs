using System.Drawing.Drawing2D;
using EldenBingo.Settings;

namespace EldenBingo.UI
{
    /// <summary>
    /// The look machinery every overlay panel shares: the font a box solves to, and the drop shadow
    /// <see cref="BingoControl"/> already draws under every text run it paints.
    /// </summary>
    internal static class OverlayText
    {
        private const int SolveIterations = 20;

        //Large enough that the outline's bounds round cleanly; the ratio it is divided down to is
        //what gets cached, and an em scales the glyph linearly
        private const float ProbeEm = 100f;

        private static readonly Dictionary<(string Family, FontStyle Style), (float Top, float Height)> _digitBoxes = new();

        //Keyed by the name asked for, not the one that came back, so a miss is not re-attempted either
        private static readonly Dictionary<string, FontFamily> _families = new(StringComparer.Ordinal);

        //SystemFonts.DefaultFont builds a fresh Font per call, and every one of them has a finalizer
        private static readonly FontFamily _defaultFamily = SystemFonts.DefaultFont.FontFamily;

        /// <summary>
        /// Family and style from the config or the bingo settings, the em verbatim: GetFontFromSettings
        /// would rescale a just-fitted size by BingoFontSize / 12, and drop it when BingoFont is blank.
        /// </summary>
        public static Font GetFont(OverlayWindowConfig config, float em)
        {
            return new Font(resolveFamily(config), Math.Max(0.01f, em), resolveStyle(config));
        }

        /// <summary>
        /// The family a config solves to: its own font name, else the bingo font, else the default.
        /// Cached, because it runs twice per panel per render - once for SolveEm, once for GetFont.
        /// </summary>
        private static FontFamily resolveFamily(OverlayWindowConfig config)
        {
            var name = config.FontFamily;
            if (string.IsNullOrWhiteSpace(name))
                name = Properties.Settings.Default.BingoFont;
            if (string.IsNullOrWhiteSpace(name))
                return _defaultFamily;
            lock (_families)
            {
                if (!_families.TryGetValue(name, out var family))
                {
                    family = lookupFamily(name);
                    _families[name] = family;
                }
                return family;
            }
        }

        private static FontFamily lookupFamily(string name)
        {
            try
            {
                var family = new FontFamily(name);
                if (family.Name == name)
                    return family;
                family.Dispose();
            }
            catch (ArgumentException)
            {
                //Font was not found
            }
            return _defaultFamily;
        }

        private static FontStyle resolveStyle(OverlayWindowConfig config)
        {
            return config.FontStyle ?? (FontStyle)Properties.Settings.Default.BingoFontStyle;
        }

        /// <summary>
        /// The largest em that still fits, by bisection - the list panels' row height is piecewise, not
        /// invertible, so no closed form. Unquantized: a 1px drag moves the font by a hair.
        /// </summary>
        public static float SolveEm(OverlayWindowConfig config, Func<Font, bool> fits, float maxEm)
        {
            var family = resolveFamily(config);
            var style = resolveStyle(config);
            float lo = 0.01f, hi = Math.Max(0.02f, maxEm);
            for (int i = 0; i < SolveIterations; ++i)
            {
                var mid = (lo + hi) * 0.5f;
                using var probe = new Font(family, mid, style);
                if (fits(probe))
                    lo = mid;
                else
                    hi = mid;
            }
            return lo;
        }

        /// <summary>
        /// <paramref name="boxH"/> is the row height on the list panels and the window height on the
        /// timer - the square-text rule at <see cref="BingoControl"/>:1364, not the status string's.
        /// </summary>
        public static int ShadowOffset(int boxH)
        {
            return Math.Max(1, 1 + boxH / 120);
        }

        /// <summary>
        /// A 0-100 look knob as an alpha byte. The shadow and the window background are both a
        /// percentage on the config and in the manager, so the rounding is written once.
        /// </summary>
        public static int Alpha(int percent)
        {
            return Math.Clamp((int)Math.Round(percent * 2.55f, MidpointRounding.AwayFromZero), 0, 255);
        }

        /// <summary>
        /// The knob position an alpha byte sits at - not a round trip, 200 comes back as 78, which is
        /// 199 - kept beside <see cref="Alpha"/> so no caller open-codes it and forgets it is lossy.
        /// </summary>
        public static int Percent(int alpha)
        {
            return Math.Clamp((int)Math.Round(alpha / 2.55f, MidpointRounding.AwayFromZero), 0, 100);
        }

        /// <summary>
        /// The board's shadow idiom on GDI+: the same string twice, offset. ShadowOpacity 0 draws no
        /// shadow and 50 is the alpha 128 <see cref="BingoControl"/> already uses.
        /// </summary>
        public static void Draw(Graphics g, string text, Font font, Color color, RectangleF rect,
            StringFormat format, int shadowOpacity, int boxH)
        {
            var alpha = Alpha(shadowOpacity);
            if (alpha > 0)
            {
                var offset = ShadowOffset(boxH);
                var shadowRect = rect;
                shadowRect.Offset(offset, offset);
                using var shadowBrush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
                g.DrawString(text, font, shadowBrush, shadowRect, format);
            }
            using var brush = new SolidBrush(color);
            g.DrawString(text, font, brush, rect, format);
        }

        /// <summary>
        /// The counter, centered on its glyphs, not the line box GDI+ centers: Lucida's is top-heavy,
        /// and a digit sat 10 px high in a 63 px square. Digits only - names' ink moves with descenders.
        /// </summary>
        public static void DrawDigits(Graphics g, string text, Font font, Color color, RectangleF box,
            int shadowOpacity, int boxH)
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = StringAlignment.Center,
                //Near, not Center - the offset below does the centering, and Center would apply the
                //line-box rule on top of it
                LineAlignment = StringAlignment.Near,
            };
            var (top, height) = digitBox(font.FontFamily, font.Style);
            var em = emPixels(g, font);
            //Tall enough that the single line is never clipped out of its own layout box
            var rect = new RectangleF(box.X, box.Y + (box.Height - height * em) / 2f - top * em,
                box.Width, font.GetHeight(g) * 2f);
            Draw(g, text, font, color, rect, format, shadowOpacity, boxH);
        }

        private static float emPixels(Graphics g, Font font)
        {
            var family = font.FontFamily;
            //Off the rendered line height rather than the point size, so it follows the surface's DPI
            return font.GetHeight(g) * family.GetEmHeight(font.Style) / family.GetLineSpacing(font.Style);
        }

        /// <summary>
        /// A digit's ink box in em units - top offset and height. Read off the outline, cap height not
        /// being on <see cref="FontFamily"/>, and cached: a path per row per repaint is not worth a constant.
        /// </summary>
        private static (float Top, float Height) digitBox(FontFamily family, FontStyle style)
        {
            var key = (family.Name, style);
            lock (_digitBoxes)
            {
                if (_digitBoxes.TryGetValue(key, out var cached))
                    return cached;
                using var path = new GraphicsPath();
                using var format = new StringFormat(StringFormatFlags.NoWrap) { LineAlignment = StringAlignment.Near };
                path.AddString("0", family, (int)style, ProbeEm, PointF.Empty, format);
                var bounds = path.GetBounds();
                var box = (bounds.Y / ProbeEm, bounds.Height / ProbeEm);
                _digitBoxes[key] = box;
                return box;
            }
        }
    }
}
