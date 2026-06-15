using Mages.Core;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace adc26_mages;

public class IgnoreFunctionConverter : JsonConverter<Function>
{
    public override Function Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return null;
    }

    public override void Write(Utf8JsonWriter writer, Function value, JsonSerializerOptions options)
    {
        writer.WriteNullValue(); // or skip entirely
    }
}
