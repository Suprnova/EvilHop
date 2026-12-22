using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop;

/// <summary>
/// Represents a single HIP archive file in memory. This is the primary entry point for
/// all consumers, providing both high-level asset manipulation capabilities alongside low-level
/// block access through a dual-layer architecture with modal access control.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/EvilEngine/HIP_(File_Format)">Heavy Iron Modding documentation</seealso>
/// </remarks>
public class Archive(Serializer serializer, IReadOnlyList<Block> roots)
{
    /// <summary>
    /// The <see cref="Serialization.Serializer"/> used to construct this <see cref="Archive"/>. 
    /// </summary>
    public Serializer Serializer { get; } = serializer;

    /// <summary>
    /// The root <see cref="Block"/> objects that make up this <see cref="Archive"/>.
    /// </summary>
    public IReadOnlyList<Block> Roots { get; private set; } = roots;

    /// <summary>
    /// The session that owns this archive's assets, until it commits.
    /// </summary>
    internal AssetSession? OpenSession { get; set; }

    /// <summary>
    /// Load a HIP archive using the provided <paramref name="stream"/> and
    /// <paramref name="serializer"/> and return the constructed <see cref="Archive"/>.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to load from.</param>
    /// <param name="serializer">The <see cref="Serialization.Serializer"/> to use for serializing.</param>
    /// <returns>An <see cref="Archive"/> constructed from the provided parameters.</returns>
    public static Archive Load(Stream stream, Serializer serializer)
    {
        ArgumentNullException.ThrowIfNull(serializer);
        return new(serializer, serializer.Read(stream));
    }

    /// <summary>
    /// Loads a HIP archive built for <paramref name="game"/> from <paramref name="stream"/>, without
    /// stating a platform. The block layer works as usual; <see cref="OpenAssets()"/> refuses until a
    /// platform is stated, which <see cref="OpenAssets(Platform)"/> can do.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to load from.</param>
    /// <param name="game">The game the archive was built for.</param>
    /// <returns>An <see cref="Archive"/> constructed from the provided parameters.</returns>
    public static Archive Load(Stream stream, GameVersion game) => Load(stream, Serializer.Create(game));

    /// <summary>
    /// Loads a HIP archive built for <paramref name="game"/> on <paramref name="platform"/> from
    /// <paramref name="stream"/>.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to load from.</param>
    /// <param name="game">The game the archive was built for.</param>
    /// <param name="platform">The console the archive was built for.</param>
    /// <returns>An <see cref="Archive"/> constructed from the provided parameters.</returns>
    public static Archive Load(Stream stream, GameVersion game, Platform platform) =>
        Load(stream, Serializer.Create(game, platform));

    /// <summary>
    /// Creates a new, empty archive for <paramref name="serializer"/>'s game and platform, with the package
    /// values the NTSC-U US archives of that game's release share. Its creation and modification times are
    /// the current time.
    /// </summary>
    /// <remarks>
    /// The result doesn't always say what it was created for. An N100F archive names no platform, and the
    /// games after Battle for Bikini Bottom all stamp themselves as The Incredibles, so keep the game and
    /// platform to load it with: <see cref="Serializer.Sniff(Stream)"/> can't tell them all apart.
    /// </remarks>
    /// <param name="serializer">
    /// The <see cref="Serialization.Serializer"/> for the game and platform to create the archive for.
    /// </param>
    /// <returns>A new, empty <see cref="Archive"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="serializer"/> states no platform.</exception>
    public static Archive Create(Serializer serializer) => Create(serializer, DateTimeOffset.UtcNow);

    internal static Archive Create(Serializer serializer, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(serializer);

        var platform = serializer.Profile.Platform
            ?? throw new InvalidOperationException(
                $"A new archive can't be created without a platform: this {nameof(Serializer)} states none.");

        var archive = new Archive(serializer, ArchiveTemplate.Build(serializer, platform, now));
        using (archive.OpenAssets()) { } // an empty commit lays out the counts and stream padding for the platform
        return archive;
    }

    /// <summary>
    /// Saves a HIP archive to the provided <paramref name="stream"/> using <see cref="Serializer"/>.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to save to.</param>
    public void Save(Stream stream) => Serializer.Write(stream, Roots);

    /// <summary>
    /// Finds where the asset data, the <see cref="StreamData"/> block's bytes, sits in this archive, so a caller
    /// working with the blocks can cut each asset's bytes out by its <see cref="AssetHeader"/>.
    /// </summary>
    /// <remarks>
    /// Measuring writes every block before the data without keeping the bytes, so measure once and cut every asset
    /// from the result rather than measuring per asset.
    /// </remarks>
    /// <returns>The asset data and its position.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown while a session is open and hasn't committed: the asset blocks are detached until it does.
    /// </exception>
    public AssetData MeasureAssetData()
    {
        if (OpenSession is not null)
            throw new InvalidOperationException(
                $"This archive's assets are open in an {nameof(AssetSession)}. Commit it before measuring its asset data.");

        var stream = Roots.OfType<AssetStream>().Single();
        byte[] data = stream.Data.Data;
        return new AssetData(data, AssetReader.MeasureThrough(this, stream) - data.Length);
    }

    /// <summary>
    /// Enters Asset Mode, returning a session that owns this <see cref="Archive"/>'s assets until it
    /// is committed or disposed.
    /// </summary>
    /// <remarks>
    /// While the session is open, the <c>ATOC</c>, <c>LTOC</c>, and <c>DPAK</c> blocks are detached
    /// from <see cref="Roots"/> and their fields are locked. Any reference to them taken beforehand
    /// is orphaned for the session's lifetime and is not reused afterward.
    /// <para>
    /// The session's payloads read their bytes from the <c>DPAK</c>'s <see cref="StreamData.Data"/>
    /// array itself rather than copying them. Don't write to that array through a reference taken
    /// beforehand: the payloads would change with it.
    /// </para>
    /// </remarks>
    /// <returns>A new <see cref="AssetSession"/> over this <see cref="Archive"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Serializer"/> states no platform; use <see cref="OpenAssets(Platform)"/> to supply one.
    /// Also thrown while another session is open and hasn't committed.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the assets the layers list claim more bytes between them than the archive's asset data holds.
    /// </exception>
    public AssetSession OpenAssets() => AssetSession.Open(this, null);

    /// <summary>
    /// Enters Asset Mode like <see cref="OpenAssets()"/>, supplying the <paramref name="platform"/>
    /// the assets were built for when <see cref="Serializer"/> states none.
    /// </summary>
    /// <param name="platform">The console the archive was built for.</param>
    /// <returns>A new <see cref="AssetSession"/> over this <see cref="Archive"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Serializer"/> already states a different platform; a stated platform is never overridden.
    /// Also thrown while another session is open and hasn't committed.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the assets the layers list claim more bytes between them than the archive's asset data holds.
    /// </exception>
    public AssetSession OpenAssets(Platform platform) => AssetSession.Open(this, platform);

    /// <summary>
    /// Reads this <see cref="Archive"/>'s assets into a read-only <see cref="AssetView"/>, taking
    /// nothing from the archive: the blocks stay attached and unlocked, and nothing is committed.
    /// </summary>
    /// <returns>A new <see cref="AssetView"/> of this <see cref="Archive"/>'s assets.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Serializer"/> states no platform; use <see cref="ReadAssets(Platform)"/> to supply one.
    /// Also thrown while a session is open and hasn't committed.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the assets the layers list claim more bytes between them than the archive's asset data holds.
    /// </exception>
    public AssetView ReadAssets() => AssetView.Read(this, null);

    /// <summary>
    /// Reads this <see cref="Archive"/>'s assets like <see cref="ReadAssets()"/>, supplying the
    /// <paramref name="platform"/> the assets were built for when <see cref="Serializer"/> states none.
    /// </summary>
    /// <param name="platform">The console the archive was built for.</param>
    /// <returns>A new <see cref="AssetView"/> of this <see cref="Archive"/>'s assets.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Serializer"/> already states a different platform; a stated platform is never overridden.
    /// Also thrown while a session is open and hasn't committed.
    /// </exception>
    /// <exception cref="InvalidDataException">
    /// Thrown when the assets the layers list claim more bytes between them than the archive's asset data holds.
    /// </exception>
    public AssetView ReadAssets(Platform platform) => AssetView.Read(this, platform);
}
