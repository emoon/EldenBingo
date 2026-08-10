using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EldenBingo.Settings
{
    /// <summary>
    /// Tags a panel payload with its PanelType by name, not TypeNameHandling: that writes
    /// assembly-qualified names, so renaming or moving a config class drops every saved overlay of it.
    /// </summary>
    internal class OverlayPanelConfigConverter : JsonConverter<OverlayPanelConfig>
    {
        private const string TypeProperty = "Type";

        public override void WriteJson(JsonWriter writer, OverlayPanelConfig? value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }
            var obj = JObject.FromObject(value, serializer);
            obj[TypeProperty] = value.Type.ToString();
            obj.WriteTo(writer);
        }

        //Throws, never returns null: the caller's per-entry catch turns a throw into one skipped
        //entry, where a null panel would detonate later at render time
        public override OverlayPanelConfig ReadJson(JsonReader reader, Type objectType, OverlayPanelConfig? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var obj = JObject.Load(reader);
            var tag = obj[TypeProperty]?.Value<string>();
            //IsDefined as well as TryParse: a numeric tag parses to an enum value that has no case
            if (!Enum.TryParse<PanelType>(tag, out var type) || !Enum.IsDefined(type))
                throw new JsonSerializationException($"Unknown overlay panel type '{tag}'");

            var panel = OverlayPanelConfig.Create(type);
            using (var payloadReader = obj.CreateReader())
                serializer.Populate(payloadReader, panel);
            return panel;
        }
    }
}
