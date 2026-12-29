using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using WindowX.Engine;

namespace WindowX.Config
{
    public enum MenuItemKind
    {
        Size,
        Macro,
        Group,
        Separator,
        Configure,
        CurrentAsNewEntry
    }

    public enum ResizeTooltipMode
    {
        None,
        Size,
        Position,
        PositionAndSize
    }

    [Flags]
    public enum HotKeyModifiers
    {
        None = 0,
        Alt = 1,
        Control = 2,
        Shift = 4,
        Win = 8
    }

    public sealed class HotKeyBinding
    {
        public int VirtualKey { get; set; }

        public HotKeyModifiers Modifiers { get; set; }

        public bool Extended { get; set; }

        public bool IsEmpty => VirtualKey == 0;

        public string ToDisplayString()
        {
            if (IsEmpty)
            {
                return string.Empty;
            }

            var parts = new List<string>();
            if (Modifiers.HasFlag(HotKeyModifiers.Control))
            {
                parts.Add("Ctrl");
            }

            if (Modifiers.HasFlag(HotKeyModifiers.Alt))
            {
                parts.Add("Alt");
            }

            if (Modifiers.HasFlag(HotKeyModifiers.Shift))
            {
                parts.Add("Shift");
            }

            if (Modifiers.HasFlag(HotKeyModifiers.Win))
            {
                parts.Add("Win");
            }

            parts.Add(GetKeyName());
            return string.Join("+", parts);
        }

        public HotKeyBinding Clone() => (HotKeyBinding)MemberwiseClone();

        private string GetKeyName()
        {
            Keys key = (Keys)VirtualKey;
            if (key >= Keys.D0 && key <= Keys.D9)
            {
                return (VirtualKey - (int)Keys.D0).ToString(CultureInfo.InvariantCulture);
            }

            return key switch
            {
                Keys.Enter => Extended ? "Num Enter" : "Enter",
                Keys.Back => "Backspace",
                Keys.Escape => "Esc",
                Keys.PageUp => "PageUp",
                Keys.PageDown => "PageDown",
                Keys.PrintScreen => "PrintScreen",
                Keys.CapsLock => "CapsLock",
                Keys.OemSemicolon => ";",
                Keys.Oemplus => "=",
                Keys.Oemcomma => ",",
                Keys.OemMinus => "-",
                Keys.OemPeriod => ".",
                Keys.OemQuestion => "/",
                Keys.Oemtilde => "`",
                Keys.OemOpenBrackets => "[",
                Keys.OemPipe => "\\",
                Keys.OemCloseBrackets => "]",
                Keys.OemQuotes => "'",
                _ => Enum.IsDefined(key) ? key.ToString() : $"VK{VirtualKey}"
            };
        }
    }

    public sealed class SizerMenuEntry
    {
        public const int MaxGroupDepth = 16;

        public MenuItemKind Kind { get; set; } = MenuItemKind.Size;

        public string Description { get; set; } = string.Empty;

        public string WidthExpression { get; set; } = string.Empty;

        public string HeightExpression { get; set; } = string.Empty;

        public bool DontResize { get; set; }

        public RelocateAnchor Anchor { get; set; } = RelocateAnchor.DontMove;

        public string CustomLeftExpression { get; set; } = string.Empty;

        public string CustomTopExpression { get; set; } = string.Empty;

        public MonitorScope Scope { get; set; } = MonitorScope.ActiveWindowMonitor;

        public CoordinateSpace Space { get; set; } = CoordinateSpace.WorkArea;

        public bool AllowOutsideBounds { get; set; }

        public int? MonitorIndex { get; set; }

        public HotKeyBinding HotKey { get; set; } = new HotKeyBinding();

        public string MacroText { get; set; } = string.Empty;

        public List<SizerMenuEntry> Children { get; set; } = new List<SizerMenuEntry>();

        public SizerMenuEntry Clone() => Clone(0);

        private SizerMenuEntry Clone(int depth)
        {
            if (depth > MaxGroupDepth)
            {
                throw new InvalidOperationException($"Menu groups are nested more than {MaxGroupDepth} levels deep.");
            }

            var copy = (SizerMenuEntry)MemberwiseClone();
            copy.HotKey = HotKey.Clone();
            copy.Children = Children.ConvertAll(child => child.Clone(depth + 1));
            return copy;
        }
    }

    public sealed class SizerOptions
    {
        public bool ShowIconInTray { get; set; } = true;

        public bool StartInSafeMode { get; set; }

        public bool AdjustOppositeEdge { get; set; }

        public ResizeTooltipMode TooltipMode { get; set; } = ResizeTooltipMode.Size;

        public bool CompensateDwmFrame { get; set; } = true;

        public HotKeyBinding MenuHotKey { get; set; } = new HotKeyBinding
        {
            VirtualKey = (int)Keys.Z,
            Modifiers = HotKeyModifiers.Control | HotKeyModifiers.Win
        };
    }

    public sealed class SizerConfiguration
    {
        public SizerOptions Options { get; set; } = new SizerOptions();

        public List<SizerMenuEntry> MenuItems { get; set; } = new List<SizerMenuEntry>();

        public static SizerConfiguration CreateDefault()
        {
            var configuration = new SizerConfiguration();
            List<SizerMenuEntry> items = configuration.MenuItems;
            items.Add(new SizerMenuEntry { Kind = MenuItemKind.Separator });
            items.Add(CreateGamingSize(
                "Gaming Window (R)", "2560", "1395", RelocateAnchor.BottomRight, CoordinateSpace.MonitorBounds, Keys.R));
            items.Add(CreateGamingSize(
                "Gaming Window (L)", "2560", "1395", RelocateAnchor.BottomLeft, CoordinateSpace.MonitorBounds, Keys.L));
            items.Add(CreateGamingSize(
                "Gaming Window (F)", "5210", "1440", RelocateAnchor.DontMove, CoordinateSpace.WorkArea, Keys.OemPeriod));
            items.Add(new SizerMenuEntry { Kind = MenuItemKind.Separator });
            items.Add(new SizerMenuEntry
            {
                Kind = MenuItemKind.CurrentAsNewEntry,
                Description = "Current size as new entry..."
            });
            return configuration;
        }

        private static SizerMenuEntry CreateGamingSize(
            string description, string width, string height, RelocateAnchor anchor, CoordinateSpace space, Keys key) =>
            new SizerMenuEntry
            {
                Description = description,
                WidthExpression = width,
                HeightExpression = height,
                Anchor = anchor,
                MonitorIndex = 1,
                Space = space,
                HotKey = new HotKeyBinding { VirtualKey = (int)key, Modifiers = HotKeyModifiers.Control }
            };
    }
}
