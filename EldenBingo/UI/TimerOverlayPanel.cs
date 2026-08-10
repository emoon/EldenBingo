using EldenBingo.Settings;

namespace EldenBingo.UI
{
    /// <summary>
    /// The match timer, fitted to its own window and drawn centered.
    /// </summary>
    internal sealed class TimerOverlayPanel : OverlayPanel
    {
        //Solved against a literal, not the live value: the font would jump when the minus sign
        //vanishes at match start. Safe because MatchTimeToString always emits zero-padded HH:MM:SS.
        private const string ReferenceString = "-00:00:00";

        //What the classic popout's timer label reads before any room, per PopoutBoardForm.Designer.cs
        private const string BeforeAnyRoom = "00:00:00";

        private string _text = BeforeAnyRoom;

        public TimerOverlayPanel(OverlayWindowConfig config) : base(config)
        { }

        public override void SetTimerText(string text)
        {
            if (_text == text)
                return;
            _text = text;
            OnChanged();
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            if (bounds.Width < 1 || bounds.Height < 1)
                return;
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                //A clock is one line; wrapping it would also cap the measurement at the box and let
                //the bisection accept a font that does not fit
                FormatFlags = StringFormatFlags.NoWrap,
            };
            var em = Config.FontSize ?? OverlayText.SolveEm(Config, font => fits(g, font, format, bounds), bounds.Height);
            using var timerFont = OverlayText.GetFont(Config, em);
            //White, as the popout's timer label has always been
            OverlayText.Draw(g, _text, timerFont, Color.White, bounds, format, Config.ShadowOpacity, bounds.Height);
        }

        private static bool fits(Graphics g, Font font, StringFormat format, Rectangle box)
        {
            //Measured through the format it is drawn with, and against a box the shadow pass has been
            //taken out of - the shadow is ink too, and it is drawn down and to the right
            var reserved = OverlayText.ShadowOffset(box.Height);
            var size = g.MeasureString(ReferenceString, font, new SizeF(short.MaxValue, short.MaxValue), format);
            return size.Width + reserved <= box.Width && size.Height + reserved <= box.Height;
        }
    }
}
