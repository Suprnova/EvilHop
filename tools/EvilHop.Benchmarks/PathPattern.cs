using System.Text.RegularExpressions;

namespace EvilHop.Benchmarks;

/// <summary>
/// Matches a corpus-relative path, such as <c>bfbb/release/GC/NTSC-U/US/boot.HIP</c>, against a pattern,
/// by the Corpus tool's rule for <c>BuildProfiles.json</c>.
/// </summary>
/// <remarks>
/// A pattern with no <c>*</c> is a case-insensitive prefix. One with <c>*</c> is a glob over the whole
/// path, where <c>*</c> stands for one path segment or part of one, and <c>**</c> for any number of them.
/// </remarks>
internal static class PathPattern
{
    private static readonly Dictionary<string, Regex> Globs = [];

    public static bool Matches(string pattern, string relativePath) =>
        pattern.Contains('*', StringComparison.Ordinal)
            ? GlobFor(pattern).IsMatch(relativePath)
            : relativePath.StartsWith(pattern, StringComparison.OrdinalIgnoreCase);

    private static Regex GlobFor(string pattern)
    {
        if (!Globs.TryGetValue(pattern, out var glob))
        {
            string body = Regex.Escape(pattern)
                .Replace(@"\*\*", ".*", StringComparison.Ordinal)
                .Replace(@"\*", "[^/]*", StringComparison.Ordinal);
            glob = new Regex($"^{body}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            Globs[pattern] = glob;
        }
        return glob;
    }
}
