using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace PovPlus;

internal static class LegacyConfiguration
{
    internal static bool CopyIfNeeded(string destination)
    {
        var directory = Path.GetDirectoryName(destination)!;
        var source = Path.Combine(directory, "PovPlus.json");
        if (File.Exists(destination) || !File.Exists(source)) return false;

        // Dalamud includes assembly names on nested objects as well as the root.
        // Preserve unknown settings, preset names and numbers without deserializing types.
        using var document = JsonDocument.Parse(File.ReadAllText(source));
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Expected a JSON object in PovPlus.json.");

        var temporary = Path.Combine(directory, $".parallax-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new Utf8JsonWriter(file, new JsonWriterOptions
                   { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            {
                WriteElement(document.RootElement, writer);
            }
            try { File.Move(temporary, destination); }
            catch (IOException) when (File.Exists(destination)) { return false; }
            return true;
        }
        finally { File.Delete(temporary); }
    }

    private static void WriteElement(JsonElement element, Utf8JsonWriter writer)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                foreach (var property in element.EnumerateObject())
                {
                    writer.WritePropertyName(property.Name);
                    const string oldAssembly = ", PovPlus";
                    if (property.NameEquals("$type") && property.Value.ValueKind == JsonValueKind.String
                        && property.Value.GetString() is { } type && type.StartsWith("PovPlus.", StringComparison.Ordinal)
                        && type.EndsWith(oldAssembly, StringComparison.Ordinal))
                        writer.WriteStringValue(type[..^oldAssembly.Length] + ", Parallax");
                    else
                        WriteElement(property.Value, writer);
                }
                writer.WriteEndObject();
                break;
            case JsonValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in element.EnumerateArray()) WriteElement(item, writer);
                writer.WriteEndArray();
                break;
            default:
                element.WriteTo(writer);
                break;
        }
    }
}
