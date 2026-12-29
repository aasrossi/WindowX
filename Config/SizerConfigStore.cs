using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using WindowX.Engine;

namespace WindowX.Config
{
    public sealed class SizerConfigStore
    {
        private const string AppFolderName = "WindowX";
        private const string ConfigFileName = "sizer.xml";
        private const string RootName = "WindowX";
        private const string Sizer4RootName = "sizer";
        private const int MaxSizer4Monitor = 64;
        private const int FormatVersion = 1;
        private const long MaxDocumentCharacters = 4 * 1024 * 1024;

        public string GetDefaultConfigPath()
        {
            string portablePath = Path.Combine(AppContext.BaseDirectory, ConfigFileName);
            if (File.Exists(portablePath))
            {
                return portablePath;
            }

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, AppFolderName, ConfigFileName);
        }

        public SizerConfiguration Load(string path)
        {
            try
            {
                return ImportFrom(path);
            }
            catch (FileNotFoundException)
            {
                return SizerConfiguration.CreateDefault();
            }
            catch (DirectoryNotFoundException)
            {
                return SizerConfiguration.CreateDefault();
            }
        }

        public void Save(string path, SizerConfiguration config)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            ArgumentNullException.ThrowIfNull(config);

            XDocument document = BuildDocument(config);
            string fullPath = Path.GetFullPath(path);
            string? directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true,
                NewLineHandling = NewLineHandling.Entitize
            };

            // Write beside the target, then swap, so a failed save keeps the old file intact.
            string tempPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
            try
            {
                using (XmlWriter writer = XmlWriter.Create(tempPath, settings))
                {
                    document.Save(writer);
                }

                File.Move(tempPath, fullPath, true);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }

        public SizerConfiguration ImportFrom(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = MaxDocumentCharacters
            };

            using FileStream stream = File.OpenRead(path);
            try
            {
                using XmlReader reader = XmlReader.Create(stream, settings);
                return ParseDocument(XDocument.Load(reader));
            }
            catch (XmlException ex)
            {
                throw new InvalidDataException($"Configuration file is not valid XML: {ex.Message}", ex);
            }
        }

        public void ExportTo(string path, SizerConfiguration config) => Save(path, config);

        private static XDocument BuildDocument(SizerConfiguration config)
        {
            SizerOptions options = config.Options;
            var optionsElement = new XElement(
                "Options",
                new XAttribute(nameof(SizerOptions.ShowIconInTray), options.ShowIconInTray),
                new XAttribute(nameof(SizerOptions.StartInSafeMode), options.StartInSafeMode),
                new XAttribute(nameof(SizerOptions.AdjustOppositeEdge), options.AdjustOppositeEdge),
                new XAttribute(nameof(SizerOptions.TooltipMode), options.TooltipMode),
                new XAttribute(nameof(SizerOptions.CompensateDwmFrame), options.CompensateDwmFrame),
                BuildHotKey(nameof(SizerOptions.MenuHotKey), options.MenuHotKey));

            var itemsElement = new XElement("MenuItems");
            foreach (SizerMenuEntry entry in config.MenuItems)
            {
                itemsElement.Add(BuildEntry(entry, 0));
            }

            return new XDocument(
                new XElement(
                    RootName,
                    new XAttribute("Version", FormatVersion),
                    optionsElement,
                    itemsElement));
        }

        private static XElement BuildEntry(SizerMenuEntry entry, int depth)
        {
            if (depth > SizerMenuEntry.MaxGroupDepth)
            {
                throw new InvalidOperationException(
                    $"Menu groups are nested more than {SizerMenuEntry.MaxGroupDepth} levels deep.");
            }

            var element = new XElement(
                "Item",
                new XAttribute(nameof(SizerMenuEntry.Kind), entry.Kind),
                new XAttribute(nameof(SizerMenuEntry.Description), entry.Description),
                new XAttribute(nameof(SizerMenuEntry.WidthExpression), entry.WidthExpression),
                new XAttribute(nameof(SizerMenuEntry.HeightExpression), entry.HeightExpression),
                new XAttribute(nameof(SizerMenuEntry.DontResize), entry.DontResize),
                new XAttribute(nameof(SizerMenuEntry.Anchor), entry.Anchor),
                new XAttribute(nameof(SizerMenuEntry.CustomLeftExpression), entry.CustomLeftExpression),
                new XAttribute(nameof(SizerMenuEntry.CustomTopExpression), entry.CustomTopExpression),
                new XAttribute(nameof(SizerMenuEntry.Scope), entry.Scope),
                new XAttribute(nameof(SizerMenuEntry.Space), entry.Space),
                new XAttribute(nameof(SizerMenuEntry.AllowOutsideBounds), entry.AllowOutsideBounds),
                new XAttribute(nameof(SizerMenuEntry.MacroText), entry.MacroText));

            if (entry.MonitorIndex is int monitorIndex)
            {
                element.Add(new XAttribute(nameof(SizerMenuEntry.MonitorIndex), monitorIndex));
            }

            if (!entry.HotKey.IsEmpty)
            {
                element.Add(BuildHotKey(nameof(SizerMenuEntry.HotKey), entry.HotKey));
            }

            foreach (SizerMenuEntry child in entry.Children)
            {
                element.Add(BuildEntry(child, depth + 1));
            }

            return element;
        }

        private static XElement BuildHotKey(string elementName, HotKeyBinding hotKey)
        {
            return new XElement(
                elementName,
                new XAttribute(nameof(HotKeyBinding.VirtualKey), hotKey.VirtualKey),
                new XAttribute(nameof(HotKeyBinding.Modifiers), hotKey.Modifiers),
                new XAttribute(nameof(HotKeyBinding.Extended), hotKey.Extended));
        }

        private static SizerConfiguration ParseDocument(XDocument document)
        {
            XElement? root = document.Root;
            if (root is not null && root.Name == Sizer4RootName)
            {
                return ParseSizer4(root);
            }

            if (root is null || root.Name != RootName)
            {
                throw new InvalidDataException("File is not a WindowX or Sizer 4 configuration.");
            }

            int version = ReadInt(root, "Version", FormatVersion);
            if (version > FormatVersion)
            {
                throw new InvalidDataException($"Configuration version {version} is newer than this program supports.");
            }

            var config = new SizerConfiguration();
            XElement? optionsElement = root.Element("Options");
            if (optionsElement is not null)
            {
                config.Options = ParseOptions(optionsElement);
            }

            foreach (XElement item in root.Elements("MenuItems").Elements("Item"))
            {
                config.MenuItems.Add(ParseEntry(item, 0));
            }

            return config;
        }

        private static SizerOptions ParseOptions(XElement element)
        {
            var options = new SizerOptions();
            options.ShowIconInTray = ReadBool(element, nameof(SizerOptions.ShowIconInTray), options.ShowIconInTray);
            options.StartInSafeMode = ReadBool(element, nameof(SizerOptions.StartInSafeMode), options.StartInSafeMode);
            options.AdjustOppositeEdge = ReadBool(element, nameof(SizerOptions.AdjustOppositeEdge), options.AdjustOppositeEdge);
            options.TooltipMode = ReadEnum(element, nameof(SizerOptions.TooltipMode), options.TooltipMode);
            options.CompensateDwmFrame = ReadBool(element, nameof(SizerOptions.CompensateDwmFrame), options.CompensateDwmFrame);

            XElement? hotKeyElement = element.Element(nameof(SizerOptions.MenuHotKey));
            if (hotKeyElement is not null)
            {
                options.MenuHotKey = ParseHotKey(hotKeyElement);
            }

            return options;
        }

        private static SizerMenuEntry ParseEntry(XElement element, int depth)
        {
            if (depth > SizerMenuEntry.MaxGroupDepth)
            {
                throw new InvalidDataException(
                    $"Menu groups are nested more than {SizerMenuEntry.MaxGroupDepth} levels deep.");
            }

            var entry = new SizerMenuEntry();
            entry.Kind = ReadEnum(element, nameof(SizerMenuEntry.Kind), entry.Kind);
            entry.Description = ReadText(element, nameof(SizerMenuEntry.Description));
            entry.WidthExpression = ReadText(element, nameof(SizerMenuEntry.WidthExpression));
            entry.HeightExpression = ReadText(element, nameof(SizerMenuEntry.HeightExpression));
            entry.DontResize = ReadBool(element, nameof(SizerMenuEntry.DontResize), entry.DontResize);
            entry.Anchor = ReadEnum(element, nameof(SizerMenuEntry.Anchor), entry.Anchor);
            entry.CustomLeftExpression = ReadText(element, nameof(SizerMenuEntry.CustomLeftExpression));
            entry.CustomTopExpression = ReadText(element, nameof(SizerMenuEntry.CustomTopExpression));
            entry.Scope = ReadEnum(element, nameof(SizerMenuEntry.Scope), entry.Scope);
            entry.Space = ReadEnum(element, nameof(SizerMenuEntry.Space), entry.Space);
            entry.AllowOutsideBounds = ReadBool(element, nameof(SizerMenuEntry.AllowOutsideBounds), entry.AllowOutsideBounds);
            entry.MacroText = ReadText(element, nameof(SizerMenuEntry.MacroText));
            if (element.Attribute(nameof(SizerMenuEntry.MonitorIndex)) is not null)
            {
                int monitorIndex = ReadInt(element, nameof(SizerMenuEntry.MonitorIndex), 0);
                entry.MonitorIndex = monitorIndex >= 1
                    ? monitorIndex
                    : throw CreateValueException(element, nameof(SizerMenuEntry.MonitorIndex));
            }

            XElement? hotKeyElement = element.Element(nameof(SizerMenuEntry.HotKey));
            if (hotKeyElement is not null)
            {
                entry.HotKey = ParseHotKey(hotKeyElement);
            }

            foreach (XElement child in element.Elements("Item"))
            {
                entry.Children.Add(ParseEntry(child, depth + 1));
            }

            return entry;
        }

        // The native Sizer 4 file: <sizer> holding <options> and <menu>, with flags written as 0 or 1.
        private static SizerConfiguration ParseSizer4(XElement root)
        {
            var config = new SizerConfiguration();
            XElement? optionsElement = root.Element("options");
            if (optionsElement is not null)
            {
                config.Options = ParseSizer4Options(optionsElement);
            }

            foreach (XElement item in root.Elements("menu").Elements())
            {
                config.MenuItems.Add(ParseSizer4Item(item, 0));
            }

            return config;
        }

        private static SizerOptions ParseSizer4Options(XElement element)
        {
            var options = new SizerOptions();
            options.ShowIconInTray = ReadFlag(element, "showIconInTray", options.ShowIconInTray);
            options.StartInSafeMode = ReadFlag(element, "startInSafeMode", options.StartInSafeMode);
            options.AdjustOppositeEdge = ReadFlag(element, "adjustOppositeEdge", options.AdjustOppositeEdge);
            options.CompensateDwmFrame = ReadFlag(element, "useDwmExtendedFrames", options.CompensateDwmFrame);
            // The number is taken to follow ResizeTooltipMode's order: none, size, position, both.
            options.TooltipMode = ReadEnum(element, "tooltipOption", options.TooltipMode);
            if (element.Attribute("hotKey") is not null)
            {
                options.MenuHotKey = ParseSizer4HotKey(element);
            }

            return options;
        }

        private static SizerMenuEntry ParseSizer4Item(XElement element, int depth)
        {
            if (depth > SizerMenuEntry.MaxGroupDepth)
            {
                throw new InvalidDataException(
                    $"Menu groups are nested more than {SizerMenuEntry.MaxGroupDepth} levels deep.");
            }

            var entry = new SizerMenuEntry
            {
                Description = ReadText(element, "description"),
                HotKey = ParseSizer4HotKey(element)
            };

            switch (element.Name.LocalName)
            {
                case "resize":
                case "entry":
                    ReadSizer4Size(element, entry);
                    break;
                case "macro":
                    entry.Kind = MenuItemKind.Macro;
                    // XML gives bare line feeds, which a Windows TextBox does not show as new lines.
                    entry.MacroText = element.Value.Trim().ReplaceLineEndings("\r\n");
                    break;
                case "group":
                    entry.Kind = MenuItemKind.Group;
                    foreach (XElement child in element.Elements())
                    {
                        entry.Children.Add(ParseSizer4Item(child, depth + 1));
                    }

                    break;
                case "separator":
                    entry.Kind = MenuItemKind.Separator;
                    break;
                case "template":
                    entry.Kind = MenuItemKind.CurrentAsNewEntry;
                    entry.Description = "Current size as new entry...";
                    break;
                case "configDialog":
                    entry.Kind = MenuItemKind.Configure;
                    entry.Description = "Configure...";
                    break;
                default:
                    // Skipping it would silently drop the item at the next save.
                    throw new InvalidDataException($"Unknown Sizer menu item <{element.Name.LocalName}>.");
            }

            return entry;
        }

        private static void ReadSizer4Size(XElement element, SizerMenuEntry entry)
        {
            entry.WidthExpression = ReadText(element, "width").Trim();
            entry.HeightExpression = ReadText(element, "height").Trim();
            entry.DontResize = ReadFlag(element, "noresize", false);
            // relocate numbers follow RelocateAnchor's order: 0 stay, 1 to 9 grid positions, 10 custom.
            entry.Anchor = ReadEnum(element, "relocate", RelocateAnchor.DontMove);
            entry.CustomLeftExpression = ReadText(element, "left").Trim();
            entry.CustomTopExpression = ReadText(element, "top").Trim();

            // relocateCoords 1 is the work area, 0 the whole monitor. It has no use if the window stays put.
            bool workArea = ReadFlag(element, "relocateCoords", true) && entry.Anchor != RelocateAnchor.DontMove;
            entry.Space = workArea ? CoordinateSpace.WorkArea : CoordinateSpace.MonitorBounds;

            // monitor -2 is the window's own monitor; -1 is taken as all monitors, 0 and up as a 0-based number.
            int monitor = ReadInt(element, "monitor", -2);
            if (monitor == -1)
            {
                entry.Scope = MonitorScope.AllMonitors;
            }
            else if (monitor >= 0 && monitor < MaxSizer4Monitor)
            {
                entry.MonitorIndex = monitor + 1;
            }
            else if (monitor != -2)
            {
                throw CreateValueException(element, "monitor");
            }
        }

        private static HotKeyBinding ParseSizer4HotKey(XElement element)
        {
            int virtualKey = ReadInt(element, "hotKey", 0);
            if (virtualKey < 0 || virtualKey > 0xFF)
            {
                throw CreateValueException(element, "hotKey");
            }

            // The number holds the Win32 MOD_ flags, which HotKeyModifiers also uses.
            int modifiers = ReadInt(element, "hotKeyModifiers", 0);
            if (modifiers < 0 || modifiers > 0xF)
            {
                throw CreateValueException(element, "hotKeyModifiers");
            }

            return new HotKeyBinding
            {
                VirtualKey = virtualKey,
                Modifiers = (HotKeyModifiers)modifiers,
                Extended = ReadFlag(element, "hotKeyExtended", false)
            };
        }

        private static bool ReadFlag(XElement element, string name, bool fallback)
        {
            return (string?)element.Attribute(name) switch
            {
                null => fallback,
                "0" => false,
                "1" => true,
                _ => throw CreateValueException(element, name)
            };
        }

        private static HotKeyBinding ParseHotKey(XElement element)
        {
            const HotKeyModifiers allModifiers =
                HotKeyModifiers.Alt | HotKeyModifiers.Control | HotKeyModifiers.Shift | HotKeyModifiers.Win;

            int virtualKey = ReadInt(element, nameof(HotKeyBinding.VirtualKey), 0);
            if (virtualKey < 0 || virtualKey > 0xFF)
            {
                throw CreateValueException(element, nameof(HotKeyBinding.VirtualKey));
            }

            HotKeyModifiers modifiers = HotKeyModifiers.None;
            string modifierText = ReadText(element, nameof(HotKeyBinding.Modifiers));
            if (modifierText.Length > 0
                && (!Enum.TryParse(modifierText, out modifiers) || (modifiers & ~allModifiers) != 0))
            {
                throw CreateValueException(element, nameof(HotKeyBinding.Modifiers));
            }

            return new HotKeyBinding
            {
                VirtualKey = virtualKey,
                Modifiers = modifiers,
                Extended = ReadBool(element, nameof(HotKeyBinding.Extended), false)
            };
        }

        private static string ReadText(XElement element, string name)
        {
            return (string?)element.Attribute(name) ?? string.Empty;
        }

        private static bool ReadBool(XElement element, string name, bool fallback)
        {
            string? text = (string?)element.Attribute(name);
            if (text is null)
            {
                return fallback;
            }

            return bool.TryParse(text, out bool value) ? value : throw CreateValueException(element, name);
        }

        private static int ReadInt(XElement element, string name, int fallback)
        {
            string? text = (string?)element.Attribute(name);
            if (text is null)
            {
                return fallback;
            }

            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                ? value
                : throw CreateValueException(element, name);
        }

        private static TEnum ReadEnum<TEnum>(XElement element, string name, TEnum fallback)
            where TEnum : struct, Enum
        {
            string? text = (string?)element.Attribute(name);
            if (text is null)
            {
                return fallback;
            }

            return Enum.TryParse(text, out TEnum value) && Enum.IsDefined(value)
                ? value
                : throw CreateValueException(element, name);
        }

        private static InvalidDataException CreateValueException(XElement element, string name)
        {
            return new InvalidDataException($"Invalid value for '{name}' on <{element.Name.LocalName}> in the configuration.");
        }
    }
}
