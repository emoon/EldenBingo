using EldenBingo.Net;
using EldenBingo.Settings;
using EldenBingoCommon;

namespace EldenBingo.UI
{
    /// <summary>
    /// Owns the overlay windows and the manager that configures them. Feature-owned rather than part
    /// of the lobby, which the whole lifecycle needs only three things from: the connection, the
    /// scoreboard a new window is seeded from, and the teams a popout layout is translated against.
    /// </summary>
    internal sealed class OverlaysController
    {
        private readonly ScoreboardControl _scoreboardControl;
        private readonly BingoControl _bingoControl;
        private readonly List<OverlayWindowForm> _overlays = new();
        private OverlaysManagerForm? _manager;

        /// <summary>
        /// Raised when an overlay window opens or closes, so the manager's ticks follow a window
        /// closed by its own chrome rather than by the list.
        /// </summary>
        public event EventHandler? OverlaysChanged;

        //The two controls rather than what they currently hold: both move at runtime, and the reads
        //happen when a window spawns or a layout is adopted, which is long after this
        public OverlaysController(ScoreboardControl scoreboardControl, BingoControl bingoControl)
        {
            _scoreboardControl = scoreboardControl;
            _bingoControl = bingoControl;
        }

        //Assigned rather than taken at construction: the lobby has no client until the main form
        //hands it one, which is after the controls it is built from exist
        public Client? Client { get; set; }

        /// <summary>
        /// Spawns a new overlay of this panel type, on screen immediately with a name already
        /// seeded. Adding the entry to the library is what persists the spawn.
        /// </summary>
        public OverlayWindowConfig OpenOverlayWindow(PanelType type)
        {
            var library = OverlayConfigJsonHelper.Configs;
            //Off the open count rather than the library's, which only ever grows: eight saved-but-closed
            //overlays would otherwise put the next spawn 320px further down a desktop it has to fit on
            var cascade = 40 * (_overlays.Count % 8);
            var config = new OverlayWindowConfig(OverlayPanelConfig.Create(type), OverlayWindowConfig.SeedName(type, library))
            {
                Location = new Point(200 + cascade, 200 + cascade),
                //The two list sizes are the pair that aligns: same height, so their rows line up
                Size = type switch
                {
                    PanelType.Timer => new Size(360, 120),
                    PanelType.Scores => new Size(330, 380),
                    PanelType.Names => new Size(240, 380),
                    _ => new Size(480, 320),
                },
                Open = true,
            };
            OverlayConfigJsonHelper.Configs = library.Append(config).ToArray();
            showOverlay(config);
            return config;
        }

        /// <summary>
        /// The one overlay configuration surface, modeless and single: the toolbar button and every
        /// overlay's gear route here, the gear passing its own overlay so it arrives pre-selected.
        /// </summary>
        public void OpenOverlaysManager(OverlayWindowConfig? select = null)
        {
            adoptPopoutLayout();
            if (_manager == null)
            {
                _manager = new OverlaysManagerForm(this);
                _manager.FormClosed += (o, e) => _manager = null;
                //The main window rather than the lobby's own form: that tab page is out of the tab
                //control whenever no room is joined, so there are stretches where it has no form
                _manager.Show(MainForm.Instance);
            }
            if (select != null)
                _manager.SelectOverlay(select);
            _manager.Activate();
        }

        /// <summary>
        /// The first manager open adopts a saved popout layout into an empty library. Marked on the
        /// open, not the adoption: a library the streamer has since emptied stays empty.
        /// </summary>
        private void adoptPopoutLayout()
        {
            if (Properties.Settings.Default.OverlaysAdoptedFromPopout)
                return;
            Properties.Settings.Default.OverlaysAdoptedFromPopout = true;
            Properties.Settings.Default.Save();
            if (OverlayConfigJsonHelper.Configs.Length > 0 || !PopoutOverlayTranslation.HasSavedLayout)
                return;
            var configs = PopoutOverlayTranslation.Translate(Client, _scoreboardControl, _bingoControl.ActiveTeams);
            OverlayConfigJsonHelper.Configs = configs;
            foreach (var config in configs)
                showOverlay(config);
        }

        /// <summary>
        /// Ticking a saved overlay in the manager. Opening is what sets the flag, so a library entry
        /// records how the streamer left it rather than how the app shut down.
        /// </summary>
        public void OpenOverlay(OverlayWindowConfig config)
        {
            if (findOverlay(config) != null)
                return;
            config.Open = true;
            OverlayConfigJsonHelper.Save();
            showOverlay(config);
        }

        /// <summary>
        /// Unticking one. Not off FormClosed, for the same reason the chrome's close button is not:
        /// a clean application exit would flip the whole library closed.
        /// </summary>
        public void CloseOverlay(OverlayWindowConfig config)
        {
            config.Open = false;
            OverlayConfigJsonHelper.Save();
            findOverlay(config)?.Close();
        }

        /// <summary>
        /// Throws a saved overlay away for good. The library rewrite is the only write: persisting the
        /// entry's Open flag first would be a wasted pass over a file the next line replaces.
        /// </summary>
        public void DeleteOverlay(OverlayWindowConfig config)
        {
            findOverlay(config)?.Close();
            OverlayConfigJsonHelper.Configs = OverlayConfigJsonHelper.Configs.Where(c => c != config).ToArray();
        }

        /// <summary>
        /// Whether this saved overlay has a window right now, which is what the manager's tick and
        /// graying read - not the saved Open flag, which records only how the streamer left it.
        /// </summary>
        public bool IsOverlayOpen(OverlayWindowConfig config)
        {
            return findOverlay(config) != null;
        }

        /// <summary>Pushes a config the manager has just edited onto its window, if it has one.</summary>
        public void ApplyOverlayConfig(OverlayWindowConfig config)
        {
            findOverlay(config)?.ApplyConfig();
        }

        private OverlayWindowForm? findOverlay(OverlayWindowConfig config)
        {
            return _overlays.FirstOrDefault(o => o.Config == config);
        }

        /// <summary>
        /// Reopens the saved layout at app launch, before any room is joined: an OBS source re-binds
        /// by title as soon as the windows are back. Off by default - nothing opens unasked.
        /// </summary>
        public void RestoreOverlays()
        {
            if (!Properties.Settings.Default.RestoreOverlaysOnStartup)
                return;
            foreach (var config in OverlayConfigJsonHelper.Configs.Where(c => c.Open))
                showOverlay(config);
        }

        /// <summary>
        /// The match timer, pushed rather than subscribed to: it is a label the lobby derives on a
        /// 50ms tick, not a packet a panel could listen for.
        /// </summary>
        public void SetTimerText(string text)
        {
            foreach (var overlay in _overlays)
                overlay.SetTimerText(text);
        }

        /// <summary>
        /// Setting the client is the whole of live updates - the panels subscribe to their own
        /// packets - which is why this scales to N windows with no distribution mechanism.
        /// </summary>
        private void showOverlay(OverlayWindowConfig config)
        {
            var overlay = new OverlayWindowForm(config);
            //Before the client, so a packet that lands while this window is subscribing is not
            //overwritten by the older scores it was seeded with
            overlay.SeedScores(_scoreboardControl.LastScores);
            overlay.Client = Client;
            overlay.SettingsRequested += (o, e) => OpenOverlaysManager(config);
            overlay.FormClosed += (o, e) =>
            {
                _overlays.Remove(overlay);
                OverlaysChanged?.Invoke(this, EventArgs.Empty);
            };
            _overlays.Add(overlay);
            overlay.Show();
            OverlaysChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
