namespace EldenBingo.UI
{
    partial class OverlaysManagerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            toolStrip1 = new ToolStrip();
            _newOverlayDropDownButton = new ToolStripDropDownButton();
            _newBoardOverlayMenuItem = new ToolStripMenuItem();
            _newScoresOverlayMenuItem = new ToolStripMenuItem();
            _newNamesOverlayMenuItem = new ToolStripMenuItem();
            _newTimerOverlayMenuItem = new ToolStripMenuItem();
            _listPanel = new Panel();
            _overlayList = new ListView();
            _overlayColumn = new ColumnHeader();
            _restoreOnStartupCheckBox = new CheckBox();
            _deleteButton = new Button();
            _detailPanel = new Panel();
            _identityGroupBox = new GroupBox();
            _nameLabel = new Label();
            _nameTextBox = new TextBox();
            _nameMessageLabel = new Label();
            _obsTitleLabel = new Label();
            _obsTitleTextBox = new TextBox();
            _renameHintLabel = new Label();
            _geometryGroupBox = new GroupBox();
            _xLabel = new Label();
            _xUpDown = new NumericUpDown();
            _yLabel = new Label();
            _yUpDown = new NumericUpDown();
            _widthLabel = new Label();
            _widthUpDown = new NumericUpDown();
            _heightLabel = new Label();
            _heightUpDown = new NumericUpDown();
            _lookGroupBox = new GroupBox();
            _opacityLabel = new Label();
            _opacityTrackBar = new TrackBar();
            _opacityValueLabel = new Label();
            _backgroundLabel = new Label();
            _backgroundColorPanel = new Panel();
            _backgroundAlphaTrackBar = new TrackBar();
            _backgroundValueLabel = new Label();
            _backgroundHintLabel = new Label();
            _shadowLabel = new Label();
            _shadowTrackBar = new TrackBar();
            _shadowValueLabel = new Label();
            _fontLabel = new Label();
            _fontFamilyComboBox = new ComboBox();
            _fontStyleLabel = new Label();
            _fontStyleComboBox = new ComboBox();
            _fontSizeCheckBox = new CheckBox();
            _fontSizeUpDown = new NumericUpDown();
            _fontSizeHintLabel = new Label();
            _panelGroupBox = new GroupBox();
            _noPanelOptionsLabel = new Label();
            _teamsLabel = new Label();
            _teamsList = new CheckedListBox();
            _rotationCheckBox = new CheckBox();
            _showNameCheckBox = new CheckBox();
            _colorFillCheckBox = new CheckBox();
            _teamsHintLabel = new Label();
            _bottomPanel = new Panel();
            _applyHintLabel = new Label();
            _closeButton = new Button();
            toolStrip1.SuspendLayout();
            _listPanel.SuspendLayout();
            _detailPanel.SuspendLayout();
            _identityGroupBox.SuspendLayout();
            _geometryGroupBox.SuspendLayout();
            _lookGroupBox.SuspendLayout();
            _panelGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_xUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_yUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_widthUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_heightUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_opacityTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_backgroundAlphaTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_shadowTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_fontSizeUpDown).BeginInit();
            _bottomPanel.SuspendLayout();
            SuspendLayout();

            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { _newOverlayDropDownButton });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(940, 25);
            toolStrip1.TabIndex = 0;

            _newOverlayDropDownButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            _newOverlayDropDownButton.DropDownItems.AddRange(new ToolStripItem[] { _newBoardOverlayMenuItem, _newScoresOverlayMenuItem, _newNamesOverlayMenuItem, _newTimerOverlayMenuItem });
            _newOverlayDropDownButton.Name = "_newOverlayDropDownButton";
            _newOverlayDropDownButton.Size = new Size(89, 22);
            _newOverlayDropDownButton.Text = "New overlay";

            _newBoardOverlayMenuItem.Name = "_newBoardOverlayMenuItem";
            _newBoardOverlayMenuItem.Size = new Size(180, 22);
            _newBoardOverlayMenuItem.Text = "Board";
            _newBoardOverlayMenuItem.Click += _newBoardOverlayMenuItem_Click;

            _newScoresOverlayMenuItem.Name = "_newScoresOverlayMenuItem";
            _newScoresOverlayMenuItem.Size = new Size(180, 22);
            _newScoresOverlayMenuItem.Text = "Scores";
            _newScoresOverlayMenuItem.Click += _newScoresOverlayMenuItem_Click;

            _newNamesOverlayMenuItem.Name = "_newNamesOverlayMenuItem";
            _newNamesOverlayMenuItem.Size = new Size(180, 22);
            _newNamesOverlayMenuItem.Text = "Names";
            _newNamesOverlayMenuItem.Click += _newNamesOverlayMenuItem_Click;

            _newTimerOverlayMenuItem.Name = "_newTimerOverlayMenuItem";
            _newTimerOverlayMenuItem.Size = new Size(180, 22);
            _newTimerOverlayMenuItem.Text = "Timer";
            _newTimerOverlayMenuItem.Click += _newTimerOverlayMenuItem_Click;

            _listPanel.Controls.Add(_overlayList);
            _listPanel.Controls.Add(_restoreOnStartupCheckBox);
            _listPanel.Controls.Add(_deleteButton);
            _listPanel.Dock = DockStyle.Left;
            _listPanel.Location = new Point(0, 25);
            _listPanel.Name = "_listPanel";
            _listPanel.Size = new Size(210, 484);
            _listPanel.TabIndex = 1;

            //A ListView rather than the CheckedListBox the app uses elsewhere: a closed overlay has to
            //read as closed, and CheckedListBox pins DrawMode to Normal, so per-item color is unreachable
            _overlayList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _overlayList.CheckBoxes = true;
            _overlayList.Columns.AddRange(new ColumnHeader[] { _overlayColumn });
            _overlayList.FullRowSelect = true;
            _overlayList.HeaderStyle = ColumnHeaderStyle.None;
            _overlayList.HideSelection = false;
            _overlayList.Location = new Point(6, 6);
            _overlayList.MultiSelect = false;
            _overlayList.Name = "_overlayList";
            _overlayList.Size = new Size(198, 414);
            _overlayList.TabIndex = 0;
            _overlayList.UseCompatibleStateImageBehavior = false;
            _overlayList.View = View.Details;
            _overlayList.ItemChecked += _overlayList_ItemChecked;
            _overlayList.SelectedIndexChanged += _overlayList_SelectedIndexChanged;

            _overlayColumn.Text = "Overlay";
            _overlayColumn.Width = 175;

            //Under the library rather than beside one overlay's settings, because the library is
            //what it applies to
            _restoreOnStartupCheckBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _restoreOnStartupCheckBox.AutoSize = true;
            _restoreOnStartupCheckBox.Location = new Point(6, 426);
            _restoreOnStartupCheckBox.Name = "_restoreOnStartupCheckBox";
            _restoreOnStartupCheckBox.Size = new Size(186, 19);
            _restoreOnStartupCheckBox.TabIndex = 1;
            _restoreOnStartupCheckBox.Text = "Reopen overlays on startup";
            _restoreOnStartupCheckBox.UseVisualStyleBackColor = true;
            _restoreOnStartupCheckBox.CheckedChanged += _restoreOnStartupCheckBox_CheckedChanged;

            _deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _deleteButton.Location = new Point(6, 451);
            _deleteButton.Name = "_deleteButton";
            _deleteButton.Size = new Size(80, 27);
            _deleteButton.TabIndex = 2;
            _deleteButton.Text = "Delete";
            _deleteButton.UseVisualStyleBackColor = true;
            _deleteButton.Click += _deleteButton_Click;

            _detailPanel.Controls.Add(_identityGroupBox);
            _detailPanel.Controls.Add(_geometryGroupBox);
            _detailPanel.Controls.Add(_lookGroupBox);
            _detailPanel.Controls.Add(_panelGroupBox);
            _detailPanel.Dock = DockStyle.Fill;
            _detailPanel.Location = new Point(210, 25);
            _detailPanel.Name = "_detailPanel";
            _detailPanel.Size = new Size(730, 484);
            _detailPanel.TabIndex = 2;

            _identityGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _identityGroupBox.Controls.Add(_nameLabel);
            _identityGroupBox.Controls.Add(_nameTextBox);
            _identityGroupBox.Controls.Add(_nameMessageLabel);
            _identityGroupBox.Controls.Add(_obsTitleLabel);
            _identityGroupBox.Controls.Add(_obsTitleTextBox);
            _identityGroupBox.Controls.Add(_renameHintLabel);
            _identityGroupBox.Location = new Point(6, 6);
            _identityGroupBox.Name = "_identityGroupBox";
            _identityGroupBox.Size = new Size(718, 130);
            _identityGroupBox.TabIndex = 0;
            _identityGroupBox.TabStop = false;
            _identityGroupBox.Text = "Identity";

            _nameLabel.AutoSize = true;
            _nameLabel.Location = new Point(12, 28);
            _nameLabel.Name = "_nameLabel";
            _nameLabel.Size = new Size(42, 15);
            _nameLabel.TabIndex = 0;
            _nameLabel.Text = "Name:";

            _nameTextBox.Location = new Point(130, 25);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(180, 23);
            _nameTextBox.TabIndex = 1;
            _nameTextBox.TextChanged += _nameTextBox_TextChanged;
            _nameTextBox.Leave += editCommitted;

            _nameMessageLabel.ForeColor = Color.Firebrick;
            _nameMessageLabel.Location = new Point(316, 25);
            _nameMessageLabel.Name = "_nameMessageLabel";
            _nameMessageLabel.Size = new Size(156, 32);
            _nameMessageLabel.TabIndex = 2;

            _obsTitleLabel.AutoSize = true;
            _obsTitleLabel.Location = new Point(12, 60);
            _obsTitleLabel.Name = "_obsTitleLabel";
            _obsTitleLabel.Size = new Size(100, 15);
            _obsTitleLabel.TabIndex = 3;
            _obsTitleLabel.Text = "OBS window title:";

            _obsTitleTextBox.BackColor = SystemColors.Control;
            _obsTitleTextBox.Location = new Point(130, 57);
            _obsTitleTextBox.Name = "_obsTitleTextBox";
            _obsTitleTextBox.ReadOnly = true;
            _obsTitleTextBox.Size = new Size(260, 23);
            _obsTitleTextBox.TabIndex = 4;

            _renameHintLabel.Location = new Point(12, 88);
            _renameHintLabel.Name = "_renameHintLabel";
            _renameHintLabel.Size = new Size(460, 34);
            _renameHintLabel.TabIndex = 5;
            _renameHintLabel.Text = "This name is how OBS identifies the window. Renaming it will break an OBS source that was set up with the old name the next time this overlay opens.";

            _geometryGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _geometryGroupBox.Controls.Add(_xLabel);
            _geometryGroupBox.Controls.Add(_xUpDown);
            _geometryGroupBox.Controls.Add(_yLabel);
            _geometryGroupBox.Controls.Add(_yUpDown);
            _geometryGroupBox.Controls.Add(_widthLabel);
            _geometryGroupBox.Controls.Add(_widthUpDown);
            _geometryGroupBox.Controls.Add(_heightLabel);
            _geometryGroupBox.Controls.Add(_heightUpDown);
            _geometryGroupBox.Location = new Point(6, 142);
            _geometryGroupBox.Name = "_geometryGroupBox";
            _geometryGroupBox.Size = new Size(718, 62);
            _geometryGroupBox.TabIndex = 1;
            _geometryGroupBox.TabStop = false;
            _geometryGroupBox.Text = "Position and size";

            _xLabel.AutoSize = true;
            _xLabel.Location = new Point(12, 28);
            _xLabel.Name = "_xLabel";
            _xLabel.Size = new Size(17, 15);
            _xLabel.TabIndex = 0;
            _xLabel.Text = "X:";

            _xUpDown.Location = new Point(34, 25);
            _xUpDown.Maximum = new decimal(new int[] { 32000, 0, 0, 0 });
            _xUpDown.Minimum = new decimal(new int[] { 32000, 0, 0, int.MinValue });
            _xUpDown.Name = "_xUpDown";
            _xUpDown.Size = new Size(64, 23);
            _xUpDown.TabIndex = 1;
            _xUpDown.TextChanged += geometryTextChanged;
            _xUpDown.Leave += editCommitted;

            _yLabel.AutoSize = true;
            _yLabel.Location = new Point(110, 28);
            _yLabel.Name = "_yLabel";
            _yLabel.Size = new Size(17, 15);
            _yLabel.TabIndex = 2;
            _yLabel.Text = "Y:";

            _yUpDown.Location = new Point(132, 25);
            _yUpDown.Maximum = new decimal(new int[] { 32000, 0, 0, 0 });
            _yUpDown.Minimum = new decimal(new int[] { 32000, 0, 0, int.MinValue });
            _yUpDown.Name = "_yUpDown";
            _yUpDown.Size = new Size(64, 23);
            _yUpDown.TabIndex = 3;
            _yUpDown.TextChanged += geometryTextChanged;
            _yUpDown.Leave += editCommitted;

            _widthLabel.AutoSize = true;
            _widthLabel.Location = new Point(208, 28);
            _widthLabel.Name = "_widthLabel";
            _widthLabel.Size = new Size(42, 15);
            _widthLabel.TabIndex = 4;
            _widthLabel.Text = "Width:";

            //Floored at a pixel, like the resize gesture: a rotated names column is legitimately
            //narrow, and nothing in the design has a minimum size
            _widthUpDown.Location = new Point(254, 25);
            _widthUpDown.Maximum = new decimal(new int[] { 32000, 0, 0, 0 });
            _widthUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _widthUpDown.Name = "_widthUpDown";
            _widthUpDown.Size = new Size(64, 23);
            _widthUpDown.TabIndex = 5;
            _widthUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            _widthUpDown.TextChanged += geometryTextChanged;
            _widthUpDown.Leave += editCommitted;

            _heightLabel.AutoSize = true;
            _heightLabel.Location = new Point(330, 28);
            _heightLabel.Name = "_heightLabel";
            _heightLabel.Size = new Size(46, 15);
            _heightLabel.TabIndex = 6;
            _heightLabel.Text = "Height:";

            _heightUpDown.Location = new Point(382, 25);
            _heightUpDown.Maximum = new decimal(new int[] { 32000, 0, 0, 0 });
            _heightUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _heightUpDown.Name = "_heightUpDown";
            _heightUpDown.Size = new Size(64, 23);
            _heightUpDown.TabIndex = 7;
            _heightUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            _heightUpDown.TextChanged += geometryTextChanged;
            _heightUpDown.Leave += editCommitted;

            _lookGroupBox.Controls.Add(_opacityLabel);
            _lookGroupBox.Controls.Add(_opacityTrackBar);
            _lookGroupBox.Controls.Add(_opacityValueLabel);
            _lookGroupBox.Controls.Add(_backgroundLabel);
            _lookGroupBox.Controls.Add(_backgroundColorPanel);
            _lookGroupBox.Controls.Add(_backgroundAlphaTrackBar);
            _lookGroupBox.Controls.Add(_backgroundValueLabel);
            _lookGroupBox.Controls.Add(_backgroundHintLabel);
            _lookGroupBox.Controls.Add(_shadowLabel);
            _lookGroupBox.Controls.Add(_shadowTrackBar);
            _lookGroupBox.Controls.Add(_shadowValueLabel);
            _lookGroupBox.Controls.Add(_fontLabel);
            _lookGroupBox.Controls.Add(_fontFamilyComboBox);
            _lookGroupBox.Controls.Add(_fontStyleLabel);
            _lookGroupBox.Controls.Add(_fontStyleComboBox);
            _lookGroupBox.Controls.Add(_fontSizeCheckBox);
            _lookGroupBox.Controls.Add(_fontSizeUpDown);
            _lookGroupBox.Controls.Add(_fontSizeHintLabel);
            _lookGroupBox.Location = new Point(6, 210);
            _lookGroupBox.Name = "_lookGroupBox";
            _lookGroupBox.Size = new Size(356, 268);
            _lookGroupBox.TabIndex = 2;
            _lookGroupBox.TabStop = false;
            _lookGroupBox.Text = "Look";

            _opacityLabel.AutoSize = true;
            _opacityLabel.Location = new Point(10, 28);
            _opacityLabel.Name = "_opacityLabel";
            _opacityLabel.Size = new Size(52, 15);
            _opacityLabel.TabIndex = 0;
            _opacityLabel.Text = "Opacity:";

            //Floored where the chrome's own opacity drag floors, so the two knobs cannot disagree
            //about how faint a window is allowed to get
            _opacityTrackBar.AutoSize = false;
            _opacityTrackBar.LargeChange = 10;
            _opacityTrackBar.Location = new Point(88, 22);
            _opacityTrackBar.Maximum = 100;
            _opacityTrackBar.Minimum = 5;
            _opacityTrackBar.Name = "_opacityTrackBar";
            _opacityTrackBar.Size = new Size(180, 32);
            _opacityTrackBar.TabIndex = 1;
            _opacityTrackBar.TickFrequency = 10;
            _opacityTrackBar.Value = 100;
            _opacityTrackBar.ValueChanged += lookChanged;
            _opacityTrackBar.MouseUp += editCommitted;
            _opacityTrackBar.KeyUp += editCommitted;

            _opacityValueLabel.AutoSize = true;
            _opacityValueLabel.Location = new Point(274, 28);
            _opacityValueLabel.Name = "_opacityValueLabel";
            _opacityValueLabel.Size = new Size(35, 15);
            _opacityValueLabel.TabIndex = 2;

            _backgroundLabel.AutoSize = true;
            _backgroundLabel.Location = new Point(10, 62);
            _backgroundLabel.Name = "_backgroundLabel";
            _backgroundLabel.Size = new Size(75, 15);
            _backgroundLabel.TabIndex = 3;
            _backgroundLabel.Text = "Background:";

            _backgroundColorPanel.BorderStyle = BorderStyle.FixedSingle;
            _backgroundColorPanel.Cursor = Cursors.Hand;
            _backgroundColorPanel.Location = new Point(88, 58);
            _backgroundColorPanel.Name = "_backgroundColorPanel";
            _backgroundColorPanel.Size = new Size(25, 25);
            _backgroundColorPanel.TabIndex = 4;
            _backgroundColorPanel.Click += _backgroundColorPanel_Click;

            _backgroundAlphaTrackBar.AutoSize = false;
            _backgroundAlphaTrackBar.LargeChange = 10;
            _backgroundAlphaTrackBar.Location = new Point(118, 56);
            _backgroundAlphaTrackBar.Maximum = 100;
            _backgroundAlphaTrackBar.Name = "_backgroundAlphaTrackBar";
            _backgroundAlphaTrackBar.Size = new Size(150, 32);
            _backgroundAlphaTrackBar.TabIndex = 5;
            _backgroundAlphaTrackBar.TickFrequency = 10;
            _backgroundAlphaTrackBar.ValueChanged += lookChanged;
            _backgroundAlphaTrackBar.MouseUp += editCommitted;
            _backgroundAlphaTrackBar.KeyUp += editCommitted;

            _backgroundValueLabel.AutoSize = true;
            _backgroundValueLabel.Location = new Point(274, 62);
            _backgroundValueLabel.Name = "_backgroundValueLabel";
            _backgroundValueLabel.Size = new Size(35, 15);
            _backgroundValueLabel.TabIndex = 6;

            //The second sentence is one line of help text rather than conditional UI: the keyed
            //fallback is an alpha test, so a part-transparent background thresholds there
            _backgroundHintLabel.Location = new Point(10, 88);
            _backgroundHintLabel.Name = "_backgroundHintLabel";
            _backgroundHintLabel.Size = new Size(336, 46);
            _backgroundHintLabel.TabIndex = 7;
            _backgroundHintLabel.Text = "At 0% the window is fully transparent. Part-transparent needs the blended substrate — under the color-key fallback it is solid or gone.";

            _shadowLabel.AutoSize = true;
            _shadowLabel.Location = new Point(10, 146);
            _shadowLabel.Name = "_shadowLabel";
            _shadowLabel.Size = new Size(75, 15);
            _shadowLabel.TabIndex = 8;
            _shadowLabel.Text = "Text shadow:";

            _shadowTrackBar.AutoSize = false;
            _shadowTrackBar.LargeChange = 10;
            _shadowTrackBar.Location = new Point(88, 140);
            _shadowTrackBar.Maximum = 100;
            _shadowTrackBar.Name = "_shadowTrackBar";
            _shadowTrackBar.Size = new Size(180, 32);
            _shadowTrackBar.TabIndex = 9;
            _shadowTrackBar.TickFrequency = 10;
            _shadowTrackBar.ValueChanged += lookChanged;
            _shadowTrackBar.MouseUp += editCommitted;
            _shadowTrackBar.KeyUp += editCommitted;

            _shadowValueLabel.AutoSize = true;
            _shadowValueLabel.Location = new Point(274, 146);
            _shadowValueLabel.Name = "_shadowValueLabel";
            _shadowValueLabel.Size = new Size(35, 15);
            _shadowValueLabel.TabIndex = 10;

            _fontLabel.AutoSize = true;
            _fontLabel.Location = new Point(10, 180);
            _fontLabel.Name = "_fontLabel";
            _fontLabel.Size = new Size(35, 15);
            _fontLabel.TabIndex = 11;
            _fontLabel.Text = "Font:";

            //A list rather than the FontDialog the settings use: the dialog cannot express "no
            //override", and it would offer a size that is a separate field here with its own meaning
            _fontFamilyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _fontFamilyComboBox.Location = new Point(88, 176);
            _fontFamilyComboBox.Name = "_fontFamilyComboBox";
            _fontFamilyComboBox.Size = new Size(180, 23);
            _fontFamilyComboBox.TabIndex = 12;
            //Commits on leave, not on the selection: a box holding every installed font is one a
            //streamer arrows through, and every step of that is a selection
            _fontFamilyComboBox.SelectedIndexChanged += lookChanged;
            _fontFamilyComboBox.Leave += editCommitted;

            _fontStyleLabel.AutoSize = true;
            _fontStyleLabel.Location = new Point(10, 209);
            _fontStyleLabel.Name = "_fontStyleLabel";
            _fontStyleLabel.Size = new Size(35, 15);
            _fontStyleLabel.TabIndex = 13;
            _fontStyleLabel.Text = "Style:";

            _fontStyleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _fontStyleComboBox.Location = new Point(88, 205);
            _fontStyleComboBox.Name = "_fontStyleComboBox";
            _fontStyleComboBox.Size = new Size(180, 23);
            _fontStyleComboBox.TabIndex = 14;
            _fontStyleComboBox.SelectedIndexChanged += lookChanged;
            _fontStyleComboBox.Leave += editCommitted;

            _fontSizeCheckBox.AutoSize = true;
            _fontSizeCheckBox.Location = new Point(10, 236);
            _fontSizeCheckBox.Name = "_fontSizeCheckBox";
            _fontSizeCheckBox.Size = new Size(95, 19);
            _fontSizeCheckBox.TabIndex = 15;
            _fontSizeCheckBox.Text = "Pin font size:";
            _fontSizeCheckBox.UseVisualStyleBackColor = true;
            _fontSizeCheckBox.CheckedChanged += lookChanged;
            _fontSizeCheckBox.CheckedChanged += editCommitted;

            _fontSizeUpDown.DecimalPlaces = 1;
            _fontSizeUpDown.Location = new Point(118, 233);
            _fontSizeUpDown.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            _fontSizeUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _fontSizeUpDown.Name = "_fontSizeUpDown";
            _fontSizeUpDown.Size = new Size(60, 23);
            _fontSizeUpDown.TabIndex = 16;
            _fontSizeUpDown.Value = new decimal(new int[] { 12, 0, 0, 0 });
            _fontSizeUpDown.TextChanged += lookChanged;
            _fontSizeUpDown.Leave += editCommitted;

            _fontSizeHintLabel.AutoSize = true;
            _fontSizeHintLabel.Location = new Point(184, 236);
            _fontSizeHintLabel.Name = "_fontSizeHintLabel";
            _fontSizeHintLabel.Size = new Size(140, 15);
            _fontSizeHintLabel.TabIndex = 17;
            _fontSizeHintLabel.Text = "Otherwise fits the box.";

            _panelGroupBox.Controls.Add(_noPanelOptionsLabel);
            _panelGroupBox.Controls.Add(_teamsLabel);
            _panelGroupBox.Controls.Add(_teamsList);
            _panelGroupBox.Controls.Add(_rotationCheckBox);
            _panelGroupBox.Controls.Add(_showNameCheckBox);
            _panelGroupBox.Controls.Add(_colorFillCheckBox);
            _panelGroupBox.Controls.Add(_teamsHintLabel);
            _panelGroupBox.Location = new Point(368, 210);
            _panelGroupBox.Name = "_panelGroupBox";
            _panelGroupBox.Size = new Size(356, 268);
            _panelGroupBox.TabIndex = 3;
            _panelGroupBox.TabStop = false;
            _panelGroupBox.Text = "Panel";

            //Board and Timer land here, and it says so in words: a settings group with nothing in it
            //reads as a bug, and the board's two dead knobs read as broken ones
            _noPanelOptionsLabel.Location = new Point(10, 24);
            _noPanelOptionsLabel.Name = "_noPanelOptionsLabel";
            _noPanelOptionsLabel.Size = new Size(336, 230);
            _noPanelOptionsLabel.TabIndex = 0;

            //Both of the field's jobs are in the label, because a filter that also fixes the row
            //count for the match is not something the tick boxes can be read as saying
            _teamsLabel.AutoSize = true;
            _teamsLabel.Location = new Point(10, 24);
            _teamsLabel.Name = "_teamsLabel";
            _teamsLabel.Size = new Size(230, 15);
            _teamsLabel.TabIndex = 1;
            _teamsLabel.Text = "Teams to show, and reserve room for:";

            _teamsList.CheckOnClick = true;
            _teamsList.IntegralHeight = false;
            _teamsList.Location = new Point(10, 46);
            _teamsList.Name = "_teamsList";
            _teamsList.Size = new Size(196, 155);
            _teamsList.TabIndex = 2;
            //A tick has no half-made state, so its change is also the edge that ends the edit
            _teamsList.ItemCheck += _teamsList_ItemCheck;
            _teamsList.ItemCheck += editCommitted;

            _rotationCheckBox.AutoSize = true;
            _rotationCheckBox.Location = new Point(220, 78);
            _rotationCheckBox.Name = "_rotationCheckBox";
            _rotationCheckBox.Size = new Size(85, 19);
            _rotationCheckBox.TabIndex = 4;
            _rotationCheckBox.Text = "Rotate 90°";
            _rotationCheckBox.UseVisualStyleBackColor = true;
            _rotationCheckBox.CheckedChanged += panelOptionsChanged;
            _rotationCheckBox.CheckedChanged += editCommitted;

            //The rotation tick's slot, which the scores panel never uses: the two are never shown
            //together, so sharing it keeps either panel from leaving a hole in the group
            _showNameCheckBox.AutoSize = true;
            _showNameCheckBox.Location = new Point(220, 78);
            _showNameCheckBox.Name = "_showNameCheckBox";
            _showNameCheckBox.Size = new Size(85, 19);
            _showNameCheckBox.TabIndex = 4;
            _showNameCheckBox.Text = "Show name";
            _showNameCheckBox.UseVisualStyleBackColor = true;
            _showNameCheckBox.CheckedChanged += panelOptionsChanged;
            _showNameCheckBox.CheckedChanged += editCommitted;

            //First slot, above the one the panel type's own tick takes: this is the control both types show
            _colorFillCheckBox.AutoSize = true;
            _colorFillCheckBox.Location = new Point(220, 50);
            _colorFillCheckBox.Name = "_colorFillCheckBox";
            _colorFillCheckBox.Size = new Size(85, 19);
            _colorFillCheckBox.TabIndex = 3;
            _colorFillCheckBox.Text = "Color fill";
            _colorFillCheckBox.UseVisualStyleBackColor = true;
            _colorFillCheckBox.CheckedChanged += panelOptionsChanged;
            _colorFillCheckBox.CheckedChanged += editCommitted;

            _teamsHintLabel.Location = new Point(10, 208);
            _teamsHintLabel.Name = "_teamsHintLabel";
            _teamsHintLabel.Size = new Size(336, 50);
            _teamsHintLabel.TabIndex = 5;
            _teamsHintLabel.Text = "A reserved row is held whether or not that team has joined, so every team keeps the same place on screen for the whole match. Tick none to follow the live roster instead.";

            _bottomPanel.Controls.Add(_applyHintLabel);
            _bottomPanel.Controls.Add(_closeButton);
            _bottomPanel.Dock = DockStyle.Bottom;
            _bottomPanel.Location = new Point(0, 509);
            _bottomPanel.Name = "_bottomPanel";
            _bottomPanel.Size = new Size(940, 38);
            _bottomPanel.TabIndex = 4;

            _applyHintLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _applyHintLabel.AutoSize = true;
            _applyHintLabel.Location = new Point(8, 12);
            _applyHintLabel.Name = "_applyHintLabel";
            _applyHintLabel.Size = new Size(188, 15);
            _applyHintLabel.TabIndex = 0;
            _applyHintLabel.Text = "Changes apply as you make them.";

            _closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _closeButton.Location = new Point(852, 6);
            _closeButton.Name = "_closeButton";
            _closeButton.Size = new Size(80, 27);
            _closeButton.TabIndex = 1;
            _closeButton.Text = "Close";
            _closeButton.UseVisualStyleBackColor = true;
            _closeButton.Click += _closeButton_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = _closeButton;
            ClientSize = new Size(940, 547);
            Controls.Add(_detailPanel);
            Controls.Add(_listPanel);
            Controls.Add(_bottomPanel);
            Controls.Add(toolStrip1);
            MaximizeBox = false;
            MinimumSize = new Size(956, 586);
            Name = "OverlaysManagerForm";
            ShowIcon = false;
            //CenterScreen, not the dialogs' CenterParent, which only ShowDialog honors
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Overlays";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            _listPanel.ResumeLayout(false);
            _detailPanel.ResumeLayout(false);
            _identityGroupBox.ResumeLayout(false);
            _identityGroupBox.PerformLayout();
            _geometryGroupBox.ResumeLayout(false);
            _geometryGroupBox.PerformLayout();
            _lookGroupBox.ResumeLayout(false);
            _lookGroupBox.PerformLayout();
            _panelGroupBox.ResumeLayout(false);
            _panelGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_xUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_yUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_widthUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_heightUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_opacityTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)_backgroundAlphaTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)_shadowTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)_fontSizeUpDown).EndInit();
            _bottomPanel.ResumeLayout(false);
            _bottomPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripDropDownButton _newOverlayDropDownButton;
        private ToolStripMenuItem _newBoardOverlayMenuItem;
        private ToolStripMenuItem _newScoresOverlayMenuItem;
        private ToolStripMenuItem _newNamesOverlayMenuItem;
        private ToolStripMenuItem _newTimerOverlayMenuItem;
        private Panel _listPanel;
        private ListView _overlayList;
        private ColumnHeader _overlayColumn;
        private CheckBox _restoreOnStartupCheckBox;
        private Button _deleteButton;
        private Panel _detailPanel;
        private GroupBox _identityGroupBox;
        private Label _nameLabel;
        private TextBox _nameTextBox;
        private Label _nameMessageLabel;
        private Label _obsTitleLabel;
        private TextBox _obsTitleTextBox;
        private Label _renameHintLabel;
        private GroupBox _geometryGroupBox;
        private Label _xLabel;
        private NumericUpDown _xUpDown;
        private Label _yLabel;
        private NumericUpDown _yUpDown;
        private Label _widthLabel;
        private NumericUpDown _widthUpDown;
        private Label _heightLabel;
        private NumericUpDown _heightUpDown;
        private GroupBox _lookGroupBox;
        private Label _opacityLabel;
        private TrackBar _opacityTrackBar;
        private Label _opacityValueLabel;
        private Label _backgroundLabel;
        private Panel _backgroundColorPanel;
        private TrackBar _backgroundAlphaTrackBar;
        private Label _backgroundValueLabel;
        private Label _backgroundHintLabel;
        private Label _shadowLabel;
        private TrackBar _shadowTrackBar;
        private Label _shadowValueLabel;
        private Label _fontLabel;
        private ComboBox _fontFamilyComboBox;
        private Label _fontStyleLabel;
        private ComboBox _fontStyleComboBox;
        private CheckBox _fontSizeCheckBox;
        private NumericUpDown _fontSizeUpDown;
        private Label _fontSizeHintLabel;
        private GroupBox _panelGroupBox;
        private Label _noPanelOptionsLabel;
        private Label _teamsLabel;
        private CheckedListBox _teamsList;
        private CheckBox _rotationCheckBox;
        private CheckBox _showNameCheckBox;
        private CheckBox _colorFillCheckBox;
        private Label _teamsHintLabel;
        private Panel _bottomPanel;
        private Label _applyHintLabel;
        private Button _closeButton;
    }
}
