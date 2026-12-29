using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WindowX.Config;
using WindowX.Engine;

namespace WindowX.Runtime
{
    public sealed class ResizeTooltipTracker : IDisposable
    {
        private const uint EVENT_SYSTEM_MOVESIZESTART = 0x000A;
        private const uint EVENT_SYSTEM_MOVESIZEEND = 0x000B;
        private const uint EVENT_OBJECT_LOCATIONCHANGE = 0x800B;
        private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
        private const int OBJID_WINDOW = 0;
        private const int CHILDID_SELF = 0;

        private readonly WindowSizingEngine _engine = new WindowSizingEngine();

        // Held in a field so the garbage collector cannot free it while Windows still calls it.
        private readonly WinEventDelegate _callback;

        private IntPtr _moveSizeHook;
        private IntPtr _locationHook;
        private IntPtr _window;
        private TooltipOverlay? _overlay;
        private ResizeTooltipMode _mode = ResizeTooltipMode.Size;
        private bool _compensateDwmFrame = true;

        public ResizeTooltipTracker()
        {
            _callback = OnWinEvent;
        }

        public bool Start()
        {
            if (_moveSizeHook == IntPtr.Zero)
            {
                _moveSizeHook = Hook(EVENT_SYSTEM_MOVESIZESTART, EVENT_SYSTEM_MOVESIZEEND, 0, 0);
            }

            return _moveSizeHook != IntPtr.Zero;
        }

        public void UpdateOptions(ResizeTooltipMode mode, bool compensateDwmFrame)
        {
            _mode = mode;
            _compensateDwmFrame = compensateDwmFrame;
            if (mode == ResizeTooltipMode.None)
            {
                StopTracking();
            }
        }

        public void Dispose()
        {
            StopTracking();
            if (_moveSizeHook != IntPtr.Zero)
            {
                UnhookWinEvent(_moveSizeHook);
                _moveSizeHook = IntPtr.Zero;
            }

            _overlay?.Dispose();
            _overlay = null;
        }

        private IntPtr Hook(uint eventMin, uint eventMax, uint processId, uint threadId) =>
            SetWinEventHook(
                eventMin,
                eventMax,
                IntPtr.Zero,
                _callback,
                processId,
                threadId,
                WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);

        private void OnWinEvent(
            IntPtr hook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint eventThread,
            uint eventTime)
        {
            if (hwnd == IntPtr.Zero || idObject != OBJID_WINDOW || idChild != CHILDID_SELF)
            {
                return;
            }

            switch (eventType)
            {
                case EVENT_SYSTEM_MOVESIZESTART:
                    StartTracking(hwnd);
                    break;
                case EVENT_SYSTEM_MOVESIZEEND:
                    StopTracking();
                    break;
                case EVENT_OBJECT_LOCATIONCHANGE when hwnd == _window:
                    ShowBounds();
                    break;
            }
        }

        private void StartTracking(IntPtr hwnd)
        {
            StopTracking();
            if (_mode == ResizeTooltipMode.None)
            {
                return;
            }

            uint threadId = GetWindowThreadProcessId(hwnd, out uint processId);
            if (threadId == 0)
            {
                return;
            }

            // Location changes are very frequent, so they are watched only for the window being dragged.
            _window = hwnd;
            _locationHook = Hook(EVENT_OBJECT_LOCATIONCHANGE, EVENT_OBJECT_LOCATIONCHANGE, processId, threadId);
            ShowBounds();
        }

        private void StopTracking()
        {
            if (_locationHook != IntPtr.Zero)
            {
                UnhookWinEvent(_locationHook);
                _locationHook = IntPtr.Zero;
            }

            _window = IntPtr.Zero;
            _overlay?.Hide();
        }

        private void ShowBounds()
        {
            Rectangle bounds = _engine.GetVisibleWindowBounds(_window, _compensateDwmFrame);
            if (bounds.IsEmpty)
            {
                _overlay?.Hide();
                return;
            }

            _overlay ??= new TooltipOverlay();
            _overlay.ShowText(Format(_mode, bounds), Cursor.Position);
        }

        private static string Format(ResizeTooltipMode mode, Rectangle bounds)
        {
            string size = $"{bounds.Width} x {bounds.Height}";
            string position = $"{bounds.X}, {bounds.Y}";
            return mode switch
            {
                ResizeTooltipMode.Size => size,
                ResizeTooltipMode.Position => position,
                ResizeTooltipMode.PositionAndSize => $"{size} at {position}",
                _ => string.Empty
            };
        }

        private delegate void WinEventDelegate(
            IntPtr hook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint eventThread,
            uint eventTime);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWinEventHook(
            uint eventMin,
            uint eventMax,
            IntPtr hmodWinEventProc,
            WinEventDelegate callback,
            uint idProcess,
            uint idThread,
            uint dwFlags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // A borderless label window that never takes focus and lets the mouse pass through.
        private sealed class TooltipOverlay : Form
        {
            private const int WS_EX_TOPMOST = 0x00000008;
            private const int WS_EX_TRANSPARENT = 0x00000020;
            private const int WS_EX_TOOLWINDOW = 0x00000080;
            private const int WS_EX_NOACTIVATE = 0x08000000;
            private const int CursorOffset = 18;
            private const int TextPadding = 6;

            public TooltipOverlay()
            {
                FormBorderStyle = FormBorderStyle.None;
                StartPosition = FormStartPosition.Manual;
                ShowInTaskbar = false;
                BackColor = SystemColors.Info;
                ForeColor = SystemColors.InfoText;
                DoubleBuffered = true;

                // Below 1 this also makes the window layered, which click-through needs.
                Opacity = 0.95;
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams parameters = base.CreateParams;
                    parameters.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TOPMOST | WS_EX_TRANSPARENT;
                    return parameters;
                }
            }

            public void ShowText(string text, Point cursor)
            {
                Text = text;
                Size textSize = TextRenderer.MeasureText(text, Font);
                Size = new Size(textSize.Width + 2 * TextPadding, textSize.Height + 2 * TextPadding);

                // Sit below and right of the cursor, flipping sides at the screen edge.
                Rectangle screen = Screen.FromPoint(cursor).Bounds;
                int x = cursor.X + CursorOffset;
                int y = cursor.Y + CursorOffset;
                if (x + Width > screen.Right)
                {
                    x = cursor.X - CursorOffset - Width;
                }

                if (y + Height > screen.Bottom)
                {
                    y = cursor.Y - CursorOffset - Height;
                }

                Location = new Point(x, y);
                if (!Visible)
                {
                    Show();
                }

                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                ControlPaint.DrawBorder(e.Graphics, ClientRectangle, SystemColors.WindowFrame, ButtonBorderStyle.Solid);
            }
        }
    }
}
