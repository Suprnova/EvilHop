using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop.Benchmarks;

/// <summary>An archive under the corpus root.</summary>
/// <param name="FullPath">Its absolute path.</param>
/// <param name="RelativePath">
/// Its path from the root, <c>/</c>-separated and starting with its game's folder:
/// <c>bfbb/release/GC/NTSC-U/US/boot.HIP</c>. <c>BuildProfiles.json</c> and <c>--filter</c> match against this.
/// </param>
/// <param name="Game">The game its top folder names.</param>
internal sealed record CorpusArchive(string FullPath, string RelativePath, GameVersion Game);

/// <summary>
/// The archives under a corpus root laid out as <c>artifacts/</c> is, one folder per game, and the
/// serializer each one reads correctly with.
/// </summary>
internal sealed class Corpus
{
    private static readonly Dictionary<string, GameVersion> GamesByFolder = new(StringComparer.OrdinalIgnoreCase)
    {
        ["n100f"] = GameVersion.N100F,
        ["bfbb"] = GameVersion.BFBB,
        ["incredibles"] = GameVersion.Incredibles,
        ["tssm"] = GameVersion.TSSM,
        ["rotu"] = GameVersion.ROTU,
        ["rat"] = GameVersion.Ratatouille,
    };

    private readonly string _root;
    private readonly BuildProfiles _profiles;

    /// <exception cref="DirectoryNotFoundException">Thrown when <paramref name="root"/> doesn't exist.</exception>
    public Corpus(string root, BuildProfiles profiles)
    {
        _root = Path.GetFullPath(root);
        if (!Directory.Exists(_root))
            throw new DirectoryNotFoundException($"Corpus root '{root}' does not exist.");
        _profiles = profiles;
    }

    /// <summary>
    /// Every HIP and HOP under a game's folder whose relative path matches <paramref name="filter"/>, or all
    /// of them when it is <see langword="null"/>, in a fixed order. Folders that name no game are skipped.
    /// </summary>
    public IEnumerable<CorpusArchive> Discover(string? filter)
    {
        foreach (string folder in Directory.EnumerateDirectories(_root).Order(StringComparer.OrdinalIgnoreCase))
        {
            if (!GamesByFolder.TryGetValue(Path.GetFileName(folder), out var game)) continue;

            var files = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Where(IsArchive)
                .Order(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
            {
                string relative = RelativePathOf(file);
                if (filter is null || PathPattern.Matches(filter, relative))
                    yield return new CorpusArchive(file, relative, game);
            }
        }
    }

    /// <summary>The archive at <paramref name="relativePath"/>, such as <c>bfbb/release/GC/NTSC-U/US/boot.HIP</c>.</summary>
    /// <exception cref="FileNotFoundException">Thrown when there is no such file.</exception>
    /// <exception cref="ArgumentException">Thrown when its top folder names no game.</exception>
    public CorpusArchive Find(string relativePath)
    {
        string full = Path.GetFullPath(Path.Combine(_root, relativePath));
        if (!File.Exists(full))
            throw new FileNotFoundException($"No archive at '{relativePath}' under '{_root}'.", full);

        string relative = RelativePathOf(full);
        string folder = relative.Split('/')[0];
        if (!GamesByFolder.TryGetValue(folder, out var game))
            throw new ArgumentException($"'{folder}' names no game; expected one of {string.Join(", ", GamesByFolder.Keys)}.", nameof(relativePath));

        return new CorpusArchive(full, relative, game);
    }

    /// <summary>
    /// The serializer <paramref name="archive"/> reads correctly with: its game's, on the platform its
    /// bytes declare (GameCube when they declare none), then with <c>BuildProfiles.json</c> applied, which
    /// names the platform where the bytes can't.
    /// </summary>
    public Serializer SerializerFor(CorpusArchive archive, byte[] bytes)
    {
        Platform platform;
        using (var stream = new MemoryStream(bytes, writable: false))
            platform = Serializer.Sniff(stream, archive.Game).Profile?.Platform ?? Platform.GameCube;

        var profile = Serializer.Create(archive.Game, platform).Profile;
        return Serializer.Create(_profiles.Resolve(profile, archive.RelativePath));
    }

    private string RelativePathOf(string file) =>
        Path.GetRelativePath(_root, file).Replace(Path.DirectorySeparatorChar, '/');

    private static bool IsArchive(string file) =>
        Path.GetExtension(file).Equals(".hip", StringComparison.OrdinalIgnoreCase)
        || Path.GetExtension(file).Equals(".hop", StringComparison.OrdinalIgnoreCase);
}
