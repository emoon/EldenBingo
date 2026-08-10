namespace EldenBingo.UI
{
    /// <summary>
    /// The app's color dialog. The streamer's mixed colors live in one delimited setting that must
    /// ride in and back out each showing - done here, not at every surface that picks a color.
    /// </summary>
    internal static class ColorPicker
    {
        private const string CustomColorDelimiter = ",";

        /// <summary>The color that was picked, or null if the dialog was cancelled.</summary>
        public static Color? Pick(IWin32Window owner, Color current)
        {
            using var dialog = new ColorDialog
            {
                CustomColors = customColors(),
                Color = current,
            };
            var picked = dialog.ShowDialog(owner) == DialogResult.OK ? dialog.Color : (Color?)null;
            //Kept even when the dialog was cancelled: a color the streamer mixed is one they built,
            //whether or not they took it this time
            Properties.Settings.Default.CustomColors = string.Join(CustomColorDelimiter, dialog.CustomColors);
            return picked;
        }

        private static int[] customColors()
        {
            var colors = new List<int>();
            foreach (var token in Properties.Settings.Default.CustomColors.Split(CustomColorDelimiter))
            {
                if (int.TryParse(token, out var color))
                    colors.Add(color);
            }
            return colors.ToArray();
        }
    }
}
