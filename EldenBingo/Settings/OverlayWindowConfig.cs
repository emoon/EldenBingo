using Newtonsoft.Json;

namespace EldenBingo.Settings
{
    //No Classic case: leaving the tag would let a hand-edited entry deserialize and then throw at
    //window construction, past the per-entry catch that exists to keep one bad entry off the rest
    internal enum PanelType
    {
        Board,
        Scores,
        Names,
        Timer
    }

    internal enum Rotation
    {
        None,
        Rotate90
    }

    internal class OverlayWindowConfig
    {
        public const int DefaultShadowOpacity = 50;

        public OverlayWindowConfig(OverlayPanelConfig panel, string name)
        {
            //A saved entry with no Panel deserializes through here as null and has nothing to draw;
            //throwing lets the loader skip it. A missing Name is repaired at load, not rejected here.
            Panel = panel ?? throw new ArgumentNullException(nameof(panel));
            Name = name;
        }

        /// <summary>
        /// Lowest free "&lt;PanelType&gt; &lt;n&gt;" for this type. Both the persistence loader and the
        /// manager seed names, and they must agree, so neither gets its own copy of this.
        /// </summary>
        public static string SeedName(PanelType type, IEnumerable<OverlayWindowConfig> existing)
        {
            for (int n = 1; ; ++n)
            {
                var name = $"{type} {n}";
                if (IsNameFree(name, existing))
                    return name;
            }
        }

        /// <summary>
        /// Whether a name can stand as it is: not blank, not already taken.
        /// </summary>
        public static bool IsNameFree(string? name, IEnumerable<OverlayWindowConfig> existing)
        {
            //Names come in null from a hand-edited file, so this may never assume it has a string
            if (string.IsNullOrWhiteSpace(name))
                return false;
            return !existing.Any(c => string.Equals(c.Name?.Trim(), name.Trim(), StringComparison.InvariantCultureIgnoreCase));
        }

        [JsonProperty]
        public string Name { get; set; }

        [JsonProperty]
        public Point Location { get; set; }

        [JsonProperty]
        public Size Size { get; set; }

        [JsonProperty]
        public float Opacity { get; set; } = 1f;

        [JsonProperty]
        public bool Open { get; set; }

        //null is fully transparent, so Color.Empty may never be given a meaning of its own -
        //it round-trips back as null and the two would be indistinguishable
        [JsonProperty]
        public Color? Background { get; set; }

        [JsonProperty]
        public int ShadowOpacity { get; set; } = DefaultShadowOpacity;

        [JsonProperty]
        public string? FontFamily { get; set; }

        [JsonProperty]
        public FontStyle? FontStyle { get; set; }

        [JsonProperty]
        public float? FontSize { get; set; }

        [JsonProperty]
        [JsonConverter(typeof(OverlayPanelConfigConverter))]
        public OverlayPanelConfig Panel { get; set; }
    }

    /// <summary>
    /// What the two list panel types carry beyond the common config, in one interface because they
    /// carry it as a set: the manager shows and hides these two knobs together.
    /// </summary>
    internal interface IListPanelConfig
    {
        //Which teams are drawn and how many slots are reserved, in one field so the manager edits
        //both jobs without branching on type. Null shows every team.
        int[]? Teams { get; set; }

        //The team color behind the text. Defaults differ by type and stay on the classes: neither
        //look may change under a config predating the knob.
        bool ColorFill { get; set; }
    }

    internal abstract class OverlayPanelConfig
    {
        /// <summary>
        /// The one PanelType-to-config mapping: split in two, a type added to only one of them
        /// would spawn from the manager and then drop out of every saved overlay on load.
        /// </summary>
        public static OverlayPanelConfig Create(PanelType type) => type switch
        {
            PanelType.Board => new BoardPanelConfig(),
            PanelType.Scores => new ScoresPanelConfig(),
            PanelType.Names => new NamesPanelConfig(),
            PanelType.Timer => new TimerPanelConfig(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "No panel config for this panel type"),
        };

        //Written by OverlayPanelConfigConverter as the tag, so it is not serialized from here as well
        [JsonIgnore]
        public abstract PanelType Type { get; }
    }

    internal sealed class BoardPanelConfig : OverlayPanelConfig
    {
        public override PanelType Type => PanelType.Board;
    }

    internal sealed class ScoresPanelConfig : OverlayPanelConfig, IListPanelConfig
    {
        public override PanelType Type => PanelType.Scores;

        [JsonProperty]
        public int[]? Teams { get; set; }

        //True by default, and so absent from every saved overlay written before this: the counter
        //square has always been filled, and Populate leaves the default standing
        [JsonProperty]
        public bool ColorFill { get; set; } = true;

        //Off leaves the counter squares alone in the column, which is the point: a scores window
        //narrowed to the squares pairs with a names window the way two list panels already align
        [JsonProperty]
        public bool ShowName { get; set; } = true;
    }

    internal sealed class NamesPanelConfig : OverlayPanelConfig, IListPanelConfig
    {
        public override PanelType Type => PanelType.Names;

        [JsonProperty]
        public int[]? Teams { get; set; }

        [JsonProperty]
        public Rotation Rotation { get; set; }

        [JsonProperty]
        public bool ColorFill { get; set; }
    }

    internal sealed class TimerPanelConfig : OverlayPanelConfig
    {
        public override PanelType Type => PanelType.Timer;
    }
}
