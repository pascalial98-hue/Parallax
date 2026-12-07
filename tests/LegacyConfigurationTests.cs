using System.Text.Json;
using System.Text.Json.Nodes;
using PovPlus;

internal static partial class Program
{
    private static void TestLegacyConfiguration()
    {
        var directory = Directory.CreateTempSubdirectory("parallax-config-");
        var legacy = Path.Combine(directory.FullName, "PovPlus.json");
        var current = Path.Combine(directory.FullName, "Parallax.json");
        const string source = """
            {"$type":"PovPlus.Configuration, PovPlus","CameraNearPlane":0.001,"HasSeenCalibrationGuide":true,
             "Presets":[{"$type":"PovPlus.CameraPreset, PovPlus","Name":"PovPlus.Configuration, PovPlus",
             "Settings":{"MountedShoulder":{"$type":"PovPlus.ShoulderProfile, PovPlus","Side":-0.46}}}],
             "Unknown":{"$type":"Other.Type, Other","Value":"日常・测"}}
            """;
        try
        {
            Check(!LegacyConfiguration.CopyIfNeeded(current) && !File.Exists(current), "Fresh install uses defaults");
            File.WriteAllText(legacy, "{");
            try { LegacyConfiguration.CopyIfNeeded(current); throw new Exception("Expected a JSON error"); }
            catch (JsonException) { }
            Check(!File.Exists(current), "Failed migration leaves the destination available for retry");
            File.WriteAllText(legacy, source);
            var copies = 0;
            Parallel.For(0, 8, _ =>
            {
                if (LegacyConfiguration.CopyIfNeeded(current)) Interlocked.Increment(ref copies);
            });
            Check(copies == 1, "Only one concurrent first run publishes the new config");
            Check(File.ReadAllText(legacy) == source, "The original configuration is intact");
            var expected = JsonNode.Parse(source)!;
            expected["$type"] = "PovPlus.Configuration, Parallax";
            expected["Presets"]![0]!["$type"] = "PovPlus.CameraPreset, Parallax";
            expected["Presets"]![0]!["Settings"]!["MountedShoulder"]!["$type"] = "PovPlus.ShoulderProfile, Parallax";
            Check(JsonNode.DeepEquals(expected, JsonNode.Parse(File.ReadAllText(current))), "Only plugin type metadata changes");
            File.WriteAllText(current, "{}");
            Check(!LegacyConfiguration.CopyIfNeeded(current) && File.ReadAllText(current) == "{}", "Subsequent loads keep the user's settings");
            Check(directory.GetFiles().Length == 2, "No migration temp files remain");
        }
        finally { directory.Delete(true); }
    }
}
