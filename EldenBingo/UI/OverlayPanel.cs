using EldenBingo.Net;
using EldenBingo.Settings;
using EldenBingoCommon;

namespace EldenBingo.UI
{
    /// <summary>
    /// The content of one overlay window. Owner-drawn into the window's surface, and it never touches
    /// the window's geometry - a roster change or a value change re-fits inside the fixed box.
    /// </summary>
    internal abstract class OverlayPanel : IDisposable
    {
        private Client? _client;

        protected OverlayPanel(OverlayWindowConfig config)
        {
            Config = config;
        }

        public static OverlayPanel Create(OverlayWindowConfig config, OverlayWindowForm host)
        {
            return config.Panel switch
            {
                BoardPanelConfig => new BoardOverlayPanel(config, host),
                ScoresPanelConfig => new ScoresOverlayPanel(config),
                NamesPanelConfig => new NamesOverlayPanel(config),
                TimerPanelConfig => new TimerOverlayPanel(config),
                _ => throw new NotSupportedException($"No overlay panel for {config.Panel.Type}"),
            };
        }

        /// <summary>Raised when what the panel would draw has changed. Can arrive on any thread.</summary>
        public event EventHandler? Changed;

        protected OverlayWindowConfig Config { get; }

        public Client? Client
        {
            get { return _client; }
            set
            {
                //Ordered as ClientUserControl does it
                if (_client != value)
                {
                    if (_client != null)
                        RemoveClientListeners();
                    _client = value;
                    ClientChanged();
                    if (_client != null)
                        AddClientListeners();
                }
            }
        }

        /// <summary>The match timer string, pushed from the one clock in <see cref="LobbyControl"/>.</summary>
        public virtual void SetTimerText(string text)
        { }

        /// <summary>Handed over once at spawn, so a mid-match window is not blank until the next packet.</summary>
        public virtual void SeedScores(TeamScore[] scores)
        { }

        /// <summary>
        /// One fill over the whole rect before the panel draws. The board, opaque with its own shadow,
        /// overrides it away: wiring either knob into <see cref="BingoControl"/> would edit a path the popout shares.
        /// </summary>
        protected virtual Color? Background => Config.Background;

        public void Draw(Graphics g, Rectangle bounds)
        {
            if (Background is Color background && background.A > 0)
            {
                using var brush = new SolidBrush(background);
                g.FillRectangle(brush, bounds);
            }
            DrawContent(g, bounds);
        }

        protected abstract void DrawContent(Graphics g, Rectangle bounds);

        protected virtual void AddClientListeners()
        { }

        protected virtual void ClientChanged()
        { }

        protected virtual void RemoveClientListeners()
        { }

        protected void OnChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public virtual void Dispose()
        { }
    }
}
