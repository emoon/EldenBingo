using EldenBingo.Settings;
using EldenBingoCommon;

namespace EldenBingo.UI
{
    /// <summary>
    /// The overlay configuration surface: library on the left, the selected overlay's settings on
    /// the right. There is no OK - a change previews at once and reaches disk when its edit commits.
    /// </summary>
    internal partial class OverlaysManagerForm : Form
    {
        private const string GlobalFamilyItem = "(Global bingo font)";
        private const string GlobalStyleItem = "(Global font style)";

        private const string BoardHasNoOptions =
            "A board overlay has no options of its own.\r\n\r\n" +
            "Background and Text shadow are ignored for it: the board paints its own opaque grid " +
            "over the whole window, and it already draws a shadow under its square text.\r\n\r\n" +
            "So is the font override. A board is drawn by the same control the classic popout uses, " +
            "which sizes its own text and takes its family from the global bingo font.\r\n\r\n" +
            "Opacity is the one thing here that does reach it.";

        private const string TimerHasNoOptions = "A timer overlay has no options of its own.";

        //What the style box can say. Underline and strikeout reach the config only through a
        //hand-edited file, and the box shows the bold-and-italic part of one it cannot express.
        private static readonly (FontStyle Style, string Name)[] FontStyles =
        {
            (FontStyle.Regular, "Regular"),
            (FontStyle.Bold, "Bold"),
            (FontStyle.Italic, "Italic"),
            (FontStyle.Bold | FontStyle.Italic, "Bold Italic"),
        };

        private readonly OverlaysController _overlays;

        private bool _updating;
        private bool _shown;

        /// <summary>
        /// Whether an event came from this form rather than from a streamer: loading fields raises the
        /// same events an edit does, and creating the list's handle replays one ItemChecked per item.
        /// </summary>
        private bool NotAnEdit => _updating || !_shown;

        public OverlaysManagerForm(OverlaysController overlays)
        {
            _overlays = overlays;
            InitializeComponent();
            fillChoiceBoxes();
            _restoreOnStartupCheckBox.Checked = Properties.Settings.Default.RestoreOverlaysOnStartup;
            _overlays.OverlaysChanged += overlays_OverlaysChanged;
            refreshList(null);
        }

        /// <summary>
        /// The three boxes whose contents come from outside the library: the installed fonts, the
        /// styles this form can express, and the teams the app has colors for.
        /// </summary>
        private void fillChoiceBoxes()
        {
            _fontFamilyComboBox.Items.Add(GlobalFamilyItem);
            foreach (var family in FontFamily.Families.OrderBy(f => f.Name))
                _fontFamilyComboBox.Items.Add(family.Name);
            _fontStyleComboBox.Items.Add(GlobalStyleItem);
            foreach (var style in FontStyles)
                _fontStyleComboBox.Items.Add(style.Name);
            for (int team = 0; team < BingoConstants.TeamColors.Length; ++team)
                _teamsList.Items.Add(BingoConstants.GetTeamName(team));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _shown = true;
            syncOpenState();
            //A selection made before the handle existed is not one the list will report, so the
            //detail pane only has something to load once the window is up
            loadSelected();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            //An overlay dragged, resized or dimmed by its own chrome moved the config these fields
            //are a view of. Identity is left alone: reloading it would throw away a name being typed.
            loadGeometry();
            loadLook();
        }

        /// <summary>
        /// Brings one overlay's settings up, which is what the gear on its chrome does - the one route
        /// in that skips finding the window in a list, so it works for a window too small to read.
        /// </summary>
        public void SelectOverlay(OverlayWindowConfig config)
        {
            foreach (ListViewItem item in _overlayList.Items)
            {
                if (item.Tag != config)
                    continue;
                //Selecting is what loads the pane, through the list's own event; before the window
                //is up there is no event and OnShown loads it instead
                item.Selected = true;
                item.EnsureVisible();
                return;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _overlays.OverlaysChanged -= overlays_OverlaysChanged;
            //Still an edit committing, not a fifth kind of write: measured, a title-bar close raises
            //no Leave, so a value typed and never tabbed out of reached the window but not the file
            OverlayConfigJsonHelper.Save();
        }

        private OverlayWindowConfig? SelectedConfig =>
            _overlayList.SelectedItems.Count == 1 ? (OverlayWindowConfig)_overlayList.SelectedItems[0].Tag! : null;

        /// <summary>
        /// Rebuilds the list from the library. Only the paths that change what the library holds -
        /// spawn and delete - need this; a window merely opening or closing is a tick.
        /// </summary>
        private void refreshList(OverlayWindowConfig? select)
        {
            _updating = true;
            _overlayList.BeginUpdate();
            _overlayList.Items.Clear();
            foreach (var config in OverlayConfigJsonHelper.Configs)
            {
                var item = _overlayList.Items.Add(new ListViewItem(config.Name) { Tag = config });
                item.Selected = config == select;
            }
            if (_overlayList.SelectedItems.Count == 0 && _overlayList.Items.Count > 0)
                _overlayList.Items[0].Selected = true;
            _overlayList.EndUpdate();
            _updating = false;
            syncOpenState();
            loadSelected();
        }

        /// <summary>
        /// The tick and the graying, both read off the live windows rather than the saved Open flag:
        /// with restore-on-startup off, a saved entry is closed however it was left.
        /// </summary>
        private void syncOpenState()
        {
            _updating = true;
            foreach (ListViewItem item in _overlayList.Items)
            {
                var open = item.Tag is OverlayWindowConfig config && _overlays.IsOverlayOpen(config);
                item.Checked = open;
                item.ForeColor = open ? _overlayList.ForeColor : SystemColors.GrayText;
            }
            _updating = false;
        }

        private void loadSelected()
        {
            var config = SelectedConfig;
            _detailPanel.Enabled = config != null;
            _deleteButton.Enabled = config != null;
            if (config == null)
                return;
            _updating = true;
            _nameTextBox.Text = config.Name;
            _updating = false;
            _nameMessageLabel.Text = string.Empty;
            _obsTitleTextBox.Text = OverlayWindowForm.TitleFor(config);
            loadGeometry();
            loadLook();
            loadPanel(config);
        }

        private void loadGeometry()
        {
            if (SelectedConfig is not OverlayWindowConfig config)
                return;
            _updating = true;
            _xUpDown.Value = clamped(_xUpDown, config.Location.X);
            _yUpDown.Value = clamped(_yUpDown, config.Location.Y);
            _widthUpDown.Value = clamped(_widthUpDown, config.Size.Width);
            _heightUpDown.Value = clamped(_heightUpDown, config.Size.Height);
            _updating = false;
        }

        private void loadLook()
        {
            if (SelectedConfig is not OverlayWindowConfig config)
                return;
            _updating = true;
            _opacityTrackBar.Value = clamped(_opacityTrackBar, percentOf(config.Opacity));
            //The swatch shows the color and the bar its alpha, so a color stays visible while the
            //background is off. Null and alpha 0 are one state: Color.Empty round-trips back as null.
            _backgroundColorPanel.BackColor = Color.FromArgb(255, config.Background ?? Color.Black);
            _backgroundAlphaTrackBar.Value = clamped(_backgroundAlphaTrackBar, OverlayText.Percent(config.Background?.A ?? 0));
            _shadowTrackBar.Value = clamped(_shadowTrackBar, config.ShadowOpacity);
            _fontFamilyComboBox.SelectedIndex = indexOfFamily(config.FontFamily);
            _fontStyleComboBox.SelectedIndex = indexOfStyle(config.FontStyle);
            _fontSizeCheckBox.Checked = config.FontSize.HasValue;
            if (config.FontSize is float size)
                _fontSizeUpDown.Value = clamped(_fontSizeUpDown, (decimal)size);
            syncFontSizeBox();
            _updating = false;
            updateLookText();
        }

        /// <summary>
        /// The Panel group swaps by type rather than being rebuilt: every control lives in the
        /// designer and each type shows the ones it owns.
        /// </summary>
        private void loadPanel(OverlayWindowConfig config)
        {
            var names = config.Panel as NamesPanelConfig;
            var scores = config.Panel as ScoresPanelConfig;
            var listPanel = config.Panel as IListPanelConfig;
            _updating = true;
            for (int team = 0; team < _teamsList.Items.Count; ++team)
                _teamsList.SetItemChecked(team, listPanel?.Teams?.Contains(team) == true);
            _rotationCheckBox.Checked = names?.Rotation == Rotation.Rotate90;
            _showNameCheckBox.Checked = scores?.ShowName == true;
            _colorFillCheckBox.Checked = listPanel?.ColorFill == true;
            _updating = false;

            var board = config.Panel is BoardPanelConfig;
            _teamsLabel.Visible = _teamsList.Visible = _teamsHintLabel.Visible = listPanel != null;
            _rotationCheckBox.Visible = names != null;
            _showNameCheckBox.Visible = scores != null;
            //Scores fills the counter square and names the whole row, so the tick reads the same on
            //both; the slot below it is whichever of the two the panel type owns
            _colorFillCheckBox.Visible = listPanel != null;
            _noPanelOptionsLabel.Visible = listPanel == null;
            _noPanelOptionsLabel.Text = board ? BoardHasNoOptions : TimerHasNoOptions;
            //Grayed rather than left live, now that the pane beside them says why: a drag that changes
            //nothing on screen is the worst way to find out a knob does not apply here.
            _backgroundColorPanel.Enabled = _backgroundAlphaTrackBar.Enabled = _shadowTrackBar.Enabled =
                _fontFamilyComboBox.Enabled = _fontStyleComboBox.Enabled = _fontSizeCheckBox.Enabled = !board;
            syncFontSizeBox();
        }

        /// <summary>
        /// The size box is dead unless the tick beside it is both available and set - the tick
        /// carries whether this panel type has a font override at all.
        /// </summary>
        private void syncFontSizeBox() =>
            _fontSizeUpDown.Enabled = _fontSizeCheckBox.Enabled && _fontSizeCheckBox.Checked;

        private void updateLookText()
        {
            _opacityValueLabel.Text = $"{_opacityTrackBar.Value}%";
            _backgroundValueLabel.Text = $"{_backgroundAlphaTrackBar.Value}%";
            _shadowValueLabel.Text = $"{_shadowTrackBar.Value}%";
        }

        private static int percentOf(float opacity) => (int)Math.Round(opacity * 100f);

        /// <summary>
        /// A family this machine lacks is added to the box, not read as no override: any Look edit
        /// writes the whole group, and would strip the override off a config from another machine.
        /// </summary>
        private int indexOfFamily(string? family)
        {
            if (string.IsNullOrWhiteSpace(family))
                return 0;
            var index = _fontFamilyComboBox.Items.IndexOf(family);
            return index >= 0 ? index : _fontFamilyComboBox.Items.Add(family);
        }

        /// <summary>
        /// Masked to what the box can show, so a style it cannot name still selects the nearest one
        /// it can rather than reading as no override at all.
        /// </summary>
        private static int indexOfStyle(FontStyle? style)
        {
            if (style is not FontStyle wanted)
                return 0;
            var masked = wanted & (FontStyle.Bold | FontStyle.Italic);
            return 1 + Array.FindIndex(FontStyles, s => s.Style == masked);
        }

        /// <summary>
        /// NumericUpDown throws rather than clamps a value outside its range, which a hand-edited
        /// config can carry; the bounds sit past every addressable coordinate, so nothing real clips.
        /// </summary>
        private static decimal clamped(NumericUpDown field, decimal value) =>
            Math.Clamp(value, field.Minimum, field.Maximum);

        private static int clamped(TrackBar field, int value) =>
            Math.Clamp(value, field.Minimum, field.Maximum);

        /// <summary>
        /// Every edge that ends an edit: a slider let go, a typed field losing focus, a tick clicked.
        /// Never a continuous change - an opacity drag would write the library sixty times a second.
        /// </summary>
        private void editCommitted(object sender, EventArgs e)
        {
            if (NotAnEdit)
                return;
            OverlayConfigJsonHelper.Save();
        }

        private void _overlayList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!NotAnEdit)
                loadSelected();
        }

        private void _overlayList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (NotAnEdit || e.Item.Tag is not OverlayWindowConfig config)
                return;
            if (e.Item.Checked)
                _overlays.OpenOverlay(config);
            else
                _overlays.CloseOverlay(config);
            //The window that opened or closed already synced the list through OverlaysChanged; this
            //covers the tick that changed nothing, so the graying can never disagree with it
            syncOpenState();
        }

        private void overlays_OverlaysChanged(object? sender, EventArgs e) => syncOpenState();

        private void _restoreOnStartupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (NotAnEdit)
                return;
            //The one field here that is a user setting rather than part of the library, so it saves
            //itself instead of going through editCommitted, which writes the library file
            Properties.Settings.Default.RestoreOverlaysOnStartup = _restoreOnStartupCheckBox.Checked;
            Properties.Settings.Default.Save();
        }

        private void _nameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (NotAnEdit || SelectedConfig is not OverlayWindowConfig config)
                return;
            var name = _nameTextBox.Text.Trim();
            //Never silently declined: what is being edited is the string an OBS source binds to, so
            //a name that cannot be taken says why, and the window keeps the title it already has
            if (string.IsNullOrEmpty(name))
            {
                _nameMessageLabel.Text = "A name is required.";
                return;
            }
            //The same uniqueness rule the loader repairs a hand-edited file with, minus this
            //overlay, which is allowed to keep the name it already owns
            if (!OverlayWindowConfig.IsNameFree(name, OverlayConfigJsonHelper.Configs.Where(c => c != config)))
            {
                _nameMessageLabel.Text = "Another overlay already has this name.";
                return;
            }
            _nameMessageLabel.Text = string.Empty;
            config.Name = name;
            _overlayList.SelectedItems[0].Text = name;
            _obsTitleTextBox.Text = OverlayWindowForm.TitleFor(config);
            _overlays.ApplyOverlayConfig(config);
        }

        private void geometryTextChanged(object sender, EventArgs e)
        {
            if (NotAnEdit || SelectedConfig is not OverlayWindowConfig config)
                return;
            config.Location = new Point(
                (int)(typed(_xUpDown) ?? config.Location.X),
                (int)(typed(_yUpDown) ?? config.Location.Y));
            config.Size = new Size(
                (int)(typed(_widthUpDown) ?? config.Size.Width),
                (int)(typed(_heightUpDown) ?? config.Size.Height));
            _overlays.ApplyOverlayConfig(config);
        }

        /// <summary>
        /// The box's text as typed, or null while half-typed - the caller keeps what it had. Not Value:
        /// that updates only on focus loss, and its getter rewrites a pending edit under the second digit.
        /// </summary>
        private static decimal? typed(NumericUpDown field) =>
            decimal.TryParse(field.Text, out var value) ? clamped(field, value) : null;

        /// <summary>
        /// The whole Look group off one handler, the way the four geometry fields are: every control
        /// in it is read, so no field needs a handler that repeats this one.
        /// </summary>
        private void lookChanged(object sender, EventArgs e)
        {
            if (NotAnEdit || SelectedConfig is not OverlayWindowConfig config)
                return;
            //A 0-100 bar cannot name every value its field holds, and this handler writes the whole group
            //on any edit: while a bar still reads back what is stored, the stored value stands.
            if (_opacityTrackBar.Value != percentOf(config.Opacity))
                config.Opacity = _opacityTrackBar.Value / 100f;
            var storedAlpha = config.Background?.A ?? 0;
            var alpha = _backgroundAlphaTrackBar.Value == OverlayText.Percent(storedAlpha)
                ? storedAlpha
                : OverlayText.Alpha(_backgroundAlphaTrackBar.Value);
            //Alpha rides in the color, so transparent, solid and a 40% black card behind the names
            //are three values of one field rather than three knobs
            config.Background = alpha == 0 ? null : Color.FromArgb(alpha, _backgroundColorPanel.BackColor);
            config.ShadowOpacity = _shadowTrackBar.Value;
            config.FontFamily = _fontFamilyComboBox.SelectedIndex > 0 ? (string)_fontFamilyComboBox.SelectedItem! : null;
            //Bold and italic are all the style box can name; anything else came from a hand-edited
            //file and rides along rather than being written off by an edit elsewhere in this group
            var unnameable = (config.FontStyle ?? FontStyle.Regular) & ~(FontStyle.Bold | FontStyle.Italic);
            config.FontStyle = _fontStyleComboBox.SelectedIndex > 0
                ? FontStyles[_fontStyleComboBox.SelectedIndex - 1].Style | unnameable
                : null;
            if (!_fontSizeCheckBox.Checked)
                config.FontSize = null;
            else if (typed(_fontSizeUpDown) is decimal pinned)
                config.FontSize = (float)pinned;
            syncFontSizeBox();
            updateLookText();
            _overlays.ApplyOverlayConfig(config);
        }

        private void _backgroundColorPanel_Click(object sender, EventArgs e)
        {
            if (SelectedConfig == null || ColorPicker.Pick(this, _backgroundColorPanel.BackColor) is not Color picked)
                return;
            _updating = true;
            _backgroundColorPanel.BackColor = picked;
            //Picking a color for a background that is switched off would otherwise change nothing
            //at all, which reads as the swatch being dead
            if (_backgroundAlphaTrackBar.Value == 0)
                _backgroundAlphaTrackBar.Value = _backgroundAlphaTrackBar.Maximum;
            _updating = false;
            //A dialog's OK is both the value change and the edit committing
            lookChanged(sender, e);
            editCommitted(sender, e);
        }

        private void panelOptionsChanged(object sender, EventArgs e)
        {
            //Rotation and the name tick each belong to one panel type and test for it themselves;
            //the fill is the write both types share, and so the only one that needs the cast
            if (NotAnEdit || SelectedConfig is not OverlayWindowConfig config || config.Panel is not IListPanelConfig listPanel)
                return;
            if (config.Panel is NamesPanelConfig names)
                names.Rotation = _rotationCheckBox.Checked ? Rotation.Rotate90 : Rotation.None;
            if (config.Panel is ScoresPanelConfig scores)
                scores.ShowName = _showNameCheckBox.Checked;
            listPanel.ColorFill = _colorFillCheckBox.Checked;
            _overlays.ApplyOverlayConfig(config);
        }

        private void _teamsList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (NotAnEdit || SelectedConfig is not OverlayWindowConfig config || config.Panel is not IListPanelConfig listPanel)
                return;
            //ItemCheck runs before the box updates, so the item that was clicked answers from the
            //event and the rest from the list
            var teams = new List<int>();
            for (int team = 0; team < _teamsList.Items.Count; ++team)
            {
                var ticked = team == e.Index ? e.NewValue == CheckState.Checked : _teamsList.GetItemChecked(team);
                if (ticked)
                    teams.Add(team);
            }
            //None ticked is the live roster, which is the null a fresh overlay already carries
            listPanel.Teams = teams.Count == 0 ? null : teams.ToArray();
            _overlays.ApplyOverlayConfig(config);
        }

        private void _newBoardOverlayMenuItem_Click(object sender, EventArgs e) => newOverlay(PanelType.Board);

        private void _newScoresOverlayMenuItem_Click(object sender, EventArgs e) => newOverlay(PanelType.Scores);

        private void _newNamesOverlayMenuItem_Click(object sender, EventArgs e) => newOverlay(PanelType.Names);

        private void _newTimerOverlayMenuItem_Click(object sender, EventArgs e) => newOverlay(PanelType.Timer);

        private void newOverlay(PanelType type) => refreshList(_overlays.OpenOverlayWindow(type));

        private void _deleteButton_Click(object sender, EventArgs e)
        {
            if (SelectedConfig is not OverlayWindowConfig config)
                return;
            //The only destructive act in this window, and so the only one that asks: closing an
            //overlay keeps its whole config, deleting is what throws it away
            var answer = MessageBox.Show(this, $"Delete the overlay \"{config.Name}\"?", Application.ProductName,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return;
            var index = _overlayList.SelectedIndices[0];
            _overlays.DeleteOverlay(config);
            refreshList(null);
            if (index < _overlayList.Items.Count)
                _overlayList.Items[index].Selected = true;
        }

        private void _closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
