using EldenBingo.Net;
using EldenBingo.Settings;
using EldenBingo.Util;
using EldenBingoCommon;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace EldenBingo.UI
{
    /// <summary>
    /// One overlay window for a streamer to capture. The per-pixel-alpha substrate has no WM_PAINT
    /// and no children, so both its content and its chrome are painted into the surface it pushes.
    /// </summary>
    internal sealed class OverlayWindowForm : Form
    {
        //Frozen by contract: every streamer's OBS source is built from this prefix
        internal const string OverlayTitlePrefix = "Elden Bingo - ";

        private readonly OverlayWindowConfig _config;

        //Which substrate to render onto. Read once at construction: the keyed fallback is global,
        //ships off and is expected to be deleted, so it earns no live toggle.
        private readonly bool _blended;

        private readonly OverlayPanel _panel;

        //Both poll the cursor rather than wait for window messages, which is what lets a window with
        //no controls reveal, drag and tooltip at all
        private readonly System.Windows.Forms.Timer _hoverTimer = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly ToolTip _chromeTooltip = new ToolTip();

        private bool _lastMouseInside;
        private bool _chromeVisible;
        private MouseAction _hoveredButton;
        private MouseAction _mouseAction;
        private Point _previousMousePos;
        private int _renderPending;

        public OverlayWindowForm(OverlayWindowConfig config)
        {
            _config = config;
            _blended = !Properties.Settings.Default.OverlayColorKeyFallback;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            //No MinimumSize, so an overlay can be dragged down to a sliver
            Text = TitleFor(config);
            //Pulled onto a visible screen, but applied to the window only: writing the clamp back would
            //let one launch with a monitor unplugged destroy a whole monitor's worth of saved layout
            var location = config.Location;
            location.Offset(WindowHelper.GetLocationAndSizeOffsets(location, config.Size, false, 0).Item1);
            Location = location;
            Size = config.Size;
            if (!_blended)
            {
                BackColor = PopoutBoardForm.ChromaKey;
                TransparencyKey = PopoutBoardForm.ChromaKey;
            }
            _panel = OverlayPanel.Create(config, this);
            _panel.Changed += panelChanged;
            _hoverTimer.Tick += hoverTimer_Tick;
            SizeChanged += (o, e) => renderOverlay();
            Properties.Settings.Default.PropertyChanged += default_PropertyChanged;
        }

        /// <summary>
        /// The chrome's gear: selects this overlay in the manager rather than opening a config surface
        /// of its own - the one route that still works when the window is too small to read.
        /// </summary>
        public event EventHandler? SettingsRequested;

        /// <summary>
        /// The title OBS will enumerate. The manager shows it for overlays that are not open, so it
        /// has to be derivable from a config alone rather than read off a window.
        /// </summary>
        public static string TitleFor(OverlayWindowConfig config) => OverlayTitlePrefix + config.Name;

        public OverlayWindowConfig Config => _config;

        public Client? Client
        {
            get { return _panel.Client; }
            set { _panel.Client = value; }
        }

        /// <summary>
        /// Pushes an edited config back onto the window. No off-screen clamp, unlike the constructor:
        /// correcting a value mid-typing would drag the window away from the number on screen.
        /// </summary>
        public void ApplyConfig()
        {
            Text = TitleFor(_config);
            Location = _config.Location;
            Size = _config.Size;
            //Look and panel edits move no window property, so this render is the whole of their
            //preview - the panel reads them off the config it already holds
            renderOverlay();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                if (_blended)
                    cp.ExStyle |= LayeredWindowHelper.WS_EX_LAYERED;
                //Output-only: click-through rides permanently and the hover tick takes it off only
                //over a chrome rect, so content never swallows a click over a borderless game
                cp.ExStyle |= LayeredWindowHelper.WS_EX_TRANSPARENT;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            //After the base handler rather than instead of it, so the form's own bounds handling
            //still runs and only the floor is overridden
            if (m.Msg == LayeredWindowHelper.WM_GETMINMAXINFO && m.LParam != IntPtr.Zero)
                LayeredWindowHelper.FloorMinimumTrackSize(m.LParam);
        }

        /// <summary>
        /// No marshalling and no render, unlike the timer push below: the seed runs on the thread
        /// that is about to create this window's handle.
        /// </summary>
        public void SeedScores(TeamScore[] scores)
        {
            _panel.SeedScores(scores);
        }

        /// <summary>The match timer string, pushed from the one clock in <see cref="LobbyControl"/>.</summary>
        public void SetTimerText(string text)
        {
            void update()
            {
                _panel.SetTimerText(text);
            }
            if (InvokeRequired)
            {
                BeginInvoke(update);
                return;
            }
            update();
        }

        /// <summary>
        /// <see cref="Control.InvokePaint"/> is protected, so only a control - this form - can reach it:
        /// how the board panel renders <see cref="BingoControl"/> without the window hosting it.
        /// </summary>
        internal void DrawControl(Control control, Graphics g)
        {
            using var e = new PaintEventArgs(g, new Rectangle(Point.Empty, control.Size));
            InvokePaint(control, e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _hoverTimer.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            renderOverlay();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            //Blended pixels arrive by UpdateLayeredWindow, so WM_PAINT has nothing to do there
            if (_blended)
                return;
            e.Graphics.Clear(PopoutBoardForm.ChromaKey);
            //No opacity here: a color key is an alpha test, so there is no channel to bake into
            drawOverlay(e.Graphics, OverlayBounds);
        }

        /// <summary>
        /// Which button was pressed comes from a hit-test, there being no control to raise the event,
        /// and only revealed chrome takes a click.
        /// </summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            var action = _chromeVisible ? OverlayChrome.HitTest(OverlayBounds, e.Location) : MouseAction.None;
            if (action == MouseAction.Close)
            {
                //Here rather than on FormClosed: off the event a clean application exit would flip
                //every entry closed and the next launch would restore nothing
                _config.Open = false;
                OverlayConfigJsonHelper.Save();
                Close();
                return;
            }
            if (action == MouseAction.Gear)
            {
                SettingsRequested?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (action == MouseAction.None || _mouseAction > MouseAction.None)
                return;
            _mouseAction = action;
            _previousMousePos = Cursor.Position;
            renderOverlay();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_mouseAction > MouseAction.None)
                endGesture();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _hoverTimer.Stop();
            _hoverTimer.Dispose();
            _chromeTooltip.Dispose();
            Properties.Settings.Default.PropertyChanged -= default_PropertyChanged;
            //Unsubscribed before disposal, so a packet still in flight cannot post a render at a
            //window that is on its way out
            _panel.Changed -= panelChanged;
            _panel.Dispose();
        }

        /// <summary>
        /// The rect the window draws into, and so the rect its chrome is hit-tested against. Window
        /// size rather than ClientSize, for the same reason the surface is.
        /// </summary>
        private Rectangle OverlayBounds => new Rectangle(Point.Empty, Size);

        private void hoverTimer_Tick(object? sender, EventArgs e)
        {
            if (_mouseAction > MouseAction.None)
            {
                //A MouseUp can be lost - a modal dialog raised mid-drag eats it - and the window
                //would then follow the cursor for the rest of its life, click-through still off
                if (MouseButtons == MouseButtons.None)
                    endGesture();
                else
                    dragGesture();
                return;
            }
            var mousePos = PointToClient(Cursor.Position);
            var inside = ClientRectangle.Contains(mousePos);
            if (inside != _lastMouseInside)
            {
                _lastMouseInside = inside;
                _chromeVisible = inside;
                renderOverlay();
            }
            updateChromeHover(inside ? mousePos : null);
        }

        private void endGesture()
        {
            _mouseAction = MouseAction.None;
            //The 16 ms tick moved the config in memory; this edge is where it reaches disk
            OverlayConfigJsonHelper.Save();
            //Drops the backdrop a resize was drawn with
            renderOverlay();
        }

        /// <summary>
        /// The gesture a chrome button started, moved by the cursor's own delta. Geometry lands in
        /// the config, which is the one place an overlay window's state lives.
        /// </summary>
        private void dragGesture()
        {
            var pos = Cursor.Position;
            var diff = new Point(pos.X - _previousMousePos.X, pos.Y - _previousMousePos.Y);
            _previousMousePos = pos;
            if (diff.X == 0 && diff.Y == 0)
                return;
            switch (_mouseAction)
            {
                case MouseAction.Move:
                    var location = new Point(Location.X + diff.X, Location.Y + diff.Y);
                    location.Offset(WindowHelper.GetLocationAndSizeOffsets(location, Size, false, 0).Item1);
                    Location = location;
                    _config.Location = Location;
                    break;

                case MouseAction.Resize:
                    //Floored at a pixel rather than at a minimum size: a rotated names column is
                    //legitimately 60px wide, and the chrome scales down to stay reachable there
                    var size = new Size(Math.Max(1, Width + diff.X), Math.Max(1, Height + diff.Y));
                    var offsets = WindowHelper.GetLocationAndSizeOffsets(Location, size, true, 0);
                    Size = new Size(size.Width + offsets.Item2.X, size.Height + offsets.Item2.Y);
                    _config.Size = Size;
                    break;

                case MouseAction.Opacity:
                    //Baked into the surface rather than set on the form: composition-stage opacity
                    //is applied downstream of what a capture reads, so OBS never sees it (#21)
                    _config.Opacity = (float)Math.Clamp(_config.Opacity + diff.X * 0.005, 0.05, 1.0);
                    renderOverlay();
                    break;
            }
        }

        /// <summary>
        /// Click-through and the tooltip, both decided from the cursor alone. Never reached mid-gesture,
        /// so the window stays hit-testable for the whole of a drag and its MouseUp can land.
        /// </summary>
        private void updateChromeHover(Point? cursor)
        {
            var hovered = cursor is Point p && _chromeVisible ? OverlayChrome.HitTest(OverlayBounds, p) : MouseAction.None;
            if (hovered == _hoveredButton)
                return;
            _hoveredButton = hovered;
            LayeredWindowHelper.SetClickThrough(Handle, hovered == MouseAction.None);
            _chromeTooltip.Hide(this);
            if (hovered != MouseAction.None)
            {
                //Offset off the hotspot, as a tooltip window places itself
                _chromeTooltip.Show(OverlayChrome.Tooltip(hovered), this, cursor!.Value.X + 16, cursor.Value.Y + 20, _chromeTooltip.AutoPopDelay);
            }
        }

        private void renderOverlay()
        {
            if (!_blended)
            {
                Invalidate();
                return;
            }
            if (!IsHandleCreated || Width < 1 || Height < 1)
                return;
            //Window size, not ClientSize: the push resizes the window to the surface, and until the
            //handle settles ClientSize is a border short - pushing that walks the window smaller.
            using var surface = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(surface))
            {
                g.Clear(Color.Transparent);
                drawOverlay(g, OverlayBounds);
            }
            LayeredWindowHelper.ApplyOpacity(surface, _config.Opacity);
            LayeredWindowHelper.Push(Handle, surface);
        }

        /// <summary>
        /// Coalesces a render onto the UI thread. Changes arrive on packet and animation threads, in
        /// bursts - one board update fires this once per square it touched.
        /// </summary>
        private void panelChanged(object? sender, EventArgs e)
        {
            if (!IsHandleCreated || Interlocked.CompareExchange(ref _renderPending, 1, 0) != 0)
                return;
            BeginInvoke(() =>
            {
                Interlocked.Exchange(ref _renderPending, 0);
                renderOverlay();
            });
        }

        /// <summary>
        /// The global bingo font, every panel's fallback, is read at draw time, so a change is a render
        /// and not a config edit; the board hears it through <see cref="BingoControl"/>'s own listener.
        /// </summary>
        private void default_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Properties.Settings.Default.BingoFont) ||
                e.PropertyName == nameof(Properties.Settings.Default.BingoFontStyle))
                panelChanged(sender, e);
        }

        private void drawOverlay(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            //The only text path here: the GDI renderer comes out fully opaque on an ARGB surface,
            //fringe included, and ClearType is impossible over an unknown background
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            //Behind the panel, where the popout's opaque flash sits, and at half alpha: the edges
            //read against any scene without hiding the font that re-solves under the drag
            if (_mouseAction == MouseAction.Resize)
            {
                using var backdrop = new SolidBrush(Color.FromArgb(128, OverlayChrome.ResizeBackdrop));
                g.FillRectangle(backdrop, bounds);
            }
            _panel.Draw(g, bounds);
            if (_chromeVisible)
                OverlayChrome.Draw(g, bounds);
        }
    }
}
