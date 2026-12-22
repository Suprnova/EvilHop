using EvilHop.Serialization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace EvilHop.Benchmarks;

/// <summary>One entry of <c>BuildProfiles.json</c>: the archives it covers, and the profile fields it sets for them.</summary>
internal sealed record BuildProfileEntry(string PathPattern, JsonObject Profile);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(List<BuildProfileEntry>))]
[JsonSerializable(typeof(FormatProfile))]
internal sealed partial class BenchmarkJsonContext : JsonSerializerContext;

/// <summary>
/// The Corpus tool's <c>BuildProfiles.json</c>, read without the Corpus tool: the builds whose archives
/// their game's default <see cref="FormatProfile"/> misreads, and what to change for them.
/// </summary>
/// <remarks>
/// Without these, those archives' assets fail to parse and degrade to raw bytes, which are cheap to read,
/// so a benchmark would understate their cost. An entry's fields are applied by name to the profile's
/// JSON form rather than through a list kept here, so a field added to <see cref="FormatProfile"/> needs
/// no change to this tool; a name the profile doesn't have, or can't set, fails instead of being ignored.
/// </remarks>
internal sealed class BuildProfiles
{
    private readonly List<BuildProfileEntry> _entries;

    private BuildProfiles(List<BuildProfileEntry> entries) => _entries = entries;

    /// <summary>Loads the manifest copied beside the tool.</summary>
    /// <exception cref="FileNotFoundException">Thrown when the manifest is missing.</exception>
    public static BuildProfiles LoadDefault()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "BuildProfiles.json");
        if (!File.Exists(path))
            throw new FileNotFoundException($"Build profile manifest not found at '{path}'.", path);

        return new BuildProfiles(
            JsonSerializer.Deserialize(File.ReadAllText(path), BenchmarkJsonContext.Default.ListBuildProfileEntry) ?? []);
    }

    /// <summary>
    /// <paramref name="profile"/> with the fields of the first entry whose pattern matches
    /// <paramref name="relativePath"/>, or unchanged when none does.
    /// </summary>
    /// <exception cref="InvalidDataException">Thrown when the entry names a field the profile doesn't have or can't set.</exception>
    public FormatProfile Resolve(FormatProfile profile, string relativePath)
    {
        var entry = _entries.FirstOrDefault(entry => PathPattern.Matches(entry.PathPattern, relativePath));
        return entry is null ? profile : Apply(profile, entry);
    }

    private static FormatProfile Apply(FormatProfile profile, BuildProfileEntry entry)
    {
        var fields = ToJson(profile);
        foreach (var (name, value) in entry.Profile)
        {
            if (!fields.ContainsKey(name))
                throw new InvalidDataException($"Build profile '{entry.PathPattern}' sets '{name}', which {nameof(FormatProfile)} doesn't have.");
            fields[name] = value?.DeepClone();
        }

        var applied = fields.Deserialize(BenchmarkJsonContext.Default.FormatProfile)!;

        // A computed member such as Endianness is written out but not read back, so check what took.
        var result = ToJson(applied);
        foreach (var (name, value) in entry.Profile)
            if (!JsonNode.DeepEquals(result[name], value))
                throw new InvalidDataException($"Build profile '{entry.PathPattern}' sets '{name}', which {nameof(FormatProfile)} can't take.");

        return applied;
    }

    private static JsonObject ToJson(FormatProfile profile) =>
        JsonSerializer.SerializeToNode(profile, BenchmarkJsonContext.Default.FormatProfile)!.AsObject();
}
