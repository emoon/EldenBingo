using EldenBingo.Settings;
using EldenBingoCommon;
using Neto.Shared;

namespace EldenBingo.UI
{
    /// <summary>
    /// A column of team rows on <see cref="ScoreboardControl.ScoreboardRowControl"/>'s own row
    /// metric, so two list windows at the same height and row count align with no extra machinery.
    /// </summary>
    internal abstract class ListOverlayPanel : OverlayPanel
    {
        private TeamScore[] _scores = [];

        protected ListOverlayPanel(OverlayWindowConfig config) : base(config)
        { }

        /// <summary>Reserved slots, in order; null follows the live roster.</summary>
        protected abstract int[]? Teams { get; }

        /// <summary>Rotate90 exchanges the solve's axes and nothing else.</summary>
        protected virtual bool Rotated => false;

        /// <summary>
        /// One row, in row-local coordinates - already rotated when <see cref="Rotated"/>. The rect
        /// is a square high, <paramref name="rowH"/> a whole row with its gap; the shadow scales by rowH.
        /// </summary>
        protected abstract void DrawRow(Graphics g, RectangleF row, TeamScore team, Font font, int rowH);

        public override void SeedScores(TeamScore[] scores)
        {
            _scores = scores;
        }

        protected override void AddClientListeners()
        {
            Client!.AddListener<ServerScoreboardUpdate>(scoreboardUpdate);
        }

        protected override void RemoveClientListeners()
        {
            Client!.RemoveListener<ServerScoreboardUpdate>(scoreboardUpdate);
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            if (bounds.Width < 1 || bounds.Height < 1)
                return;
            var rows = rowTeams();
            var box = Rotated ? bounds.Width : bounds.Height;
            //Height-only, and never width-aware: fitting the longest name would diverge two windows'
            //fonts and drift their last rows apart. Names clip instead.
            var em = Config.FontSize ?? OverlayText.SolveEm(Config, font => rows.Length * rowHeight(font) <= box, box);
            using var font = OverlayText.GetFont(Config, em);
            var squareHeight = ScoreboardControl.ScoreboardRowControl.SquareSize(font).Height;
            var rowH = rowHeight(font);

            for (int i = 0; i < rows.Length; ++i)
            {
                var offset = i * rowH;
                //A box too short for its rows clips the surplus off the end rather than overlapping
                if (offset + squareHeight > box)
                    break;
                if (rows[i] is not TeamScore team)
                    continue;
                if (Rotated)
                {
                    var state = g.Save();
                    g.TranslateTransform(bounds.X + offset, bounds.Bottom);
                    g.RotateTransform(-90f);
                    DrawRow(g, new RectangleF(0, 0, bounds.Height, squareHeight), team, font, rowH);
                    g.Restore(state);
                }
                else
                {
                    DrawRow(g, new RectangleF(bounds.X, bounds.Y + offset, bounds.Width, squareHeight), team, font, rowH);
                }
            }
        }

        public override void Dispose()
        {
            //Nulling the client is what unsubscribes
            Client = null;
        }

        private static int rowHeight(Font font)
        {
            return ScoreboardControl.ScoreboardRowControl.SquareSize(font).Height + ScoreboardControl.RowPaddingBottom;
        }

        /// <summary>
        /// The two-row floor is <see cref="ScoreboardControl"/>'s own. Reserved slots hold a fixed
        /// screen position for the whole match; a team that has not joined leaves its slot blank.
        /// </summary>
        private TeamScore?[] rowTeams()
        {
            var scores = _scores;
            if (Teams is not int[] teams)
            {
                var live = new TeamScore?[Math.Max(2, scores.Length)];
                for (int i = 0; i < scores.Length; ++i)
                    live[i] = scores[i];
                return live;
            }
            var reserved = new TeamScore?[teams.Length];
            for (int i = 0; i < teams.Length; ++i)
                reserved[i] = scoreFor(scores, teams[i]);
            return reserved;
        }

        private static TeamScore? scoreFor(TeamScore[] scores, int team)
        {
            foreach (var score in scores)
            {
                if (score.Team == team)
                    return score;
            }
            return null;
        }

        private void scoreboardUpdate(ClientModel? _, ServerScoreboardUpdate update)
        {
            _scores = update.Scoreboard;
            OnChanged();
        }
    }
}
