using System.Drawing;

namespace WindowX.Engine
{
    public enum RelocateAnchor
    {
        DontMove,
        TopLeft,
        Top,
        TopRight,
        Left,
        Center,
        Right,
        BottomLeft,
        Bottom,
        BottomRight,
        UserDefined
    }

    public enum MonitorScope
    {
        ActiveWindowMonitor,
        AllMonitors
    }

    public enum CoordinateSpace
    {
        WorkArea,
        MonitorBounds
    }

    public sealed class WindowResizeRequest
    {
        public int? Width { get; set; }

        public int? Height { get; set; }

        public bool DontResize { get; set; }

        public RelocateAnchor Anchor { get; set; } = RelocateAnchor.DontMove;

        public int? CustomLeft { get; set; }

        public int? CustomTop { get; set; }

        public MonitorScope Scope { get; set; } = MonitorScope.ActiveWindowMonitor;

        public CoordinateSpace Space { get; set; } = CoordinateSpace.WorkArea;

        public bool AllowOutsideBounds { get; set; }

        public bool CompensateDwmFrame { get; set; } = true;

        // 1-based index into Screen.AllScreens; overrides Scope when it names a connected monitor.
        public int? MonitorIndex { get; set; }
    }

    public sealed record WindowResizeResult(bool Success, string Message, Rectangle AppliedBounds);
}
