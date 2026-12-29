namespace WindowX.UI
{
    partial class MacroEntryForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            hotKeyLabel = new Label();
            shiftCheckBox = new CheckBox();
            ctrlCheckBox = new CheckBox();
            winCheckBox = new CheckBox();
            altCheckBox = new CheckBox();
            hotKeyTextBox = new TextBox();
            clearKeyButton = new Button();
            macroLabel = new Label();
            macroTextBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(12, 15);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(70, 15);
            descriptionLabel.TabIndex = 0;
            descriptionLabel.Text = "&Description:";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(100, 12);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(382, 23);
            descriptionTextBox.TabIndex = 1;
            // 
            // hotKeyLabel
            // 
            hotKeyLabel.AutoSize = true;
            hotKeyLabel.Location = new Point(12, 44);
            hotKeyLabel.Name = "hotKeyLabel";
            hotKeyLabel.Size = new Size(48, 15);
            hotKeyLabel.TabIndex = 2;
            hotKeyLabel.Text = "Hot &key:";
            // 
            // shiftCheckBox
            // 
            shiftCheckBox.AutoSize = true;
            shiftCheckBox.Location = new Point(100, 43);
            shiftCheckBox.Name = "shiftCheckBox";
            shiftCheckBox.Size = new Size(50, 19);
            shiftCheckBox.TabIndex = 3;
            shiftCheckBox.Text = "Shift";
            shiftCheckBox.UseVisualStyleBackColor = true;
            // 
            // ctrlCheckBox
            // 
            ctrlCheckBox.AutoSize = true;
            ctrlCheckBox.Location = new Point(156, 43);
            ctrlCheckBox.Name = "ctrlCheckBox";
            ctrlCheckBox.Size = new Size(45, 19);
            ctrlCheckBox.TabIndex = 4;
            ctrlCheckBox.Text = "Ctrl";
            ctrlCheckBox.UseVisualStyleBackColor = true;
            // 
            // winCheckBox
            // 
            winCheckBox.AutoSize = true;
            winCheckBox.Location = new Point(207, 43);
            winCheckBox.Name = "winCheckBox";
            winCheckBox.Size = new Size(46, 19);
            winCheckBox.TabIndex = 5;
            winCheckBox.Text = "Win";
            winCheckBox.UseVisualStyleBackColor = true;
            // 
            // altCheckBox
            // 
            altCheckBox.AutoSize = true;
            altCheckBox.Location = new Point(259, 43);
            altCheckBox.Name = "altCheckBox";
            altCheckBox.Size = new Size(41, 19);
            altCheckBox.TabIndex = 6;
            altCheckBox.Text = "Alt";
            altCheckBox.UseVisualStyleBackColor = true;
            // 
            // hotKeyTextBox
            // 
            hotKeyTextBox.BackColor = SystemColors.Window;
            hotKeyTextBox.Location = new Point(308, 41);
            hotKeyTextBox.Name = "hotKeyTextBox";
            hotKeyTextBox.PlaceholderText = "Press a key";
            hotKeyTextBox.ReadOnly = true;
            hotKeyTextBox.Size = new Size(93, 23);
            hotKeyTextBox.TabIndex = 7;
            hotKeyTextBox.KeyDown += hotKeyTextBox_KeyDown;
            hotKeyTextBox.PreviewKeyDown += hotKeyTextBox_PreviewKeyDown;
            // 
            // clearKeyButton
            // 
            clearKeyButton.Location = new Point(407, 41);
            clearKeyButton.Name = "clearKeyButton";
            clearKeyButton.Size = new Size(75, 23);
            clearKeyButton.TabIndex = 8;
            clearKeyButton.Text = "&Clear Key";
            clearKeyButton.UseVisualStyleBackColor = true;
            clearKeyButton.Click += clearKeyButton_Click;
            // 
            // macroLabel
            // 
            macroLabel.AutoSize = true;
            macroLabel.Location = new Point(12, 76);
            macroLabel.Name = "macroLabel";
            macroLabel.Size = new Size(68, 15);
            macroLabel.TabIndex = 9;
            macroLabel.Text = "&Macro text:";
            // 
            // macroTextBox
            // 
            macroTextBox.AcceptsReturn = true;
            macroTextBox.Font = new Font("Consolas", 10F);
            macroTextBox.Location = new Point(12, 94);
            macroTextBox.Multiline = true;
            macroTextBox.Name = "macroTextBox";
            macroTextBox.ScrollBars = ScrollBars.Both;
            macroTextBox.Size = new Size(470, 200);
            macroTextBox.TabIndex = 10;
            macroTextBox.WordWrap = false;
            // 
            // okButton
            // 
            okButton.Location = new Point(326, 305);
            okButton.Name = "okButton";
            okButton.Size = new Size(75, 23);
            okButton.TabIndex = 11;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(407, 305);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 23);
            cancelButton.TabIndex = 12;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // MacroEntryForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cancelButton;
            ClientSize = new Size(494, 340);
            Controls.Add(descriptionLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(hotKeyLabel);
            Controls.Add(shiftCheckBox);
            Controls.Add(ctrlCheckBox);
            Controls.Add(winCheckBox);
            Controls.Add(altCheckBox);
            Controls.Add(hotKeyTextBox);
            Controls.Add(clearKeyButton);
            Controls.Add(macroLabel);
            Controls.Add(macroTextBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MacroEntryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Macro Entry";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Label hotKeyLabel;
        private CheckBox shiftCheckBox;
        private CheckBox ctrlCheckBox;
        private CheckBox winCheckBox;
        private CheckBox altCheckBox;
        private TextBox hotKeyTextBox;
        private Button clearKeyButton;
        private Label macroLabel;
        private TextBox macroTextBox;
        private Button okButton;
        private Button cancelButton;
    }
}
