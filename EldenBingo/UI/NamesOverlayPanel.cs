using EldenBingo.Settings;
using EldenBingoCommon;

namespace EldenBingo.UI
{
    /// <summary>
    /// One team name per row: brightened team color, or white on a full-width bar of the team's color.
    /// The pairing is fixed: flat brightening, not a lerp to white, makes bright-on-fill a low-contrast trap.
    /// </summary>
    internal sealed class NamesOverlayPanel : ListOverlayPanel
    {
        private readonly NamesPanelConfig _panel;

        public NamesOverlayPanel(OverlayWindowConfig config) : base(config)
        {
            _panel = (NamesPanelConfig)config.Panel;
        }

        protected override int[]? Teams => _panel.Teams;

        protected override bool Rotated => _panel.Rotation == Rotation.Rotate90;

        protected override void DrawRow(Graphics g, RectangleF row, TeamScore team, Font font, int rowH)
        {
            if (_panel.ColorFill)
            {
                using var brush = new SolidBrush(BingoConstants.GetTeamColor(team.Team));
                g.FillRectangle(brush, row);
            }
            var margin = ScoreboardControl.ScoreboardRowControl.NameTextMarginLeft;
            using var format = new StringFormat(StringFormatFlags.NoWrap)
            {
                //Rotated, Near is the column's reading start: centering an overlong name clips both
                //ends where starting at the edge clips only the far one, as an upright name does
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None,
            };
            var color = _panel.ColorFill ? Color.White : BingoConstants.GetTeamColorBright(team.Team);
            //Left margin only, running to the far edge, so a name clips exactly where it would on a
            //scoreboard row rather than seven pixels earlier
            OverlayText.Draw(g, team.Name, font, color,
                new RectangleF(row.X + margin, row.Y, Math.Max(0, row.Width - margin), row.Height),
                format, Config.ShadowOpacity, rowH);
        }
    }
}
