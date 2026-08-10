using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EldenBingo.Settings
{
    /// <summary>
    /// The overlay library - every saved overlay, on screen or not. An entry only leaves by
    /// being deleted, so closing a window keeps it.
    /// </summary>
    internal static class OverlayConfigJsonHelper
    {
        private static List<OverlayWindowConfig> _configs;

        static OverlayConfigJsonHelper()
        {
            _configs = new List<OverlayWindowConfig>();
            LoadFromSettings();
        }

        //Private, unlike the helper this was cloned from: it writes the setting without flushing it,
        //and beside Save() that is a choice no caller should be offered
        private static void PutIntoSettings()
        {
            try
            {
                Properties.Settings.Default.OverlayWindowsJson = JsonConvert.SerializeObject(_configs, Formatting.None);
            }
            catch
            {
                Properties.Settings.Default.OverlayWindowsJson = "[]";
            }
        }

        private static void LoadFromSettings()
        {
            var json = Properties.Settings.Default.OverlayWindowsJson;
            _configs = new List<OverlayWindowConfig>();
            try
            {
                foreach (var entry in JsonConvert.DeserializeObject<JArray>(json) ?? new JArray())
                {
                    //Each entry catches for itself: one catch around the array would lose a whole
                    //layout to one bad overlay, and the next save would make that permanent
                    try
                    {
                        var config = entry.ToObject<OverlayWindowConfig>();
                        if (config == null)
                            continue;
                        RepairName(config);
                        _configs.Add(config);
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
                _configs = new List<OverlayWindowConfig>();
            }
        }

        /// <summary>
        /// Blank and duplicate names are re-seeded, not dropped - a hand-edited file is where both
        /// come from, and a duplicate is what lets OBS bind to the wrong window.
        /// </summary>
        private static void RepairName(OverlayWindowConfig config)
        {
            //Kept names are stored trimmed, not just compared trimmed: " Board 1" left as it came
            //would leave "Board 1" free for the next window
            var name = config.Name?.Trim() ?? string.Empty;
            config.Name = OverlayWindowConfig.IsNameFree(name, _configs)
                ? name
                : OverlayWindowConfig.SeedName(config.Panel.Type, _configs);
        }

        /// <summary>
        /// The one persist, called on the edge that ends a gesture, never per change - an opacity
        /// drag would write sixty times a second - and it flushes, unlike the popout's exit-only save.
        /// </summary>
        public static void Save()
        {
            PutIntoSettings();
            Properties.Settings.Default.Save();
        }

        public static OverlayWindowConfig[] Configs
        {
            get { return _configs.ToArray(); }
            set
            {
                _configs = new List<OverlayWindowConfig>(value);
                Save();
            }
        }
    }
}
