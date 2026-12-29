namespace WindowX.UI
{
    partial class ConfigForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigForm));
            tabControl = new TabControl();
            menuTabPage = new TabPage();
            menuTreeView = new TreeView();
            menuImageList = new ImageList(components);
            moveUpButton = new Button();
            moveDownButton = new Button();
            editButton = new Button();
            addSizeButton = new Button();
            addMacroButton = new Button();
            addOtherButton = new Button();
            deleteButton = new Button();
            optionsTabPage = new TabPage();
            settingsGroupBox = new GroupBox();
            showIconInTrayCheckBox = new CheckBox();
            startInSafeModeCheckBox = new CheckBox();
            adjustOppositeEdgeCheckBox = new CheckBox();
            compensateDwmFrameCheckBox = new CheckBox();
            tooltipGroupBox = new GroupBox();
            tooltipModeLabel = new Label();
            tooltipModeComboBox = new ComboBox();
            menuHotKeyGroupBox = new GroupBox();
            menuHotKeyLabel = new Label();
            menuShiftCheckBox = new CheckBox();
            menuCtrlCheckBox = new CheckBox();
            menuWinCheckBox = new CheckBox();
            menuAltCheckBox = new CheckBox();
            menuHotKeyTextBox = new TextBox();
            clearMenuHotKeyButton = new Button();
            hotKeysTabPage = new TabPage();
            hotKeysListView = new ListView();
            hotKeyColumnHeader = new ColumnHeader();
            entryColumnHeader = new ColumnHeader();
            hotKeyImageList = new ImageList(components);
            loadSaveTabPage = new TabPage();
            configPathLabel = new Label();
            configPathLinkLabel = new LinkLabel();
            exportButton = new Button();
            importButton = new Button();
            aboutTabPage = new TabPage();
            aboutLabel = new Label();
            addOtherMenuStrip = new ContextMenuStrip(components);
            groupMenuItem = new ToolStripMenuItem();
            separatorMenuItem = new ToolStripMenuItem();
            configureMenuItem = new ToolStripMenuItem();
            currentSizeMenuItem = new ToolStripMenuItem();
            duplicateMenuItem = new ToolStripMenuItem();
            applyButton = new Button();
            cancelButton = new Button();
            okButton = new Button();
            tabControl.SuspendLayout();
            menuTabPage.SuspendLayout();
            optionsTabPage.SuspendLayout();
            settingsGroupBox.SuspendLayout();
            tooltipGroupBox.SuspendLayout();
            menuHotKeyGroupBox.SuspendLayout();
            hotKeysTabPage.SuspendLayout();
            loadSaveTabPage.SuspendLayout();
            aboutTabPage.SuspendLayout();
            addOtherMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(menuTabPage);
            tabControl.Controls.Add(optionsTabPage);
            tabControl.Controls.Add(hotKeysTabPage);
            tabControl.Controls.Add(loadSaveTabPage);
            tabControl.Controls.Add(aboutTabPage);
            tabControl.Location = new Point(12, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(616, 418);
            tabControl.TabIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // menuTabPage
            // 
            menuTabPage.Controls.Add(menuTreeView);
            menuTabPage.Controls.Add(moveUpButton);
            menuTabPage.Controls.Add(moveDownButton);
            menuTabPage.Controls.Add(editButton);
            menuTabPage.Controls.Add(addSizeButton);
            menuTabPage.Controls.Add(addMacroButton);
            menuTabPage.Controls.Add(addOtherButton);
            menuTabPage.Controls.Add(deleteButton);
            menuTabPage.Location = new Point(4, 24);
            menuTabPage.Name = "menuTabPage";
            menuTabPage.Padding = new Padding(3);
            menuTabPage.Size = new Size(608, 390);
            menuTabPage.TabIndex = 0;
            menuTabPage.Text = "Menu";
            menuTabPage.UseVisualStyleBackColor = true;
            // 
            // menuTreeView
            // 
            menuTreeView.HideSelection = false;
            menuTreeView.ImageIndex = 0;
            menuTreeView.ImageList = menuImageList;
            menuTreeView.Location = new Point(8, 8);
            menuTreeView.Name = "menuTreeView";
            menuTreeView.SelectedImageIndex = 0;
            menuTreeView.ShowLines = false;
            menuTreeView.Size = new Size(440, 374);
            menuTreeView.TabIndex = 0;
            menuTreeView.AfterSelect += menuTreeView_AfterSelect;
            menuTreeView.MouseDown += menuTreeView_MouseDown;
            // 
            // menuImageList
            // 
            menuImageList.ColorDepth = ColorDepth.Depth32Bit;
            menuImageList.ImageSize = new Size(16, 16);
            menuImageList.TransparentColor = Color.Transparent;
            // 
            // moveUpButton
            // 
            moveUpButton.Location = new Point(456, 8);
            moveUpButton.Name = "moveUpButton";
            moveUpButton.Size = new Size(144, 26);
            moveUpButton.TabIndex = 1;
            moveUpButton.Text = "Move Up";
            moveUpButton.UseVisualStyleBackColor = true;
            moveUpButton.Click += moveUpButton_Click;
            // 
            // moveDownButton
            // 
            moveDownButton.Location = new Point(456, 37);
            moveDownButton.Name = "moveDownButton";
            moveDownButton.Size = new Size(144, 26);
            moveDownButton.TabIndex = 2;
            moveDownButton.Text = "Move Down";
            moveDownButton.UseVisualStyleBackColor = true;
            moveDownButton.Click += moveDownButton_Click;
            // 
            // editButton
            // 
            editButton.Location = new Point(456, 79);
            editButton.Name = "editButton";
            editButton.Size = new Size(144, 26);
            editButton.TabIndex = 3;
            editButton.Text = "Edit...";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // addSizeButton
            // 
            addSizeButton.Location = new Point(456, 121);
            addSizeButton.Name = "addSizeButton";
            addSizeButton.Size = new Size(144, 26);
            addSizeButton.TabIndex = 4;
            addSizeButton.Text = "Add Size";
            addSizeButton.UseVisualStyleBackColor = true;
            addSizeButton.Click += addSizeButton_Click;
            // 
            // addMacroButton
            // 
            addMacroButton.Location = new Point(456, 150);
            addMacroButton.Name = "addMacroButton";
            addMacroButton.Size = new Size(144, 26);
            addMacroButton.TabIndex = 5;
            addMacroButton.Text = "Add Macro";
            addMacroButton.UseVisualStyleBackColor = true;
            addMacroButton.Click += addMacroButton_Click;
            // 
            // addOtherButton
            // 
            addOtherButton.Location = new Point(456, 179);
            addOtherButton.Name = "addOtherButton";
            addOtherButton.Size = new Size(144, 26);
            addOtherButton.TabIndex = 6;
            addOtherButton.Text = "Add Other...";
            addOtherButton.UseVisualStyleBackColor = true;
            addOtherButton.Click += addOtherButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(456, 221);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(144, 26);
            deleteButton.TabIndex = 7;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // optionsTabPage
            // 
            optionsTabPage.Controls.Add(settingsGroupBox);
            optionsTabPage.Controls.Add(tooltipGroupBox);
            optionsTabPage.Controls.Add(menuHotKeyGroupBox);
            optionsTabPage.Location = new Point(4, 24);
            optionsTabPage.Name = "optionsTabPage";
            optionsTabPage.Padding = new Padding(3);
            optionsTabPage.Size = new Size(608, 390);
            optionsTabPage.TabIndex = 1;
            optionsTabPage.Text = "Options";
            optionsTabPage.UseVisualStyleBackColor = true;
            // 
            // settingsGroupBox
            // 
            settingsGroupBox.Controls.Add(showIconInTrayCheckBox);
            settingsGroupBox.Controls.Add(startInSafeModeCheckBox);
            settingsGroupBox.Controls.Add(adjustOppositeEdgeCheckBox);
            settingsGroupBox.Controls.Add(compensateDwmFrameCheckBox);
            settingsGroupBox.Location = new Point(8, 8);
            settingsGroupBox.Name = "settingsGroupBox";
            settingsGroupBox.Size = new Size(592, 130);
            settingsGroupBox.TabIndex = 0;
            settingsGroupBox.TabStop = false;
            settingsGroupBox.Text = "Settings";
            // 
            // showIconInTrayCheckBox
            // 
            showIconInTrayCheckBox.AutoSize = true;
            showIconInTrayCheckBox.Location = new Point(12, 22);
            showIconInTrayCheckBox.Name = "showIconInTrayCheckBox";
            showIconInTrayCheckBox.Size = new Size(117, 19);
            showIconInTrayCheckBox.TabIndex = 0;
            showIconInTrayCheckBox.Text = "Show icon in tray";
            showIconInTrayCheckBox.UseVisualStyleBackColor = true;
            // 
            // startInSafeModeCheckBox
            // 
            startInSafeModeCheckBox.AutoSize = true;
            startInSafeModeCheckBox.Location = new Point(12, 47);
            startInSafeModeCheckBox.Name = "startInSafeModeCheckBox";
            startInSafeModeCheckBox.Size = new Size(121, 19);
            startInSafeModeCheckBox.TabIndex = 1;
            startInSafeModeCheckBox.Text = "Start in safe mode";
            startInSafeModeCheckBox.UseVisualStyleBackColor = true;
            // 
            // adjustOppositeEdgeCheckBox
            // 
            adjustOppositeEdgeCheckBox.AutoSize = true;
            adjustOppositeEdgeCheckBox.Location = new Point(12, 72);
            adjustOppositeEdgeCheckBox.Name = "adjustOppositeEdgeCheckBox";
            adjustOppositeEdgeCheckBox.Size = new Size(138, 19);
            adjustOppositeEdgeCheckBox.TabIndex = 2;
            adjustOppositeEdgeCheckBox.Text = "Adjust opposite edge";
            adjustOppositeEdgeCheckBox.UseVisualStyleBackColor = true;
            // 
            // compensateDwmFrameCheckBox
            // 
            compensateDwmFrameCheckBox.AutoSize = true;
            compensateDwmFrameCheckBox.Location = new Point(12, 97);
            compensateDwmFrameCheckBox.Name = "compensateDwmFrameCheckBox";
            compensateDwmFrameCheckBox.Size = new Size(190, 19);
            compensateDwmFrameCheckBox.TabIndex = 3;
            compensateDwmFrameCheckBox.Text = "Compensate for window frame";
            compensateDwmFrameCheckBox.UseVisualStyleBackColor = true;
            // 
            // tooltipGroupBox
            // 
            tooltipGroupBox.Controls.Add(tooltipModeLabel);
            tooltipGroupBox.Controls.Add(tooltipModeComboBox);
            tooltipGroupBox.Location = new Point(8, 146);
            tooltipGroupBox.Name = "tooltipGroupBox";
            tooltipGroupBox.Size = new Size(592, 60);
            tooltipGroupBox.TabIndex = 1;
            tooltipGroupBox.TabStop = false;
            tooltipGroupBox.Text = "Tooltip";
            // 
            // tooltipModeLabel
            // 
            tooltipModeLabel.AutoSize = true;
            tooltipModeLabel.Location = new Point(12, 26);
            tooltipModeLabel.Name = "tooltipModeLabel";
            tooltipModeLabel.Size = new Size(80, 15);
            tooltipModeLabel.TabIndex = 0;
            tooltipModeLabel.Text = "Resize tooltip:";
            // 
            // tooltipModeComboBox
            // 
            tooltipModeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            tooltipModeComboBox.FormattingEnabled = true;
            tooltipModeComboBox.Items.AddRange(new object[] { "No tooltip", "Width and height", "Top left position", "Position and size" });
            tooltipModeComboBox.Location = new Point(160, 23);
            tooltipModeComboBox.Name = "tooltipModeComboBox";
            tooltipModeComboBox.Size = new Size(200, 23);
            tooltipModeComboBox.TabIndex = 1;
            // 
            // menuHotKeyGroupBox
            // 
            menuHotKeyGroupBox.Controls.Add(menuHotKeyLabel);
            menuHotKeyGroupBox.Controls.Add(menuShiftCheckBox);
            menuHotKeyGroupBox.Controls.Add(menuCtrlCheckBox);
            menuHotKeyGroupBox.Controls.Add(menuWinCheckBox);
            menuHotKeyGroupBox.Controls.Add(menuAltCheckBox);
            menuHotKeyGroupBox.Controls.Add(menuHotKeyTextBox);
            menuHotKeyGroupBox.Controls.Add(clearMenuHotKeyButton);
            menuHotKeyGroupBox.Location = new Point(8, 214);
            menuHotKeyGroupBox.Name = "menuHotKeyGroupBox";
            menuHotKeyGroupBox.Size = new Size(592, 60);
            menuHotKeyGroupBox.TabIndex = 2;
            menuHotKeyGroupBox.TabStop = false;
            menuHotKeyGroupBox.Text = "Menu Shortcut Key";
            // 
            // menuHotKeyLabel
            // 
            menuHotKeyLabel.AutoSize = true;
            menuHotKeyLabel.Location = new Point(12, 27);
            menuHotKeyLabel.Name = "menuHotKeyLabel";
            menuHotKeyLabel.Size = new Size(55, 15);
            menuHotKeyLabel.TabIndex = 0;
            menuHotKeyLabel.Text = "Shortcut:";
            // 
            // menuShiftCheckBox
            // 
            menuShiftCheckBox.AutoSize = true;
            menuShiftCheckBox.Location = new Point(160, 25);
            menuShiftCheckBox.Name = "menuShiftCheckBox";
            menuShiftCheckBox.Size = new Size(50, 19);
            menuShiftCheckBox.TabIndex = 1;
            menuShiftCheckBox.Text = "Shift";
            menuShiftCheckBox.UseVisualStyleBackColor = true;
            // 
            // menuCtrlCheckBox
            // 
            menuCtrlCheckBox.AutoSize = true;
            menuCtrlCheckBox.Location = new Point(216, 25);
            menuCtrlCheckBox.Name = "menuCtrlCheckBox";
            menuCtrlCheckBox.Size = new Size(45, 19);
            menuCtrlCheckBox.TabIndex = 2;
            menuCtrlCheckBox.Text = "Ctrl";
            menuCtrlCheckBox.UseVisualStyleBackColor = true;
            // 
            // menuWinCheckBox
            // 
            menuWinCheckBox.AutoSize = true;
            menuWinCheckBox.Location = new Point(267, 25);
            menuWinCheckBox.Name = "menuWinCheckBox";
            menuWinCheckBox.Size = new Size(47, 19);
            menuWinCheckBox.TabIndex = 3;
            menuWinCheckBox.Text = "Win";
            menuWinCheckBox.UseVisualStyleBackColor = true;
            // 
            // menuAltCheckBox
            // 
            menuAltCheckBox.AutoSize = true;
            menuAltCheckBox.Location = new Point(319, 25);
            menuAltCheckBox.Name = "menuAltCheckBox";
            menuAltCheckBox.Size = new Size(41, 19);
            menuAltCheckBox.TabIndex = 4;
            menuAltCheckBox.Text = "Alt";
            menuAltCheckBox.UseVisualStyleBackColor = true;
            // 
            // menuHotKeyTextBox
            // 
            menuHotKeyTextBox.BackColor = SystemColors.Window;
            menuHotKeyTextBox.Location = new Point(368, 23);
            menuHotKeyTextBox.Name = "menuHotKeyTextBox";
            menuHotKeyTextBox.PlaceholderText = "Press a key";
            menuHotKeyTextBox.ReadOnly = true;
            menuHotKeyTextBox.Size = new Size(93, 23);
            menuHotKeyTextBox.TabIndex = 5;
            menuHotKeyTextBox.KeyDown += menuHotKeyTextBox_KeyDown;
            menuHotKeyTextBox.PreviewKeyDown += menuHotKeyTextBox_PreviewKeyDown;
            // 
            // clearMenuHotKeyButton
            // 
            clearMenuHotKeyButton.Location = new Point(467, 23);
            clearMenuHotKeyButton.Name = "clearMenuHotKeyButton";
            clearMenuHotKeyButton.Size = new Size(75, 23);
            clearMenuHotKeyButton.TabIndex = 6;
            clearMenuHotKeyButton.Text = "Clear";
            clearMenuHotKeyButton.UseVisualStyleBackColor = true;
            clearMenuHotKeyButton.Click += clearMenuHotKeyButton_Click;
            // 
            // hotKeysTabPage
            // 
            hotKeysTabPage.Controls.Add(hotKeysListView);
            hotKeysTabPage.Location = new Point(4, 24);
            hotKeysTabPage.Name = "hotKeysTabPage";
            hotKeysTabPage.Size = new Size(608, 390);
            hotKeysTabPage.TabIndex = 2;
            hotKeysTabPage.Text = "Hot Keys";
            hotKeysTabPage.UseVisualStyleBackColor = true;
            // 
            // hotKeysListView
            // 
            hotKeysListView.Columns.AddRange(new ColumnHeader[] { hotKeyColumnHeader, entryColumnHeader });
            hotKeysListView.FullRowSelect = true;
            hotKeysListView.Location = new Point(8, 8);
            hotKeysListView.Name = "hotKeysListView";
            hotKeysListView.Size = new Size(592, 374);
            hotKeysListView.SmallImageList = hotKeyImageList;
            hotKeysListView.TabIndex = 0;
            hotKeysListView.UseCompatibleStateImageBehavior = false;
            hotKeysListView.View = View.Details;
            // 
            // hotKeyColumnHeader
            // 
            hotKeyColumnHeader.Text = "Hot Key";
            hotKeyColumnHeader.Width = 180;
            // 
            // entryColumnHeader
            // 
            entryColumnHeader.Text = "Entry";
            entryColumnHeader.Width = 390;
            // 
            // hotKeyImageList
            // 
            hotKeyImageList.ColorDepth = ColorDepth.Depth32Bit;
            hotKeyImageList.ImageSize = new Size(16, 16);
            hotKeyImageList.TransparentColor = Color.Transparent;
            // 
            // loadSaveTabPage
            // 
            loadSaveTabPage.Controls.Add(configPathLabel);
            loadSaveTabPage.Controls.Add(configPathLinkLabel);
            loadSaveTabPage.Controls.Add(exportButton);
            loadSaveTabPage.Controls.Add(importButton);
            loadSaveTabPage.Location = new Point(4, 24);
            loadSaveTabPage.Name = "loadSaveTabPage";
            loadSaveTabPage.Size = new Size(608, 390);
            loadSaveTabPage.TabIndex = 3;
            loadSaveTabPage.Text = "Load/Save";
            loadSaveTabPage.UseVisualStyleBackColor = true;
            // 
            // configPathLabel
            // 
            configPathLabel.AutoSize = true;
            configPathLabel.Location = new Point(12, 16);
            configPathLabel.Name = "configPathLabel";
            configPathLabel.Size = new Size(103, 15);
            configPathLabel.TabIndex = 0;
            configPathLabel.Text = "Configuration file:";
            // 
            // configPathLinkLabel
            // 
            configPathLinkLabel.Location = new Point(12, 34);
            configPathLinkLabel.Name = "configPathLinkLabel";
            configPathLinkLabel.Size = new Size(584, 40);
            configPathLinkLabel.TabIndex = 1;
            configPathLinkLabel.TabStop = true;
            configPathLinkLabel.UseMnemonic = false;
            configPathLinkLabel.LinkClicked += configPathLinkLabel_LinkClicked;
            // 
            // exportButton
            // 
            exportButton.Location = new Point(12, 80);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(85, 26);
            exportButton.TabIndex = 2;
            exportButton.Text = "Export...";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += exportButton_Click;
            // 
            // importButton
            // 
            importButton.Location = new Point(103, 80);
            importButton.Name = "importButton";
            importButton.Size = new Size(85, 26);
            importButton.TabIndex = 3;
            importButton.Text = "Import...";
            importButton.UseVisualStyleBackColor = true;
            importButton.Click += importButton_Click;
            // 
            // aboutTabPage
            // 
            aboutTabPage.Controls.Add(aboutLabel);
            aboutTabPage.Location = new Point(4, 24);
            aboutTabPage.Name = "aboutTabPage";
            aboutTabPage.Size = new Size(608, 390);
            aboutTabPage.TabIndex = 4;
            aboutTabPage.Text = "About";
            aboutTabPage.UseVisualStyleBackColor = true;
            // 
            // aboutLabel
            // 
            aboutLabel.AutoSize = true;
            aboutLabel.Location = new Point(16, 16);
            aboutLabel.Name = "aboutLabel";
            aboutLabel.Size = new Size(58, 15);
            aboutLabel.TabIndex = 0;
            aboutLabel.Text = "WindowX";
            // 
            // addOtherMenuStrip
            // 
            addOtherMenuStrip.Items.AddRange(new ToolStripItem[] { groupMenuItem, separatorMenuItem, configureMenuItem, currentSizeMenuItem, duplicateMenuItem });
            addOtherMenuStrip.Name = "addOtherMenuStrip";
            addOtherMenuStrip.Size = new Size(138, 114);
            // 
            // groupMenuItem
            // 
            groupMenuItem.Name = "groupMenuItem";
            groupMenuItem.Size = new Size(137, 22);
            groupMenuItem.Text = "Group...";
            groupMenuItem.Click += groupMenuItem_Click;
            // 
            // separatorMenuItem
            // 
            separatorMenuItem.Name = "separatorMenuItem";
            separatorMenuItem.Size = new Size(137, 22);
            separatorMenuItem.Text = "Separator";
            separatorMenuItem.Click += separatorMenuItem_Click;
            // 
            // configureMenuItem
            // 
            configureMenuItem.Name = "configureMenuItem";
            configureMenuItem.Size = new Size(137, 22);
            configureMenuItem.Text = "Configure";
            configureMenuItem.Click += configureMenuItem_Click;
            // 
            // currentSizeMenuItem
            // 
            currentSizeMenuItem.Name = "currentSizeMenuItem";
            currentSizeMenuItem.Size = new Size(137, 22);
            currentSizeMenuItem.Text = "Current Size";
            currentSizeMenuItem.Click += currentSizeMenuItem_Click;
            // 
            // duplicateMenuItem
            // 
            duplicateMenuItem.Name = "duplicateMenuItem";
            duplicateMenuItem.Size = new Size(137, 22);
            duplicateMenuItem.Text = "Duplicate";
            duplicateMenuItem.Click += duplicateMenuItem_Click;
            // 
            // applyButton
            // 
            applyButton.Location = new Point(391, 440);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(75, 23);
            applyButton.TabIndex = 1;
            applyButton.Text = "&Apply";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(472, 440);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 23);
            cancelButton.TabIndex = 2;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // okButton
            // 
            okButton.Location = new Point(553, 440);
            okButton.Name = "okButton";
            okButton.Size = new Size(75, 23);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // ConfigForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cancelButton;
            ClientSize = new Size(640, 475);
            Controls.Add(tabControl);
            Controls.Add(applyButton);
            Controls.Add(cancelButton);
            Controls.Add(okButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfigForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WindowX Configuration";
            tabControl.ResumeLayout(false);
            menuTabPage.ResumeLayout(false);
            optionsTabPage.ResumeLayout(false);
            settingsGroupBox.ResumeLayout(false);
            settingsGroupBox.PerformLayout();
            tooltipGroupBox.ResumeLayout(false);
            tooltipGroupBox.PerformLayout();
            menuHotKeyGroupBox.ResumeLayout(false);
            menuHotKeyGroupBox.PerformLayout();
            hotKeysTabPage.ResumeLayout(false);
            loadSaveTabPage.ResumeLayout(false);
            loadSaveTabPage.PerformLayout();
            aboutTabPage.ResumeLayout(false);
            aboutTabPage.PerformLayout();
            addOtherMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage menuTabPage;
        private TreeView menuTreeView;
        private ImageList menuImageList;
        private Button moveUpButton;
        private Button moveDownButton;
        private Button editButton;
        private Button addSizeButton;
        private Button addMacroButton;
        private Button addOtherButton;
        private Button deleteButton;
        private ContextMenuStrip addOtherMenuStrip;
        private ToolStripMenuItem groupMenuItem;
        private ToolStripMenuItem separatorMenuItem;
        private ToolStripMenuItem configureMenuItem;
        private ToolStripMenuItem currentSizeMenuItem;
        private ToolStripMenuItem duplicateMenuItem;
        private TabPage optionsTabPage;
        private GroupBox settingsGroupBox;
        private CheckBox showIconInTrayCheckBox;
        private CheckBox startInSafeModeCheckBox;
        private CheckBox adjustOppositeEdgeCheckBox;
        private CheckBox compensateDwmFrameCheckBox;
        private GroupBox tooltipGroupBox;
        private Label tooltipModeLabel;
        private ComboBox tooltipModeComboBox;
        private GroupBox menuHotKeyGroupBox;
        private Label menuHotKeyLabel;
        private CheckBox menuShiftCheckBox;
        private CheckBox menuCtrlCheckBox;
        private CheckBox menuWinCheckBox;
        private CheckBox menuAltCheckBox;
        private TextBox menuHotKeyTextBox;
        private Button clearMenuHotKeyButton;
        private TabPage hotKeysTabPage;
        private ListView hotKeysListView;
        private ColumnHeader hotKeyColumnHeader;
        private ColumnHeader entryColumnHeader;
        private ImageList hotKeyImageList;
        private TabPage loadSaveTabPage;
        private Label configPathLabel;
        private LinkLabel configPathLinkLabel;
        private Button exportButton;
        private Button importButton;
        private TabPage aboutTabPage;
        private Label aboutLabel;
        private Button applyButton;
        private Button cancelButton;
        private Button okButton;
    }
}
