using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowX.Engine
{
    public sealed class WindowSizingEngine
    {
        public Rectangle GetVisibleWindowBounds(IntPtr hWnd, bool compensateDwmFrame = true)
        {
            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindow(hWnd))
            {
                return Rectangle.Empty;
            }

            if (compensateDwmFrame && TryGetExtendedFrameBounds(hWnd, out NativeMethods.RECT extendedRect))
            {
                return extendedRect.ToRectangle();
            }

            if (NativeMethods.GetWindowRect(hWnd, out NativeMethods.RECT windowRect))
            {
                return windowRect.ToRectangle();
            }

            return Rectangle.Empty;
        }

        public Rectangle GetTargetAreaBounds(
            IntPtr hWnd,
            MonitorScope scope,
            CoordinateSpace space,
            int? monitorIndex = null)
        {
            if (monitorIndex is int index)
            {
                Screen[] monitors = Screen.AllScreens;
                if (index >= 1 && index <= monitors.Length)
                {
                    Screen monitor = monitors[index - 1];
                    return space == CoordinateSpace.WorkArea ? monitor.WorkingArea : monitor.Bounds;
                }
            }

            if (scope == MonitorScope.AllMonitors)
            {
                if (space == CoordinateSpace.WorkArea)
                {
                    Screen[] screens = Screen.AllScreens;
                    if (screens.Length > 0)
                    {
                        Rectangle workUnion = screens[0].WorkingArea;
                        for (int i = 1; i < screens.Length; i++)
                        {
                            workUnion = Rectangle.Union(workUnion, screens[i].WorkingArea);
                        }

                        if (workUnion.Width > 0 && workUnion.Height > 0)
                        {
                            return workUnion;
                        }
                    }
                }

                return GetVirtualScreenBounds();
            }

            IntPtr hMonitor = NativeMethods.MonitorFromWindow(hWnd, NativeMethods.MONITOR_DEFAULTTONEAREST);
            if (hMonitor != IntPtr.Zero)
            {
                var monitorInfo = new NativeMethods.MONITORINFO
                {
                    cbSize = Marshal.SizeOf<NativeMethods.MONITORINFO>()
                };
                if (NativeMethods.GetMonitorInfo(hMonitor, ref monitorInfo))
                {
                    return space == CoordinateSpace.WorkArea
                        ? monitorInfo.rcWork.ToRectangle()
                        : monitorInfo.rcMonitor.ToRectangle();
                }
            }

            Screen? primary = Screen.PrimaryScreen;
            if (primary is not null)
            {
                return space == CoordinateSpace.WorkArea ? primary.WorkingArea : primary.Bounds;
            }

            return GetVirtualScreenBounds();
        }

        public WindowResizeResult Apply(IntPtr hWnd, WindowResizeRequest request)
        {
            if (request is null)
            {
                return new WindowResizeResult(false, "Resize request cannot be null.", Rectangle.Empty);
            }

            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindow(hWnd))
            {
                return new WindowResizeResult(false, "Target window handle is invalid or closed.", Rectangle.Empty);
            }

            if (!request.DontResize)
            {
                if (request.Width.HasValue && request.Width.Value <= 0)
                {
                    return new WindowResizeResult(false, "Requested width must be greater than zero.", Rectangle.Empty);
                }

                if (request.Height.HasValue && request.Height.Value <= 0)
                {
                    return new WindowResizeResult(false, "Requested height must be greater than zero.", Rectangle.Empty);
                }
            }

            if (NativeMethods.IsIconic(hWnd))
            {
                NativeMethods.ShowWindow(hWnd, NativeMethods.SW_RESTORE);
            }

            Rectangle targetArea = GetTargetAreaBounds(hWnd, request.Scope, request.Space, request.MonitorIndex);

            if (NativeMethods.IsZoomed(hWnd))
            {
                NativeMethods.ShowWindow(hWnd, NativeMethods.SW_RESTORE);
            }

            if (!NativeMethods.GetWindowRect(hWnd, out NativeMethods.RECT windowRect))
            {
                int rectError = Marshal.GetLastWin32Error();
                return new WindowResizeResult(
                    false,
                    $"GetWindowRect failed with Win32 error {rectError}.",
                    Rectangle.Empty);
            }

            int leftInset = 0;
            int topInset = 0;
            int rightInset = 0;
            int bottomInset = 0;
            Rectangle currentVisible = windowRect.ToRectangle();

            if (request.CompensateDwmFrame && TryGetExtendedFrameBounds(hWnd, out NativeMethods.RECT extendedRect))
            {
                leftInset = extendedRect.Left - windowRect.Left;
                topInset = extendedRect.Top - windowRect.Top;
                rightInset = windowRect.Right - extendedRect.Right;
                bottomInset = windowRect.Bottom - extendedRect.Bottom;
                currentVisible = extendedRect.ToRectangle();
            }

            int visibleWidth = request.DontResize
                ? currentVisible.Width
                : (request.Width ?? currentVisible.Width);
            int visibleHeight = request.DontResize
                ? currentVisible.Height
                : (request.Height ?? currentVisible.Height);

            visibleWidth = Math.Max(1, visibleWidth);
            visibleHeight = Math.Max(1, visibleHeight);

            if (!request.AllowOutsideBounds && !request.DontResize && targetArea.Width > 0 && targetArea.Height > 0)
            {
                visibleWidth = Math.Min(visibleWidth, targetArea.Width);
                visibleHeight = Math.Min(visibleHeight, targetArea.Height);
            }

            (int visibleX, int visibleY) = ComputeAnchoredPosition(
                request,
                targetArea,
                currentVisible,
                visibleWidth,
                visibleHeight);

            if (!request.AllowOutsideBounds && targetArea.Width > 0 && targetArea.Height > 0)
            {
                visibleX = ClampCoordinate(visibleX, targetArea.Left, targetArea.Right - visibleWidth);
                visibleY = ClampCoordinate(visibleY, targetArea.Top, targetArea.Bottom - visibleHeight);
            }

            int outerX = visibleX - leftInset;
            int outerY = visibleY - topInset;
            int outerWidth = Math.Max(1, visibleWidth + leftInset + rightInset);
            int outerHeight = Math.Max(1, visibleHeight + topInset + bottomInset);

            uint flags = NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE;
            if (!NativeMethods.SetWindowPos(hWnd, IntPtr.Zero, outerX, outerY, outerWidth, outerHeight, flags))
            {
                int posError = Marshal.GetLastWin32Error();
                return new WindowResizeResult(
                    false,
                    $"SetWindowPos failed with Win32 error {posError}.",
                    Rectangle.Empty);
            }

            Rectangle appliedBounds = GetVisibleWindowBounds(hWnd, request.CompensateDwmFrame);
            if (appliedBounds.IsEmpty)
            {
                appliedBounds = new Rectangle(visibleX, visibleY, visibleWidth, visibleHeight);
            }

            return new WindowResizeResult(
                true,
                $"Applied {appliedBounds.Width}x{appliedBounds.Height} at ({appliedBounds.X}, {appliedBounds.Y}).",
                appliedBounds);
        }

        private static (int X, int Y) ComputeAnchoredPosition(
            WindowResizeRequest request,
            Rectangle targetArea,
            Rectangle currentVisible,
            int visibleWidth,
            int visibleHeight)
        {
            int centerX = targetArea.Left + ((targetArea.Width - visibleWidth) / 2);
            int centerY = targetArea.Top + ((targetArea.Height - visibleHeight) / 2);
            int rightX = targetArea.Right - visibleWidth;
            int bottomY = targetArea.Bottom - visibleHeight;

            return request.Anchor switch
            {
                RelocateAnchor.TopLeft => (targetArea.Left, targetArea.Top),
                RelocateAnchor.Top => (centerX, targetArea.Top),
                RelocateAnchor.TopRight => (rightX, targetArea.Top),
                RelocateAnchor.Left => (targetArea.Left, centerY),
                RelocateAnchor.Center => (centerX, centerY),
                RelocateAnchor.Right => (rightX, centerY),
                RelocateAnchor.BottomLeft => (targetArea.Left, bottomY),
                RelocateAnchor.Bottom => (centerX, bottomY),
                RelocateAnchor.BottomRight => (rightX, bottomY),
                RelocateAnchor.UserDefined => (
                    request.CustomLeft.HasValue ? targetArea.Left + request.CustomLeft.Value : currentVisible.X,
                    request.CustomTop.HasValue ? targetArea.Top + request.CustomTop.Value : currentVisible.Y),
                _ => (currentVisible.X, currentVisible.Y)
            };
        }

        private static bool TryGetExtendedFrameBounds(IntPtr hWnd, out NativeMethods.RECT extendedRect)
        {
            int hr = NativeMethods.DwmGetWindowAttribute(
                hWnd,
                NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS,
                out extendedRect,
                Marshal.SizeOf<NativeMethods.RECT>());
            return hr == 0 && extendedRect.Width > 0 && extendedRect.Height > 0;
        }

        private static Rectangle GetVirtualScreenBounds()
        {
            int left = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN);
            int top = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN);
            int width = NativeMethods.GetSystemMetrics(NativeMethods.SM_CXVIRTUALSCREEN);
            int height = NativeMethods.GetSystemMetrics(NativeMethods.SM_CYVIRTUALSCREEN);
            return new Rectangle(left, top, width, height);
        }

        private static int ClampCoordinate(int value, int min, int max)
        {
            return max < min ? min : Math.Clamp(value, min, max);
        }
    }
}
