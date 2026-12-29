using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowX.Runtime
{
    public sealed class BorderRightClickHook : IDisposable
    {
        private const int WH_MOUSE_LL = 14;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;
        private const uint WM_NCHITTEST = 0x0084;
        private const uint SMTO_ABORTIFHUNG = 0x0002;
        private const uint HitTestTimeoutMilliseconds = 50;
        private const uint GA_ROOT = 2;
        private const int HTMAXBUTTON = 9;
        private const int HTLEFT = 10;
        private const int HTBOTTOMRIGHT = 17;

        private readonly Func<IntPtr, bool> _canTarget;
        private readonly Action<IntPtr, Point> _clicked;
        private readonly Control _dispatcher = new Control();

        // Held in a field so the garbage collector cannot free it while Windows still calls it.
        private readonly LowLevelMouseProc _callback;

        private IntPtr _hook;
        private POINT? _pressed;

        public BorderRightClickHook(Func<IntPtr, bool> canTarget, Action<IntPtr, Point> clicked)
        {
            ArgumentNullException.ThrowIfNull(canTarget);
            ArgumentNullException.ThrowIfNull(clicked);

            _canTarget = canTarget;
            _clicked = clicked;
            _callback = OnMouse;

            // BeginInvoke needs the handle to exist already.
            _ = _dispatcher.Handle;
        }

        public bool Start()
        {
            if (_hook == IntPtr.Zero)
            {
                _hook = SetWindowsHookEx(WH_MOUSE_LL, _callback, GetModuleHandle(null), 0);
            }

            return _hook != IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_hook != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hook);
                _hook = IntPtr.Zero;
            }

            _dispatcher.Dispose();
        }

        private IntPtr OnMouse(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_RBUTTONDOWN)
            {
                _pressed = Marshal.PtrToStructure<POINT>(lParam);
            }
            else if (nCode >= 0 && wParam == (IntPtr)WM_RBUTTONUP)
            {
                // The hook data starts with the screen point, which is all that is needed.
                POINT point = Marshal.PtrToStructure<POINT>(lParam);

                // A release that ends a right-drag belongs to the window that started the drag.
                Size drag = SystemInformation.DragSize;
                bool clicked = _pressed is POINT pressed
                    && Math.Abs(point.X - pressed.X) <= drag.Width
                    && Math.Abs(point.Y - pressed.Y) <= drag.Height;
                _pressed = null;

                IntPtr window = clicked ? FindBorderWindow(point) : IntPtr.Zero;
                if (window != IntPtr.Zero)
                {
                    var location = new Point(point.X, point.Y);

                    // Queued, so the hook returns without waiting for the menu.
                    _dispatcher.BeginInvoke(() => _clicked(window, location));

                    // Swallow the release so the window's own menu does not open as well.
                    return (IntPtr)1;
                }
            }

            return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
        }

        private IntPtr FindBorderWindow(POINT point)
        {
            IntPtr child = WindowFromPoint(point);
            IntPtr window = child == IntPtr.Zero ? IntPtr.Zero : GetAncestor(child, GA_ROOT);
            if (window == IntPtr.Zero || !_canTarget(window))
            {
                return IntPtr.Zero;
            }

            // A window that Windows scales for DPI expects the point in its own coordinates.
            POINT local = point;
            PhysicalToLogicalPointForPerMonitorDPI(window, ref local);
            var position = (IntPtr)((local.Y << 16) | (local.X & 0xFFFF));
            if (SendMessageTimeout(
                    window,
                    WM_NCHITTEST,
                    IntPtr.Zero,
                    position,
                    SMTO_ABORTIFHUNG,
                    HitTestTimeoutMilliseconds,
                    out IntPtr result) == IntPtr.Zero)
            {
                return IntPtr.Zero;
            }

            long hit = result.ToInt64();
            return hit == HTMAXBUTTON || (hit >= HTLEFT && hit <= HTBOTTOMRIGHT) ? window : IntPtr.Zero;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string? lpModuleName);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PhysicalToLogicalPointForPerMonitorDPI(IntPtr hWnd, ref POINT point);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessageTimeout(
            IntPtr hWnd,
            uint msg,
            IntPtr wParam,
            IntPtr lParam,
            uint fuFlags,
            uint uTimeout,
            out IntPtr lpdwResult);
    }
}
