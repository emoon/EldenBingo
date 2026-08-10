using EldenBingo.Settings;
using EldenBingoCommon;

namespace EldenBingo.UI
{
    /// <summary>
    /// The standings: <see cref="ScoreboardControl.ScoreboardRowControl"/>'s row - counter square
    /// then team name - repainted through GDI+, the only text path the alpha substrate can use.
    /// </summary>
    internal sealed class ScoresOverlayPanel : ListOverlayPanel
    {
        private readonly ScoresPanelConfig _panel;

        public ScoresOverlayPanel(OverlayWindowConfig config) : base(config)
        {
            _panel = (ScoresPanelConfig)config.Panel;
        }

        protected override int[]? Teams => _panel.Teams;

        protected override void DrawRow(Graphics g, RectangleF row, TeamScore team, Font font, int rowH)
        {
            var squareSize = ScoreboardControl.ScoreboardRowControl.SquareSize(font);
            var offsetX = Convert.ToInt32(row.Height * ScoreboardControl.ScoreboardRowControl.SquareXOffset);
            var square = new RectangleF(row.X + offsetX, row.Y, squareSize.Width, row.Height);
            if (_panel.ColorFill)
            {
                using var brush = new SolidBrush(BingoConstants.GetTeamColor(team.Team));
                g.FillRectangle(brush, square);
                using var pen = new Pen(Color.FromArgb(96, 0, 0, 0));
                g.DrawRectangle(pen, square.X, square.Y, square.Width - 1, square.Height - 1);
            }
            //White either way - the name beside it already carries the team color. Filled, the counter
            //sits on its own opaque square and needs no shadow; unfilled, it takes the shadow instead.
            OverlayText.DrawDigits(g, team.Score.ToString(), font, Color.White, square,
                _panel.ColorFill ? 0 : Config.ShadowOpacity, rowH);

            if (!_panel.ShowName)
                return;
            var nameX = square.Right + ScoreboardControl.ScoreboardRowControl.NameTextMarginLeft;
            using var nameFormat = new StringFormat(StringFormatFlags.NoWrap)
            {
                LineAlignment = StringAlignment.Center,
                //Overlong names clip mid-glyph, exactly as the row does today - no ellipsis
                Trimming = StringTrimming.None,
            };
            OverlayText.Draw(g, team.Name, font, BingoConstants.GetTeamColorBright(team.Team),
                new RectangleF(nameX, row.Y, Math.Max(0, row.Right - nameX), row.Height), nameFormat, Config.ShadowOpacity, rowH);
        }
    }
}
