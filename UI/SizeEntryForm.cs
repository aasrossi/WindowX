using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WindowX.Config;
using WindowX.Engine;
using WindowX.Macros;

namespace WindowX.UI
{
    public partial class SizeEntryForm : ScaledDialog
    {
        private const int ActiveMonitorItem = 0;
        private const int AllMonitorsItem = 1;
        private const int FirstMonitorItem = 2;
        private const int MonitorCoordinatesItem = 0;
        private const int WorkAreaCoordinatesItem = 1;

        private readonly SizerMenuEntry _entry;
        private readonly List<int> _monitorNumbers = new List<int>();
        private HotKeyBinding _hotKey;

        public SizeEntryForm(SizerMenuEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (entry.Kind != MenuItemKind.Size)
            {
                throw new ArgumentException("This dialog edits Size entries only.", nameof(entry));
            }

            _entry = entry;
            _hotKey = entry.HotKey.Clone();
            InitializeComponent();
            RememberDesignSize();
            ListMonitors(entry.MonitorIndex);

            descriptionTextBox.Text = entry.Description;
            widthTextBox.Text = entry.WidthExpression;
            heightTextBox.Text = entry.HeightExpression;
            dontResizeCheckBox.Checked = entry.DontResize;
            moveToComboBox.SelectedIndex = (int)entry.Anchor;
            customLeftTextBox.Text = entry.CustomLeftExpression;
            customTopTextBox.Text = entry.CustomTopExpression;
            relativeToComboBox.SelectedIndex = RelativeToItem(entry);
            coordinatesComboBox.SelectedIndex = entry.Space == CoordinateSpace.MonitorBounds
                ? MonitorCoordinatesItem
                : WorkAreaCoordinatesItem;
            allowOutsideBoundsCheckBox.Checked = entry.AllowOutsideBounds;
            HotKeyCapture.Show(_hotKey, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox, hotKeyTextBox);
        }

        // A saved monitor that is unplugged stays in the list, so OK does not lose it.
        private void ListMonitors(int? savedMonitor)
        {
            Screen[] screens = Screen.AllScreens;
            for (int number = 1; number <= screens.Length; number++)
            {
                Rectangle bounds = screens[number - 1].Bounds;
                string name = screens[number - 1].DeviceName.TrimStart('\\', '.');
                _monitorNumbers.Add(number);
                relativeToComboBox.Items.Add(
                    $"{number}: {name} \u2014 {bounds.Width}x{bounds.Height} at ({bounds.X}, {bounds.Y})");
            }

            if (savedMonitor > screens.Length)
            {
                _monitorNumbers.Add(savedMonitor.Value);
                relativeToComboBox.Items.Add($"{savedMonitor}: not connected");
            }
        }

        private int RelativeToItem(SizerMenuEntry entry)
        {
            if (entry.MonitorIndex is int monitor && _monitorNumbers.Contains(monitor))
            {
                return FirstMonitorItem + _monitorNumbers.IndexOf(monitor);
            }

            return entry.Scope == MonitorScope.AllMonitors ? AllMonitorsItem : ActiveMonitorItem;
        }

        private void dontResizeCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            widthTextBox.Enabled = !dontResizeCheckBox.Checked;
            heightTextBox.Enabled = !dontResizeCheckBox.Checked;
        }

        private void moveToComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool userDefined = moveToComboBox.SelectedIndex == (int)RelocateAnchor.UserDefined;
            customLeftTextBox.Enabled = userDefined;
            customTopTextBox.Enabled = userDefined;
        }

        private void hotKeyTextBox_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = !HotKeyCapture.IsDialogKey(e.KeyData);
        }

        private void hotKeyTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            _hotKey = HotKeyCapture.Capture(e, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox, hotKeyTextBox)
                ?? _hotKey;
        }

        private void clearKeyButton_Click(object? sender, EventArgs e)
        {
            _hotKey = new HotKeyBinding();
            HotKeyCapture.Show(_hotKey, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox, hotKeyTextBox);
        }

        private void okButton_Click(object? sender, EventArgs e)
        {
            bool sizeIsValid = dontResizeCheckBox.Checked
                || (CheckFormula(widthTextBox, 1, "Width") && CheckFormula(heightTextBox, 1, "Height"));
            if (!sizeIsValid)
            {
                return;
            }

            bool positionIsValid = moveToComboBox.SelectedIndex != (int)RelocateAnchor.UserDefined
                || (CheckFormula(customLeftTextBox, int.MinValue, "Custom left")
                    && CheckFormula(customTopTextBox, int.MinValue, "Custom top"));
            if (!positionIsValid)
            {
                return;
            }

            HotKeyBinding hotKey = HotKeyCapture.Read(_hotKey, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox);
            if (!HotKeyCapture.Accepts(this, hotKey, _entry.HotKey))
            {
                return;
            }

            int relativeTo = relativeToComboBox.SelectedIndex;
            _entry.Description = descriptionTextBox.Text.Trim();
            _entry.WidthExpression = widthTextBox.Text.Trim();
            _entry.HeightExpression = heightTextBox.Text.Trim();
            _entry.DontResize = dontResizeCheckBox.Checked;
            _entry.Anchor = (RelocateAnchor)moveToComboBox.SelectedIndex;
            _entry.CustomLeftExpression = customLeftTextBox.Text.Trim();
            _entry.CustomTopExpression = customTopTextBox.Text.Trim();
            _entry.Scope = relativeTo == AllMonitorsItem ? MonitorScope.AllMonitors : MonitorScope.ActiveWindowMonitor;
            _entry.MonitorIndex = relativeTo >= FirstMonitorItem ? _monitorNumbers[relativeTo - FirstMonitorItem] : null;
            _entry.Space = coordinatesComboBox.SelectedIndex == MonitorCoordinatesItem
                ? CoordinateSpace.MonitorBounds
                : CoordinateSpace.WorkArea;
            _entry.AllowOutsideBounds = allowOutsideBoundsCheckBox.Checked;
            _entry.HotKey = hotKey;
            DialogResult = DialogResult.OK;
        }

        // Blank is allowed: the engine then keeps the window's current value.
        private bool CheckFormula(TextBox textBox, int minimum, string fieldName)
        {
            string text = textBox.Text.Trim();
            if (text.Length == 0)
            {
                return true;
            }

            string problem;
            if (!SizerExpressionEvaluator.TryValidateSyntax(text, out string error))
            {
                problem = $"{fieldName} is not a valid formula: {error}.";
            }
            else if (!SizerExpressionEvaluator.IsConstant(text))
            {
                // Its value depends on the window, so it is checked when the entry is applied.
                return true;
            }
            else
            {
                try
                {
                    if (SizerExpressionEvaluator.Evaluate(text, new SizerEvalContext()) >= minimum)
                    {
                        return true;
                    }

                    problem = $"{fieldName} must be greater than zero, or blank.";
                }
                catch (SizerScriptException ex)
                {
                    problem = $"{fieldName} cannot be calculated: {ex.Message}.";
                }
            }

            MessageBox.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBox.Focus();
            textBox.SelectAll();
            return false;
        }
    }

    // Shared by the entry dialogs that record a global hotkey.
    internal static class HotKeyCapture
    {
        private const int VK_LWIN = 0x5B;
        private const int VK_RWIN = 0x5C;

        // Tab, Enter and Esc keep their normal dialog meaning when pressed without modifiers.
        public static bool IsDialogKey(Keys keyData) =>
            keyData is Keys.Tab or (Keys.Shift | Keys.Tab) or Keys.Enter or Keys.Escape && !IsWinKeyDown();

        public static HotKeyBinding? FromKeyDown(KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
            if (e.KeyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin)
            {
                return null;
            }

            HotKeyModifiers modifiers = HotKeyModifiers.None;
            if (e.Control)
            {
                modifiers |= HotKeyModifiers.Control;
            }

            if (e.Alt)
            {
                modifiers |= HotKeyModifiers.Alt;
            }

            if (e.Shift)
            {
                modifiers |= HotKeyModifiers.Shift;
            }

            if (IsWinKeyDown())
            {
                modifiers |= HotKeyModifiers.Win;
            }

            return new HotKeyBinding { VirtualKey = (int)e.KeyCode, Modifiers = modifiers };
        }

        // Modifiers held with the key replace the ticks. A key pressed alone keeps them.
        public static HotKeyBinding? Capture(
            KeyEventArgs e, CheckBox shift, CheckBox ctrl, CheckBox win, CheckBox alt, TextBox keyBox)
        {
            HotKeyBinding? pressed = FromKeyDown(e);
            if (pressed is not null)
            {
                if (pressed.Modifiers == HotKeyModifiers.None)
                {
                    pressed.Modifiers = Read(pressed, shift, ctrl, win, alt).Modifiers;
                }

                Show(pressed, shift, ctrl, win, alt, keyBox);
            }

            return pressed;
        }

        public static void Show(
            HotKeyBinding binding, CheckBox shift, CheckBox ctrl, CheckBox win, CheckBox alt, TextBox keyBox)
        {
            shift.Checked = binding.Modifiers.HasFlag(HotKeyModifiers.Shift);
            ctrl.Checked = binding.Modifiers.HasFlag(HotKeyModifiers.Control);
            win.Checked = binding.Modifiers.HasFlag(HotKeyModifiers.Win);
            alt.Checked = binding.Modifiers.HasFlag(HotKeyModifiers.Alt);
            keyBox.Text = new HotKeyBinding { VirtualKey = binding.VirtualKey, Extended = binding.Extended }
                .ToDisplayString();
        }

        public static HotKeyBinding Read(HotKeyBinding key, CheckBox shift, CheckBox ctrl, CheckBox win, CheckBox alt)
        {
            if (key.IsEmpty)
            {
                return new HotKeyBinding();
            }

            HotKeyModifiers modifiers = HotKeyModifiers.None;
            if (shift.Checked)
            {
                modifiers |= HotKeyModifiers.Shift;
            }

            if (ctrl.Checked)
            {
                modifiers |= HotKeyModifiers.Control;
            }

            if (win.Checked)
            {
                modifiers |= HotKeyModifiers.Win;
            }

            if (alt.Checked)
            {
                modifiers |= HotKeyModifiers.Alt;
            }

            return new HotKeyBinding { VirtualKey = key.VirtualKey, Modifiers = modifiers, Extended = key.Extended };
        }

        // A hotkey that was already saved is left alone, so an imported one does not block other edits.
        public static bool Accepts(Form owner, HotKeyBinding hotKey, HotKeyBinding saved)
        {
            bool unchanged = hotKey.VirtualKey == saved.VirtualKey && hotKey.Modifiers == saved.Modifiers;
            if (unchanged || !BlocksTyping(hotKey))
            {
                return true;
            }

            MessageBox.Show(
                owner,
                "Tick Ctrl, Win or Alt for this key. Alone, or with only Shift, it would block normal typing.",
                owner.Text,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        // A global hotkey on a bare or Shift-only key would block normal typing everywhere.
        private static bool BlocksTyping(HotKeyBinding hotKey)
        {
            Keys key = (Keys)hotKey.VirtualKey;
            bool isFunctionKey = key >= Keys.F1 && key <= Keys.F24;
            return !hotKey.IsEmpty && !isFunctionKey
                && (hotKey.Modifiers & ~HotKeyModifiers.Shift) == HotKeyModifiers.None;
        }

        private static bool IsWinKeyDown() => GetKeyState(VK_LWIN) < 0 || GetKeyState(VK_RWIN) < 0;

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);
    }
}
