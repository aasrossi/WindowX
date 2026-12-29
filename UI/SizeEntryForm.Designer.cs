namespace WindowX.UI
{
    partial class SizeEntryForm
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
            widthLabel = new Label();
            widthTextBox = new TextBox();
            heightLabel = new Label();
            heightTextBox = new TextBox();
            dontResizeCheckBox = new CheckBox();
            moveToLabel = new Label();
            moveToComboBox = new ComboBox();
            customLeftLabel = new Label();
            customLeftTextBox = new TextBox();
            customTopLabel = new Label();
            customTopTextBox = new TextBox();
            relativeToLabel = new Label();
            relativeToComboBox = new ComboBox();
            coordinatesLabel = new Label();
            coordinatesComboBox = new ComboBox();
            allowOutsideBoundsCheckBox = new CheckBox();
            hotKeyLabel = new Label();
            shiftCheckBox = new CheckBox();
            ctrlCheckBox = new CheckBox();
            winCheckBox = new CheckBox();
            altCheckBox = new CheckBox();
            hotKeyTextBox = new TextBox();
            clearKeyButton = new Button();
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
            descriptionTextBox.Location = new Point(140, 12);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(382, 23);
            descriptionTextBox.TabIndex = 1;
            // 
            // widthLabel
            // 
            widthLabel.AutoSize = true;
            widthLabel.Location = new Point(12, 44);
            widthLabel.Name = "widthLabel";
            widthLabel.Size = new Size(42, 15);
            widthLabel.TabIndex = 2;
            widthLabel.Text = "&Width:";
            // 
            // widthTextBox
            // 
            widthTextBox.Location = new Point(140, 41);
            widthTextBox.Name = "widthTextBox";
            widthTextBox.Size = new Size(100, 23);
            widthTextBox.TabIndex = 3;
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Location = new Point(12, 73);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new Size(46, 15);
            heightLabel.TabIndex = 4;
            heightLabel.Text = "&Height:";
            // 
            // heightTextBox
            // 
            heightTextBox.Location = new Point(140, 70);
            heightTextBox.Name = "heightTextBox";
            heightTextBox.Size = new Size(100, 23);
            heightTextBox.TabIndex = 5;
            // 
            // dontResizeCheckBox
            // 
            dontResizeCheckBox.AutoSize = true;
            dontResizeCheckBox.Location = new Point(140, 99);
            dontResizeCheckBox.Name = "dontResizeCheckBox";
            dontResizeCheckBox.Size = new Size(87, 19);
            dontResizeCheckBox.TabIndex = 6;
            dontResizeCheckBox.Text = "Don't &resize";
            dontResizeCheckBox.UseVisualStyleBackColor = true;
            dontResizeCheckBox.CheckedChanged += dontResizeCheckBox_CheckedChanged;
            // 
            // moveToLabel
            // 
            moveToLabel.AutoSize = true;
            moveToLabel.Location = new Point(12, 127);
            moveToLabel.Name = "moveToLabel";
            moveToLabel.Size = new Size(55, 15);
            moveToLabel.TabIndex = 7;
            moveToLabel.Text = "&Move to:";
            // 
            // moveToComboBox
            // 
            moveToComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            moveToComboBox.FormattingEnabled = true;
            moveToComboBox.Items.AddRange(new object[] { "Don't Move", "Top Left", "Top", "Top Right", "Left", "Center", "Right", "Bottom Left", "Bottom", "Bottom Right", "User defined..." });
            moveToComboBox.Location = new Point(140, 124);
            moveToComboBox.Name = "moveToComboBox";
            moveToComboBox.Size = new Size(150, 23);
            moveToComboBox.TabIndex = 8;
            moveToComboBox.SelectedIndexChanged += moveToComboBox_SelectedIndexChanged;
            // 
            // customLeftLabel
            // 
            customLeftLabel.AutoSize = true;
            customLeftLabel.Location = new Point(12, 156);
            customLeftLabel.Name = "customLeftLabel";
            customLeftLabel.Size = new Size(73, 15);
            customLeftLabel.TabIndex = 9;
            customLeftLabel.Text = "Custom &left:";
            // 
            // customLeftTextBox
            // 
            customLeftTextBox.Enabled = false;
            customLeftTextBox.Location = new Point(140, 153);
            customLeftTextBox.Name = "customLeftTextBox";
            customLeftTextBox.Size = new Size(100, 23);
            customLeftTextBox.TabIndex = 10;
            // 
            // customTopLabel
            // 
            customTopLabel.AutoSize = true;
            customTopLabel.Location = new Point(12, 185);
            customTopLabel.Name = "customTopLabel";
            customTopLabel.Size = new Size(73, 15);
            customTopLabel.TabIndex = 11;
            customTopLabel.Text = "Custom &top:";
            // 
            // customTopTextBox
            // 
            customTopTextBox.Enabled = false;
            customTopTextBox.Location = new Point(140, 182);
            customTopTextBox.Name = "customTopTextBox";
            customTopTextBox.Size = new Size(100, 23);
            customTopTextBox.TabIndex = 12;
            // 
            // relativeToLabel
            // 
            relativeToLabel.AutoSize = true;
            relativeToLabel.Location = new Point(12, 214);
            relativeToLabel.Name = "relativeToLabel";
            relativeToLabel.Size = new Size(67, 15);
            relativeToLabel.TabIndex = 13;
            relativeToLabel.Text = "Relati&ve To:";
            // 
            // relativeToComboBox
            // 
            relativeToComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            relativeToComboBox.FormattingEnabled = true;
            relativeToComboBox.Items.AddRange(new object[] { "Active monitor", "Area covered by all monitors" });
            relativeToComboBox.Location = new Point(140, 211);
            relativeToComboBox.Name = "relativeToComboBox";
            relativeToComboBox.Size = new Size(382, 23);
            relativeToComboBox.TabIndex = 14;
            // 
            // coordinatesLabel
            // 
            coordinatesLabel.AutoSize = true;
            coordinatesLabel.Location = new Point(12, 243);
            coordinatesLabel.Name = "coordinatesLabel";
            coordinatesLabel.Size = new Size(38, 15);
            coordinatesLabel.TabIndex = 15;
            coordinatesLabel.Text = "Us&ing:";
            // 
            // coordinatesComboBox
            // 
            coordinatesComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            coordinatesComboBox.FormattingEnabled = true;
            coordinatesComboBox.Items.AddRange(new object[] { "Monitor coordinates", "Workarea coordinates" });
            coordinatesComboBox.Location = new Point(140, 240);
            coordinatesComboBox.Name = "coordinatesComboBox";
            coordinatesComboBox.Size = new Size(382, 23);
            coordinatesComboBox.TabIndex = 16;
            // 
            // allowOutsideBoundsCheckBox
            // 
            allowOutsideBoundsCheckBox.AutoSize = true;
            allowOutsideBoundsCheckBox.Location = new Point(298, 126);
            allowOutsideBoundsCheckBox.Name = "allowOutsideBoundsCheckBox";
            allowOutsideBoundsCheckBox.Size = new Size(219, 19);
            allowOutsideBoundsCheckBox.TabIndex = 8;
            allowOutsideBoundsCheckBox.Text = "&Allow move outside screen bounds";
            allowOutsideBoundsCheckBox.UseVisualStyleBackColor = true;
            // 
            // hotKeyLabel
            // 
            hotKeyLabel.AutoSize = true;
            hotKeyLabel.Location = new Point(12, 272);
            hotKeyLabel.Name = "hotKeyLabel";
            hotKeyLabel.Size = new Size(48, 15);
            hotKeyLabel.TabIndex = 17;
            hotKeyLabel.Text = "Hot &key:";
            // 
            // shiftCheckBox
            // 
            shiftCheckBox.AutoSize = true;
            shiftCheckBox.Location = new Point(140, 270);
            shiftCheckBox.Name = "shiftCheckBox";
            shiftCheckBox.Size = new Size(50, 19);
            shiftCheckBox.TabIndex = 18;
            shiftCheckBox.Text = "Shift";
            shiftCheckBox.UseVisualStyleBackColor = true;
            // 
            // ctrlCheckBox
            // 
            ctrlCheckBox.AutoSize = true;
            ctrlCheckBox.Location = new Point(196, 270);
            ctrlCheckBox.Name = "ctrlCheckBox";
            ctrlCheckBox.Size = new Size(45, 19);
            ctrlCheckBox.TabIndex = 19;
            ctrlCheckBox.Text = "Ctrl";
            ctrlCheckBox.UseVisualStyleBackColor = true;
            // 
            // winCheckBox
            // 
            winCheckBox.AutoSize = true;
            winCheckBox.Location = new Point(247, 270);
            winCheckBox.Name = "winCheckBox";
            winCheckBox.Size = new Size(46, 19);
            winCheckBox.TabIndex = 20;
            winCheckBox.Text = "Win";
            winCheckBox.UseVisualStyleBackColor = true;
            // 
            // altCheckBox
            // 
            altCheckBox.AutoSize = true;
            altCheckBox.Location = new Point(299, 270);
            altCheckBox.Name = "altCheckBox";
            altCheckBox.Size = new Size(41, 19);
            altCheckBox.TabIndex = 21;
            altCheckBox.Text = "Alt";
            altCheckBox.UseVisualStyleBackColor = true;
            // 
            // hotKeyTextBox
            // 
            hotKeyTextBox.BackColor = SystemColors.Window;
            hotKeyTextBox.Location = new Point(348, 268);
            hotKeyTextBox.Name = "hotKeyTextBox";
            hotKeyTextBox.PlaceholderText = "Press a key";
            hotKeyTextBox.ReadOnly = true;
            hotKeyTextBox.Size = new Size(93, 23);
            hotKeyTextBox.TabIndex = 22;
            hotKeyTextBox.KeyDown += hotKeyTextBox_KeyDown;
            hotKeyTextBox.PreviewKeyDown += hotKeyTextBox_PreviewKeyDown;
            // 
            // clearKeyButton
            // 
            clearKeyButton.Location = new Point(447, 268);
            clearKeyButton.Name = "clearKeyButton";
            clearKeyButton.Size = new Size(75, 23);
            clearKeyButton.TabIndex = 23;
            clearKeyButton.Text = "&Clear Key";
            clearKeyButton.UseVisualStyleBackColor = true;
            clearKeyButton.Click += clearKeyButton_Click;
            // 
            // okButton
            // 
            okButton.Location = new Point(366, 308);
            okButton.Name = "okButton";
            okButton.Size = new Size(75, 23);
            okButton.TabIndex = 24;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(447, 308);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 23);
            cancelButton.TabIndex = 25;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // SizeEntryForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cancelButton;
            ClientSize = new Size(534, 343);
            Controls.Add(descriptionLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(widthLabel);
            Controls.Add(widthTextBox);
            Controls.Add(heightLabel);
            Controls.Add(heightTextBox);
            Controls.Add(dontResizeCheckBox);
            Controls.Add(moveToLabel);
            Controls.Add(moveToComboBox);
            Controls.Add(allowOutsideBoundsCheckBox);
            Controls.Add(customLeftLabel);
            Controls.Add(customLeftTextBox);
            Controls.Add(customTopLabel);
            Controls.Add(customTopTextBox);
            Controls.Add(relativeToLabel);
            Controls.Add(relativeToComboBox);
            Controls.Add(coordinatesLabel);
            Controls.Add(coordinatesComboBox);
            Controls.Add(hotKeyLabel);
            Controls.Add(shiftCheckBox);
            Controls.Add(ctrlCheckBox);
            Controls.Add(winCheckBox);
            Controls.Add(altCheckBox);
            Controls.Add(hotKeyTextBox);
            Controls.Add(clearKeyButton);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SizeEntryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Size Entry";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Label widthLabel;
        private TextBox widthTextBox;
        private Label heightLabel;
        private TextBox heightTextBox;
        private CheckBox dontResizeCheckBox;
        private Label moveToLabel;
        private ComboBox moveToComboBox;
        private Label customLeftLabel;
        private TextBox customLeftTextBox;
        private Label customTopLabel;
        private TextBox customTopTextBox;
        private Label relativeToLabel;
        private ComboBox relativeToComboBox;
        private Label coordinatesLabel;
        private ComboBox coordinatesComboBox;
        private CheckBox allowOutsideBoundsCheckBox;
        private Label hotKeyLabel;
        private CheckBox shiftCheckBox;
        private CheckBox ctrlCheckBox;
        private CheckBox winCheckBox;
        private CheckBox altCheckBox;
        private TextBox hotKeyTextBox;
        private Button clearKeyButton;
        private Button okButton;
        private Button cancelButton;
    }
}
