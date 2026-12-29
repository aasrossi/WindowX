using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using WindowX.Config;
using WindowX.Runtime;

namespace WindowX.UI
{
    public partial class ConfigForm : ScaledDialog
    {
        private const string FileFilter = "WindowX configuration (*.xml)|*.xml|All files (*.*)|*.*";
        private const string CurrentSizeText = "Current size as new entry...";
        private const string ConfigureText = "Configure...";
        private const string RootText = "WindowX Menu";

        private readonly SizerConfigStore _store;
        private readonly string _configPath;
        private readonly Action<SizerConfiguration> _apply;
        private readonly Func<IReadOnlyList<HotKeyStatus>> _hotKeyStatuses;
        private SizerConfiguration _working;
        private HotKeyBinding _menuKey = new();

        public ConfigForm(
            SizerConfiguration configuration,
            SizerConfigStore store,
            string configPath,
            Action<SizerConfiguration> apply,
            Func<IReadOnlyList<HotKeyStatus>> hotKeyStatuses)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(store);
            ArgumentNullException.ThrowIfNull(configPath);
            ArgumentNullException.ThrowIfNull(apply);
            ArgumentNullException.ThrowIfNull(hotKeyStatuses);

            _store = store;
            _configPath = configPath;
            _apply = apply;
            _hotKeyStatuses = hotKeyStatuses;
            _working = CloneConfiguration(configuration);
            InitializeComponent();
            RememberDesignSize();
            foreach (CheckBox box in settingsGroupBox.Controls.OfType<CheckBox>()
                .Concat(menuHotKeyGroupBox.Controls.OfType<CheckBox>()))
            {
                box.HandleCreated += CheckBox_DpiApplied;
                box.DpiChangedAfterParent += CheckBox_DpiApplied;
            }
            ConfigIcons.AddMenuIcons(menuImageList);
            ConfigIcons.AddHotKeyIcons(hotKeyImageList);

            configPathLinkLabel.Text = configPath;
            string? version = typeof(ConfigForm).Assembly.GetName().Version?.ToString(3);
            aboutLabel.Text = $"WindowX {version}\r\n\r\nResizes and positions windows from a tray menu and global hotkeys.";
            ShowConfiguration();
        }

        // A check box learns its monitor's DPI only when its window is created or moved, which is after
        // the form has sized it, so its group box lays it out again then.
        private static void CheckBox_DpiApplied(object? sender, EventArgs e)
        {
            var box = (CheckBox)sender!;
            box.Parent!.PerformLayout(box, nameof(Control.Bounds));
        }

        private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab == hotKeysTabPage)
            {
                RefreshHotKeys();
            }
        }

        private void menuTreeView_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            UpdateMenuButtons();
        }

        // Clicking empty space clears the selection, so new items can be added at the top level.
        private void menuTreeView_MouseDown(object? sender, MouseEventArgs e)
        {
            if (menuTreeView.HitTest(e.Location).Node is null)
            {
                menuTreeView.SelectedNode = null;
                UpdateMenuButtons();
            }
        }

        private void addSizeButton_Click(object? sender, EventArgs e)
        {
            var entry = new SizerMenuEntry { Kind = MenuItemKind.Size };
            using var dialog = new SizeEntryForm(entry);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                InsertEntry(entry);
            }
        }

        private void addMacroButton_Click(object? sender, EventArgs e)
        {
            var entry = new SizerMenuEntry { Kind = MenuItemKind.Macro };
            using var dialog = new MacroEntryForm(entry);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                InsertEntry(entry);
            }
        }

        private void addOtherButton_Click(object? sender, EventArgs e)
        {
            addOtherMenuStrip.Show(addOtherButton, new Point(0, addOtherButton.Height));
        }

        private void groupMenuItem_Click(object? sender, EventArgs e)
        {
            var entry = new SizerMenuEntry { Kind = MenuItemKind.Group };
            using var dialog = new GroupNameForm(entry);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                InsertEntry(entry);
            }
        }

        private void separatorMenuItem_Click(object? sender, EventArgs e)
        {
            InsertEntry(new SizerMenuEntry { Kind = MenuItemKind.Separator });
        }

        private void currentSizeMenuItem_Click(object? sender, EventArgs e)
        {
            InsertEntry(new SizerMenuEntry { Kind = MenuItemKind.CurrentAsNewEntry, Description = CurrentSizeText });
        }

        private void configureMenuItem_Click(object? sender, EventArgs e)
        {
            InsertEntry(new SizerMenuEntry { Kind = MenuItemKind.Configure, Description = ConfigureText });
        }

        private void duplicateMenuItem_Click(object? sender, EventArgs e)
        {
            TreeNode? node = menuTreeView.SelectedNode;
            if (node?.Tag is not SizerMenuEntry selected)
            {
                return;
            }

            SizerMenuEntry copy = selected.Clone();
            ClearHotKeys(copy, 0);
            List<SizerMenuEntry> siblings = SiblingsOf(node);
            siblings.Insert(siblings.IndexOf(selected) + 1, copy);
            RebuildTree(copy);
        }

        private void editButton_Click(object? sender, EventArgs e)
        {
            if (menuTreeView.SelectedNode?.Tag is not SizerMenuEntry entry)
            {
                return;
            }

            using Form? dialog = entry.Kind switch
            {
                MenuItemKind.Size => new SizeEntryForm(entry),
                MenuItemKind.Macro => new MacroEntryForm(entry),
                MenuItemKind.Group => new GroupNameForm(entry),
                _ => null
            };

            if (dialog?.ShowDialog(this) == DialogResult.OK)
            {
                RebuildTree(entry);
            }
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            TreeNode? node = menuTreeView.SelectedNode;
            if (node?.Tag is not SizerMenuEntry selected)
            {
                return;
            }

            if (selected.Kind == MenuItemKind.Group && selected.Children.Count > 0
                && MessageBox.Show(
                    this,
                    $"Delete the group \"{selected.Description}\" and everything in it?",
                    Text,
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning) != DialogResult.OK)
            {
                return;
            }

            List<SizerMenuEntry> siblings = SiblingsOf(node);
            int index = siblings.IndexOf(selected);
            siblings.RemoveAt(index);
            RebuildTree(siblings.Count > 0
                ? siblings[Math.Min(index, siblings.Count - 1)]
                : node.Parent?.Tag as SizerMenuEntry);
        }

        private void moveUpButton_Click(object? sender, EventArgs e)
        {
            MoveSelected(-1);
        }

        private void moveDownButton_Click(object? sender, EventArgs e)
        {
            MoveSelected(1);
        }

        private void menuHotKeyTextBox_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = !HotKeyCapture.IsDialogKey(e.KeyData);
        }

        private void menuHotKeyTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            HotKeyBinding? captured = HotKeyCapture.Capture(
                e, menuShiftCheckBox, menuCtrlCheckBox, menuWinCheckBox, menuAltCheckBox, menuHotKeyTextBox);
            if (captured is not null)
            {
                _menuKey = captured;
            }
        }

        private void clearMenuHotKeyButton_Click(object? sender, EventArgs e)
        {
            _menuKey = new HotKeyBinding();
            ShowMenuHotKey();
        }

        private void ShowMenuHotKey() => HotKeyCapture.Show(
            _menuKey, menuShiftCheckBox, menuCtrlCheckBox, menuWinCheckBox, menuAltCheckBox, menuHotKeyTextBox);

        private HotKeyBinding ReadMenuHotKey() => HotKeyCapture.Read(
            _menuKey, menuShiftCheckBox, menuCtrlCheckBox, menuWinCheckBox, menuAltCheckBox);

        private void configPathLinkLabel_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!File.Exists(_configPath))
            {
                ShowMessage("The configuration file has not been saved yet. Click Apply first.", MessageBoxIcon.Information);
                return;
            }

            try
            {
                using Process? explorer = Process.Start(ExplorerStartInfo(_configPath));
            }
            catch (Win32Exception ex)
            {
                ShowMessage($"Could not open Explorer: {ex.Message}", MessageBoxIcon.Warning);
            }
        }

        private static ProcessStartInfo ExplorerStartInfo(string path)
        {
            string explorer = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
            return new ProcessStartInfo(explorer, $"/select,\"{Path.GetFullPath(path)}\"");
        }

        private void exportButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = FileFilter, DefaultExt = "xml", FileName = "sizer.xml" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                ExportConfiguration(dialog.FileName);
            }
        }

        private void importButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = FileFilter };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                ImportConfiguration(dialog.FileName);
            }
        }

        private void okButton_Click(object? sender, EventArgs e)
        {
            if (Commit())
            {
                Close();
            }
        }

        // The form is modeless, so DialogResult alone would not close it.
        private void cancelButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void applyButton_Click(object? sender, EventArgs e)
        {
            Commit();
        }

        private bool Commit()
        {
            if (!ReadOptions())
            {
                return false;
            }

            _apply(CloneConfiguration(_working));
            RefreshHotKeys();
            return true;
        }

        private void ExportConfiguration(string path)
        {
            if (!ReadOptions())
            {
                return;
            }

            try
            {
                _store.ExportTo(path, _working);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
            {
                ShowMessage($"Could not export: {ex.Message}", MessageBoxIcon.Warning);
                return;
            }

            ShowMessage($"Exported to {path}", MessageBoxIcon.Information);
        }

        private void ImportConfiguration(string path)
        {
            SizerConfiguration imported;
            try
            {
                imported = _store.ImportFrom(path);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                ShowMessage($"Could not import: {ex.Message}", MessageBoxIcon.Warning);
                return;
            }

            _working = imported;
            ShowConfiguration();
            ShowMessage("Imported. Click OK or Apply to use these settings.", MessageBoxIcon.Information);
        }

        private void ShowMessage(string message, MessageBoxIcon icon) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, icon);

        private void ShowConfiguration()
        {
            SizerOptions options = _working.Options;
            showIconInTrayCheckBox.Checked = options.ShowIconInTray;
            startInSafeModeCheckBox.Checked = options.StartInSafeMode;
            adjustOppositeEdgeCheckBox.Checked = options.AdjustOppositeEdge;
            compensateDwmFrameCheckBox.Checked = options.CompensateDwmFrame;
            tooltipModeComboBox.SelectedIndex = (int)options.TooltipMode;
            _menuKey = options.MenuHotKey.Clone();
            ShowMenuHotKey();
            RebuildTree(null);
            RefreshHotKeys();
        }

        private bool ReadOptions()
        {
            SizerOptions options = _working.Options;
            HotKeyBinding menuHotKey = ReadMenuHotKey();
            if (!HotKeyCapture.Accepts(this, menuHotKey, options.MenuHotKey))
            {
                return false;
            }

            options.MenuHotKey = menuHotKey;
            options.ShowIconInTray = showIconInTrayCheckBox.Checked;
            options.StartInSafeMode = startInSafeModeCheckBox.Checked;
            options.AdjustOppositeEdge = adjustOppositeEdgeCheckBox.Checked;
            options.CompensateDwmFrame = compensateDwmFrameCheckBox.Checked;
            options.TooltipMode = (ResizeTooltipMode)tooltipModeComboBox.SelectedIndex;
            return true;
        }

        private void InsertEntry(SizerMenuEntry entry)
        {
            TreeNode? node = menuTreeView.SelectedNode;
            List<SizerMenuEntry> list = _working.MenuItems;
            int index = list.Count;
            int depth = 0;
            if (node?.Tag is SizerMenuEntry selected)
            {
                if (selected.Kind == MenuItemKind.Group)
                {
                    list = selected.Children;
                    index = list.Count;
                    depth = node.Level;
                }
                else
                {
                    list = SiblingsOf(node);
                    index = list.IndexOf(selected) + 1;
                    depth = node.Level - 1;
                }
            }

            if (depth > SizerMenuEntry.MaxGroupDepth)
            {
                ShowMessage($"Groups cannot be nested more than {SizerMenuEntry.MaxGroupDepth} levels deep.", MessageBoxIcon.Warning);
                return;
            }

            list.Insert(index, entry);
            RebuildTree(entry);
        }

        private void MoveSelected(int offset)
        {
            TreeNode? node = menuTreeView.SelectedNode;
            if (node?.Tag is not SizerMenuEntry selected)
            {
                return;
            }

            List<SizerMenuEntry> siblings = SiblingsOf(node);
            int index = siblings.IndexOf(selected);
            int target = index + offset;
            if (target < 0 || target >= siblings.Count)
            {
                return;
            }

            siblings.RemoveAt(index);
            siblings.Insert(target, selected);
            RebuildTree(selected);
        }

        private List<SizerMenuEntry> SiblingsOf(TreeNode node) =>
            node.Parent?.Tag is SizerMenuEntry group ? group.Children : _working.MenuItems;

        private void RebuildTree(SizerMenuEntry? selected)
        {
            menuTreeView.BeginUpdate();
            menuTreeView.Nodes.Clear();
            TreeNode root = menuTreeView.Nodes.Add(RootText);
            root.ImageKey = root.SelectedImageKey = ConfigIcons.Menu;
            AddNodes(root.Nodes, _working.MenuItems, 0);
            menuTreeView.ExpandAll();
            menuTreeView.SelectedNode = selected is null ? null : FindNode(menuTreeView.Nodes, selected);
            (menuTreeView.SelectedNode ?? root).EnsureVisible();
            menuTreeView.EndUpdate();
            UpdateMenuButtons();
        }

        private static void AddNodes(TreeNodeCollection nodes, List<SizerMenuEntry> entries, int depth)
        {
            foreach (SizerMenuEntry entry in entries)
            {
                TreeNode node = nodes.Add(DescribeInTree(entry));
                node.Tag = entry;
                node.ImageKey = node.SelectedImageKey = entry.Kind.ToString();
                if (entry.Kind == MenuItemKind.Group && depth < SizerMenuEntry.MaxGroupDepth)
                {
                    AddNodes(node.Nodes, entry.Children, depth + 1);
                }
            }
        }

        private static TreeNode? FindNode(TreeNodeCollection nodes, SizerMenuEntry entry)
        {
            foreach (TreeNode node in nodes)
            {
                TreeNode? match = ReferenceEquals(node.Tag, entry) ? node : FindNode(node.Nodes, entry);
                if (match is not null)
                {
                    return match;
                }
            }

            return null;
        }

        private void UpdateMenuButtons()
        {
            TreeNode? node = menuTreeView.SelectedNode;
            SizerMenuEntry? selected = node?.Tag as SizerMenuEntry;
            bool hasSelection = selected is not null;
            duplicateMenuItem.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
            editButton.Enabled = selected?.Kind is MenuItemKind.Size or MenuItemKind.Macro or MenuItemKind.Group;
            moveUpButton.Enabled = hasSelection && node!.Index > 0;
            moveDownButton.Enabled = hasSelection && node!.Index < SiblingsOf(node).Count - 1;
        }

        private void RefreshHotKeys()
        {
            var statuses = new List<HotKeyStatus>(_hotKeyStatuses());
            hotKeysListView.BeginUpdate();
            hotKeysListView.Items.Clear();
            AddHotKeyRow("Popup menu", "popup menu", ReadMenuHotKey(), statuses);
            AddHotKeyRows(_working.MenuItems, string.Empty, 0, statuses);
            hotKeysListView.EndUpdate();
        }

        private void AddHotKeyRows(List<SizerMenuEntry> entries, string prefix, int depth, List<HotKeyStatus> statuses)
        {
            foreach (SizerMenuEntry entry in entries)
            {
                if (entry.Kind == MenuItemKind.Group)
                {
                    if (depth < SizerMenuEntry.MaxGroupDepth)
                    {
                        AddHotKeyRows(entry.Children, $"{prefix}{Describe(entry)} > ", depth + 1, statuses);
                    }
                }
                else if (entry.Kind != MenuItemKind.Separator)
                {
                    AddHotKeyRow(prefix + Describe(entry), entry.Description, entry.HotKey, statuses);
                }
            }
        }

        private void AddHotKeyRow(string name, string registeredName, HotKeyBinding hotKey, List<HotKeyStatus> statuses)
        {
            if (hotKey.IsEmpty)
            {
                return;
            }

            string display = hotKey.ToDisplayString();
            var item = new ListViewItem(new[] { display, name });

            // A change that has not been applied was never registered, so it gets no icon.
            int match = statuses.FindIndex(status => status.HotKey == display && status.Name == registeredName);
            if (match >= 0)
            {
                item.ImageKey = statuses[match].Registered ? ConfigIcons.Registered : ConfigIcons.Failed;
                statuses.RemoveAt(match);
            }

            hotKeysListView.Items.Add(item);
        }

        private static string Describe(SizerMenuEntry entry)
        {
            if (!string.IsNullOrWhiteSpace(entry.Description))
            {
                return entry.Description;
            }

            return entry.Kind switch
            {
                MenuItemKind.Size => $"{entry.WidthExpression} x {entry.HeightExpression}",
                MenuItemKind.CurrentAsNewEntry => CurrentSizeText,
                MenuItemKind.Configure => ConfigureText,
                _ => entry.Kind.ToString()
            };
        }

        private static string DescribeInTree(SizerMenuEntry entry)
        {
            if (entry.Kind == MenuItemKind.Separator)
            {
                return "--------";
            }

            return entry.HotKey.IsEmpty ? Describe(entry) : $"{Describe(entry)}  ({entry.HotKey.ToDisplayString()})";
        }

        // A global hotkey can belong to only one entry, so copies start without one.
        private static void ClearHotKeys(SizerMenuEntry entry, int depth)
        {
            entry.HotKey = new HotKeyBinding();
            if (depth < SizerMenuEntry.MaxGroupDepth)
            {
                foreach (SizerMenuEntry child in entry.Children)
                {
                    ClearHotKeys(child, depth + 1);
                }
            }
        }

        private static SizerConfiguration CloneConfiguration(SizerConfiguration source)
        {
            SizerOptions options = source.Options;
            return new SizerConfiguration
            {
                Options = new SizerOptions
                {
                    ShowIconInTray = options.ShowIconInTray,
                    StartInSafeMode = options.StartInSafeMode,
                    AdjustOppositeEdge = options.AdjustOppositeEdge,
                    TooltipMode = options.TooltipMode,
                    CompensateDwmFrame = options.CompensateDwmFrame,
                    MenuHotKey = options.MenuHotKey.Clone()
                },
                MenuItems = source.MenuItems.ConvertAll(entry => entry.Clone())
            };
        }
    }
}
