using EldenBingo.Settings;
using System.Drawing.Imaging;

namespace EldenBingo.UI
{
    /// <summary>
    /// The bingo grid, drawn by the very <see cref="BingoControl"/> the classic popout hosts - not
    /// a line of it changes; the letterboxed result is just centered rather than pinned top-left.
    /// </summary>
    internal sealed class BoardOverlayPanel : OverlayPanel
    {
        //What the popout's own 300x300 minimum leaves the board once its 32px chrome and 50px stats
        //panel come off the height - the smallest board the shipped window can produce
        private const int MinimumBoardHeight = 218;

        private readonly OverlayWindowForm _host;
        private readonly BingoControl _board;
        private Bitmap? _surface;

        public BoardOverlayPanel(OverlayWindowConfig config, OverlayWindowForm host) : base(config)
        {
            _host = host;
            _board = new BingoControl
            {
                AbideByMaxSize = false,
                //A renderer, not a hosted control: its Load never runs, so it claims no hotkeys. It still
                //needs a handle, or its packet handlers would mutate squares on the network thread.
                Visible = false,
            };
            host.Controls.Add(_board);
            if (host.IsHandleCreated)
                _ = _board.Handle;
            else
                host.HandleCreated += (o, e) => _ = _board.Handle;
            _board.Invalidated += (o, e) => OnChanged();
        }

        protected override Color? Background => null;

        protected override void ClientChanged()
        {
            _board.Client = Client;
        }

        protected override void DrawContent(Graphics g, Rectangle bounds)
        {
            var box = PopoutBoardForm.FitToAspectRatio(bounds.Size, _board.AspectRatio);
            if (box.Width < 1 || box.Height < 1)
                return;
            //A square shrinks its font by 0.2 until the text fits, with no floor, so a tiny board walks
            //emSize past zero and throws. Held at the popout's own minimum; a smaller window scales it down.
            var size = box.Height < MinimumBoardHeight
                ? PopoutBoardForm.FitToAspectRatio(new Size(int.MaxValue, MinimumBoardHeight), _board.AspectRatio)
                : box;
            //Assigning Size is what re-runs the control's own font and square layout, live on every resize
            if (_board.Size != size)
                _board.Size = size;

            if (_surface == null || _surface.Size != size)
            {
                _surface?.Dispose();
                _surface = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
            }
            //The board's text goes through TextRenderer, which ignores a Graphics translate transform:
            //the letterbox offset has to be a blit of a surface the control drew at its own origin.
            using (var boardGraphics = Graphics.FromImage(_surface))
            {
                boardGraphics.Clear(Color.Transparent);
                _host.DrawControl(_board, boardGraphics);
            }
            var origin = new Point(bounds.X + (bounds.Width - box.Width) / 2, bounds.Y + (bounds.Height - box.Height) / 2);
            if (size == box)
                g.DrawImageUnscaled(_surface, origin);
            else
                g.DrawImage(_surface, new Rectangle(origin, box));
        }

        public override void Dispose()
        {
            //Nulling the client is what unsubscribes; disposing the control alone would leak one set
            //of listeners per overlay opened
            _board.Client = null;
            _board.Dispose();
            _surface?.Dispose();
        }
    }
}
