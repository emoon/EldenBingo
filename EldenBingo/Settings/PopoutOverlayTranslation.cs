using EldenBingo.UI;
using Neto.Shared;

namespace EldenBingo.Settings
{
    /// <summary>
    /// The hand-over from the classic popout: its composite re-cut into the three windows that
    /// draw its parts, each placed on the pixels the popout's own layout put them on.
    /// </summary>
    internal static class PopoutOverlayTranslation
    {
        /// <summary>
        /// Whether the popout has ever been placed - all four geometry settings ship at the -1
        /// sentinel, and adopting an untouched one would spawn three windows for a feature never opened.
        /// </summary>
        public static bool HasSavedLayout =>
            Properties.Settings.Default.PopoutLocationX > -1 ||
            Properties.Settings.Default.PopoutLocationY > -1 ||
            Properties.Settings.Default.PopoutSizeX > -1 ||
            Properties.Settings.Default.PopoutSizeY > -1;

        public static OverlayWindowConfig[] Translate(Client? client, ScoreboardControl scoreboard, int[] activeTeams)
        {
            var regions = PopoutBoardForm.Measure(client, scoreboard, activeTeams);
            //Seeded against the list as it grows, exactly as three separate spawns would name them
            var configs = new List<OverlayWindowConfig>();
            configs.Add(place(configs, new BoardPanelConfig(), regions.Board));
            configs.Add(place(configs, new ScoresPanelConfig(), regions.Scores));
            configs.Add(place(configs, new TimerPanelConfig(), regions.Timer));
            return configs.ToArray();
        }

        private static OverlayWindowConfig place(List<OverlayWindowConfig> soFar, OverlayPanelConfig panel, Rectangle bounds)
        {
            return new OverlayWindowConfig(panel, OverlayWindowConfig.SeedName(panel.Type, soFar))
            {
                Location = bounds.Location,
                Size = bounds.Size,
                //The popout's opacity was one window-wide LWA_ALPHA, so each window inherits it whole.
                //Background stays null: the popout's chroma key is just transparency on the alpha substrate.
                Opacity = Properties.Settings.Default.PopoutOpacity,
                Open = true,
            };
        }

        private static OverlayWindowConfig place(List<OverlayWindowConfig> soFar, OverlayPanelConfig panel, PopoutBoardForm.PopoutRegion region)
        {
            var config = place(soFar, panel, region.Bounds);
            //Pinned, not fit-to-box: the popout scales these fonts off the board's width, not the text's
            //own box, so the solve would land elsewhere - and pinning keeps them put across resizes.
            config.FontFamily = region.FontFamily;
            config.FontStyle = region.FontStyle;
            config.FontSize = region.FontSize;
            //Neither region casts one today - ScoreboardRowControl paints its row flat and the timer
            //is a plain Label - so the panels' default 50 would be new ink the popout never drew
            config.ShadowOpacity = 0;
            return config;
        }
    }
}
