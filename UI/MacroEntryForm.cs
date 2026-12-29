using System;
using System.Windows.Forms;
using WindowX.Config;

namespace WindowX.UI
{
    public partial class MacroEntryForm : ScaledDialog
    {
        private readonly SizerMenuEntry _entry;
        private HotKeyBinding _hotKey;

        public MacroEntryForm(SizerMenuEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (entry.Kind != MenuItemKind.Macro)
            {
                throw new ArgumentException("This dialog edits Macro entries only.", nameof(entry));
            }

            _entry = entry;
            _hotKey = entry.HotKey.Clone();
            InitializeComponent();
            RememberDesignSize();
            descriptionTextBox.Text = entry.Description;
            HotKeyCapture.Show(_hotKey, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox, hotKeyTextBox);
            macroTextBox.Text = entry.MacroText;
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
            HotKeyBinding hotKey = HotKeyCapture.Read(_hotKey, shiftCheckBox, ctrlCheckBox, winCheckBox, altCheckBox);
            if (!HotKeyCapture.Accepts(this, hotKey, _entry.HotKey))
            {
                return;
            }

            _entry.Description = descriptionTextBox.Text.Trim();
            _entry.HotKey = hotKey;
            _entry.MacroText = macroTextBox.Text;
            DialogResult = DialogResult.OK;
        }
    }
}
