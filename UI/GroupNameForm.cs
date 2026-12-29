using System;
using System.Windows.Forms;
using WindowX.Config;

namespace WindowX.UI
{
    public partial class GroupNameForm : ScaledDialog
    {
        private readonly SizerMenuEntry _group;

        public GroupNameForm(SizerMenuEntry group)
        {
            ArgumentNullException.ThrowIfNull(group);
            if (group.Kind != MenuItemKind.Group)
            {
                throw new ArgumentException("This dialog edits Group entries only.", nameof(group));
            }

            _group = group;
            InitializeComponent();
            RememberDesignSize();
            nameTextBox.Text = group.Description;
        }

        private void okButton_Click(object? sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "Enter a name for the group.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            _group.Description = name;
            DialogResult = DialogResult.OK;
        }
    }
}
