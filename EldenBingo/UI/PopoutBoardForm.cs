using EldenBingo.Util;
using Neto.Shared;

namespace EldenBingo.UI
{
    public partial class PopoutBoardForm : Form
    {
        private System.Windows.Forms.Timer _mouseHoverTimer;
        private bool _lastMouseInside = false;
        private MouseAction _mouseAction;
        private Point _previousMousePos;
        private Client? _client;
        private float _fontScaleFactor = 1.0f;

        internal BingoControl BingoControl => bingoControl1;

        //Discarded to transparency by an exact per-pixel match, so an overlay window's keyed
        //fallback paints the same color
        internal static readonly Color ChromaKey = Color.FromArgb(36, 31, 28);

        public PopoutBoardForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = ChromaKey;
            TransparencyKey = ChromaKey;
            TopMost = true;
            bingoControl1.AbideByMaxSize = false;
            setButtonsVisible(false);
            updateBingoControlSize();
            updateScoreboardFont();
            updateStatsPanelHeight();
            // When this control changes size, change the size of the bingo control parent
            SizeChanged += (o, e) => updateBingoControlSize();
            // When the bingo control changes size, update the height of the stats panel
            bingoControl1.SizeChanged += (o, e) => updateStatsPanelHeight();
            // When the scoreboard changes size (due to new teams joining), make sure the window fits everything at its current size + new scoreboard height
            scoreboardControl1.SizeChanged += (o, e) => accommodateStatsPanel();
            Properties.Settings.Default.PropertyChanged += default_PropertyChanged;
            Point location = Location;
            Size size = Size;
            if (Properties.Settings.Default.PopoutSizeX > -1 && Properties.Settings.Default.PopoutSizeY > -1)
            {
                size = new Size(Properties.Settings.Default.PopoutSizeX, Properties.Settings.Default.PopoutSizeY);
            }
            if (Properties.Settings.Default.PopoutLocationX > -1 && Properties.Settings.Default.PopoutLocationY > -1)
            {
                location = new Point(Properties.Settings.Default.PopoutLocationX, Properties.Settings.Default.PopoutLocationY);
            }
            else
            {
                var mf = MainForm.Instance;
                if (mf != null)
                {
                    location = new Point(mf.Location.X + (mf.Width - size.Width) / 2, mf.Location.Y + (mf.Height - size.Height) / 2);
                }
            }
            var offset = WindowHelper.GetLocationAndSizeOffsets(location, size, false, 0);
            location.Offset(offset.Item1);
            size = new Size(size.Width + offset.Item2.X, size.Height + offset.Item2.Y);
            Location = location;
            Size = size;
            if (Properties.Settings.Default.PopoutOpacity < 1.0f)
            {
                Opacity = Properties.Settings.Default.PopoutOpacity;
            }
        }

        /// <summary>
        /// One of the three regions the popout composites. Font values, not a <see cref="Font"/>: the
        /// form they were measured off is disposed before the caller reads them.
        /// </summary>
        internal readonly record struct PopoutRegion(Rectangle Bounds, string FontFamily, FontStyle FontStyle, float FontSize);

        /// <summary>The whole composite. Board carries no font - it draws none.</summary>
        internal readonly record struct PopoutRegions(Rectangle Board, PopoutRegion Scores, PopoutRegion Timer);

        /// <summary>
        /// Where the popout's three regions would land if opened right now. Measured off a live form,
        /// not re-derived: a second copy of the cascading layout arithmetic would drift from it.
        /// </summary>
        internal static PopoutRegions Measure(Client? client, ScoreboardControl scoreboard, int[] activeTeams)
        {
            //Seeded exactly as OpenPopoutForm does, in that order: the rows arrive after the client,
            //because updateRows drops everything when there is no room to read a local user from
            var form = new PopoutBoardForm();
            try
            {
                form.Client = client;
                form.SetScoreboardFromScoreboard(scoreboard);
                form.SetActiveTeams(activeTeams);
                //Genuinely shown, only invisibly: BingoControl first sizes itself in its Load handler, which
                //nothing short of Show raises. Opacity, not off-screen: the measured location is the window's own.
                form.Opacity = 0;
                form.TopMost = false;
                form.ShowInTaskbar = false;
                form.Show();
                return new PopoutRegions(
                    screenRect(form.bingoControl1),
                    region(form.scoreboardControl1),
                    region(form._timerLabel));
            }
            finally
            {
                //Nulling the client is what unsubscribes the board and the scoreboard; Close is what
                //raises FormClosed, and with it the rest of the teardown
                form.Client = null;
                form.Close();
                form.Dispose();
            }
        }

        private static PopoutRegion region(Control control)
        {
            var font = control.Font;
            return new PopoutRegion(screenRect(control), font.FontFamily.Name, font.Style, font.Size);
        }

        //Location is relative to the parent's client area, which is exactly what PointToScreen maps
        private static Rectangle screenRect(Control control)
        {
            return new Rectangle(control.Parent!.PointToScreen(control.Location), control.Size);
        }

        /// <summary>
        /// The board's letterbox: shrink the box to the board's aspect ratio on whichever axis has
        /// room to spare. Shared so the classic composite and the board panel cannot drift apart.
        /// </summary>
        internal static Size FitToAspectRatio(Size box, float aspectRatio)
        {
            var width = box.Width;
            var height = box.Height;
            if (height > width / aspectRatio)
                height = Convert.ToInt32(width / aspectRatio);
            else
                width = Convert.ToInt32(height * aspectRatio);
            return new Size(width, height);
        }

        private void updateStatsPanelHeight()
        {
            _bingoPanelFill.Height = Math.Min(_bingoPanelParent.Height + 2, bingoControl1.Height + 2);
        }

        private void accommodateStatsPanel()
        {
            var totalHeight = _buttonPanel.Height + _bingoPanelFill.Height + calculateStatsPanelMinSize();
            if (totalHeight > Height)
            {
                Height = totalHeight;
            }
        }

        public Client? Client
        {
            get { return _client; }
            set
            {
                if (_client != null)
                {
                    disconnectClientListeners(_client);
                }
                _client = value;
                if (_client != null)
                {
                    connectClientListeners(_client);
                }
                bingoControl1.Client = value;
                scoreboardControl1.Client = value;
                
            }
        }

        private void connectClientListeners(Client client)
        {
        }

        private void disconnectClientListeners(Client client)
        {
        }

        private void onServerScoreUpdate(ClientModel? model, ServerScoreboardUpdate update)
        {
            updateBingoControlSize();
        }

        private void OnMouseEnteredForm()
        {
            setButtonsVisible(true);
        }

        private void OnMouseLeftForm()
        {
            setButtonsVisible(false);
        }

        private void setButtonsVisible(bool visible)
        {
            foreach (Control c in _buttonPanel.Controls)
            {
                c.Visible = visible;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _mouseHoverTimer = new System.Windows.Forms.Timer();
            _mouseHoverTimer.Interval = 16; // 60 times per second
            _mouseHoverTimer.Tick += mouseHoverTimer_Tick;
            _mouseHoverTimer.Start();
        }

        private void mouseHoverTimer_Tick(object? sender, EventArgs e)
        {
            if (_mouseAction > MouseAction.None)
            {
                var pos = Cursor.Position;
                var diff = new Point(pos.X - _previousMousePos.X, pos.Y - _previousMousePos.Y);
                if (diff.X != 0 || diff.Y != 0)
                {
                    switch (_mouseAction)
                    {
                        case MouseAction.Move:
                            Point point = new Point(Location.X + diff.X, Location.Y + diff.Y);
                            var new_location = point;
                            var offsets = WindowHelper.GetLocationAndSizeOffsets(new_location, Size, false, 0);
                            new_location.Offset(offsets.Item1);
                            Location = new_location;
                            Properties.Settings.Default.PopoutLocationX = Location.X;
                            Properties.Settings.Default.PopoutLocationY = Location.Y;
                            break;

                        case MouseAction.Resize:
                            var new_size = new Size(Width + diff.X, Height + diff.Y);
                            new_size = new Size(Math.Max(160, new_size.Width), Math.Max(160, new_size.Height));
                            var offsets2 = WindowHelper.GetLocationAndSizeOffsets(Location, new_size, true, 0);
                            new_size = new Size(new_size.Width + offsets2.Item2.X, new_size.Height + offsets2.Item2.Y);
                            Size = new_size;
                            Properties.Settings.Default.PopoutSizeX = Width;
                            Properties.Settings.Default.PopoutSizeY = Height;
                            updateBingoControlSize();
                            
                            break;

                        case MouseAction.Opacity:
                            Opacity = Math.Clamp(Opacity + diff.X * 0.005, 0.05, 1.0);
                            Properties.Settings.Default.PopoutOpacity = (float)Opacity;
                            break;
                    }
                }
                _previousMousePos = pos;
                return;
            }
            // Get mouse pointer position in client coordinates
            var mousePos = PointToClient(Cursor.Position);
            bool mouseInside = ClientRectangle.Contains(mousePos);

            if (mouseInside && !_lastMouseInside)
            {
                OnMouseEnteredForm();
            }
            else if (!mouseInside && _lastMouseInside)
            {
                OnMouseLeftForm();
            }
            _lastMouseInside = mouseInside;
        }

        private int calculateStatsPanelMinSize()
        {
            return Math.Max(50, scoreboardControl1.Height + scoreboardControl1.Location.Y);
        }

        private void updateBingoControlSize()
        {
            var board = FitToAspectRatio(new Size(Width, Height - _buttonPanel.Height - calculateStatsPanelMinSize()), BingoControl.AspectRatio);
            _bingoPanelParent.MaximumSize = board;
            _bingoPanelParent.Size = board;
            _fontScaleFactor = board.Width / 160.0f;
            var emSize = Math.Max(0.01f, 8f * _fontScaleFactor);
            var f = new Font(_timerLabel.Font.FontFamily, emSize, FontStyle.Bold);
            _timerLabel.Font = f;
            updateScoreboardFont();
        }

        private void PopoutBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mouseHoverTimer != null)
            {
                _mouseHoverTimer.Stop();
                _mouseHoverTimer.Dispose();
            }
            Properties.Settings.Default.PropertyChanged -= default_PropertyChanged;
            if (_client != null)
                disconnectClientListeners(_client);
        }

        private void _button_MouseUp(object sender, MouseEventArgs e)
        {
            _mouseAction = MouseAction.None;
            BackColor = ChromaKey;
        }

        private void _moveButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (_mouseAction == MouseAction.None)
            {
                _mouseAction = MouseAction.Move;
                _previousMousePos = Cursor.Position;
            }
        }

        private void _resizeButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (_mouseAction == MouseAction.None)
            {
                _mouseAction = MouseAction.Resize;
                BackColor = Color.FromArgb(0, 0, 30);
                _previousMousePos = Cursor.Position;
            }
        }

        private void _opacityButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (_mouseAction == MouseAction.None)
            {
                _mouseAction = MouseAction.Opacity;
                _previousMousePos = Cursor.Position;
            }
        }

        private void _closeButton_MouseDown(object sender, MouseEventArgs e)
        {
            Close();
        }


        private void default_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Properties.Settings.Default.BingoFont) ||
                e.PropertyName == nameof(Properties.Settings.Default.BingoFontSize) ||
                e.PropertyName == nameof(Properties.Settings.Default.BingoFontStyle))
            {
                updateScoreboardFont();
            }
        }

        private void updateScoreboardFont()
        {
            void update()
            {
                var font = MainForm.GetFontFromSettings(scoreboardControl1.Font, 4f * _fontScaleFactor);
                if (font != scoreboardControl1.Font)
                {
                    scoreboardControl1.Font = font;
                }
            }
            if (InvokeRequired)
            {
                BeginInvoke(update);
                return;
            }
            update();
        }


        public void SetTimerLabel(string text) 
        {
            void update()
            {
                _timerLabel.Text = text;
            }
            if (InvokeRequired)
            {
                BeginInvoke(update);
                return;
            }
            update();
        }

        internal void SetScoreboardFromScoreboard(ScoreboardControl scoreboard)
        {
            scoreboardControl1.CopyFromScoreboard(scoreboard);
        }

        internal void SetActiveTeams(int[] activeTeams)
        {
            bingoControl1.ActiveTeams = activeTeams;

        }
    }
}