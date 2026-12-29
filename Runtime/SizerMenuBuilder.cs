using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowX.Config;

namespace WindowX.Runtime
{
    public sealed class SizerMenuBuilder
    {
        private readonly Action<SizerMenuEntry> _entrySelected;

        public SizerMenuBuilder(Action<SizerMenuEntry> entrySelected)
        {
            ArgumentNullException.ThrowIfNull(entrySelected);
            _entrySelected = entrySelected;
        }

        public ContextMenuStrip Build(IReadOnlyList<SizerMenuEntry> entries)
        {
            ArgumentNullException.ThrowIfNull(entries);

            var menu = new ContextMenuStrip();
            AddEntries(menu.Items, entries, 0);
            return menu;
        }

        private void AddEntries(ToolStripItemCollection items, IReadOnlyList<SizerMenuEntry> entries, int depth)
        {
            foreach (SizerMenuEntry entry in entries)
            {
                if (entry.Kind == MenuItemKind.Separator)
                {
                    items.Add(new ToolStripSeparator());
                    continue;
                }

                var item = new ToolStripMenuItem(GetText(entry));
                if (entry.Kind == MenuItemKind.Group)
                {
                    if (depth < SizerMenuEntry.MaxGroupDepth)
                    {
                        AddEntries(item.DropDownItems, entry.Children, depth + 1);
                    }

                    item.Enabled = item.HasDropDownItems;
                }
                else
                {
                    item.Click += (_, _) => _entrySelected(entry);
                }

                if (!entry.HotKey.IsEmpty)
                {
                    item.ShortcutKeyDisplayString = entry.HotKey.ToDisplayString();
                }

                items.Add(item);
            }
        }

        private static string GetText(SizerMenuEntry entry)
        {
            string text = entry.Description;
            if (string.IsNullOrWhiteSpace(text))
            {
                text = entry.Kind switch
                {
                    MenuItemKind.Size => $"{entry.WidthExpression} x {entry.HeightExpression}",
                    MenuItemKind.CurrentAsNewEntry => "Current size as new entry...",
                    MenuItemKind.Configure => "Configure...",
                    _ => entry.Kind.ToString()
                };
            }

            // A single '&' would be read as a mnemonic marker.
            return text.Replace("&", "&&");
        }
    }
}
