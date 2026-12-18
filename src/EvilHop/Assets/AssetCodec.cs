using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// Reads and writes one asset at a time, for a caller that holds an archive's blocks and decodes some of its
/// assets itself.
/// </summary>
/// <remarks>
/// A read parses the asset exactly as <see cref="Archive.OpenAssets()"/> and <see cref="Archive.ReadAssets()"/> do, and
/// a write gives the bytes a session's commit would write for it, without the padding between assets.
/// <see cref="AssetData"/> cuts an asset's bytes out of an archive's blocks.
/// </remarks>
public static class AssetCodec
{
    /// <summary>
    /// Reads the asset <paramref name="header"/> describes from <paramref name="bytes"/>.
    /// </summary>
    /// <remarks>
    /// An asset that fails to parse degrades to its untyped form holding <paramref name="bytes"/>, as in a session, and
    /// <paramref name="diagnostic"/> says why. Such an asset writes back the same bytes, so a caller comparing writes
    /// checks <paramref name="diagnostic"/> and <see cref="Asset.Support"/> rather than the bytes alone. The asset keeps
    /// a copy of <paramref name="bytes"/>, so the caller may reuse them.
    /// </remarks>
    /// <param name="bytes">The asset's bytes: <see cref="AssetHeader.Size"/> of them.</param>
    /// <param name="header">
    /// The asset's header, whose <see cref="AssetHeader.Type"/> chooses the codec and whose ID, name and flags the
    /// asset takes, with its <see cref="AssetHeader.Debug"/>.
    /// </param>
    /// <param name="profile">The profile to read with, which must state a platform.</param>
    /// <param name="diagnostic">Why the parse failed, or <see langword="null"/> when it didn't.</param>
    /// <returns>The asset.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="profile"/> states no platform, or when <paramref name="bytes"/> isn't
    /// <see cref="AssetHeader.Size"/> long.
    /// </exception>
    public static Asset Read(ReadOnlyMemory<byte> bytes, AssetHeader header, FormatProfile profile, out AssetDiagnostic? diagnostic)
    {
        ArgumentNullException.ThrowIfNull(header);
        ThrowIfNoPlatform(profile);
        if (bytes.Length != header.Size)
            throw new ArgumentException(
                $"The asset's header states {header.Size} bytes, but {bytes.Length} were given.", nameof(bytes));

        var diagnostics = new List<AssetDiagnostic>(1);
        // A copy no one else holds, so the asset may keep slices of it, as a view's assets do.
        byte[] data = bytes.ToArray();
        var asset = AssetReader.Parse(header, data, Range.All, profile, snapshot: true, diagnostics, out _);
        diagnostic = diagnostics.Count > 0 ? diagnostics[0] : null;
        return asset;
    }

    /// <summary>
    /// Writes <paramref name="asset"/>'s bytes.
    /// </summary>
    /// <param name="asset">The asset to write.</param>
    /// <param name="profile">The profile to write with, which must state a platform.</param>
    /// <returns>The asset's bytes, as a session's commit would write them.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="profile"/> states no platform.</exception>
    public static byte[] Write(Asset asset, FormatProfile profile)
    {
        ArgumentNullException.ThrowIfNull(asset);
        ThrowIfNoPlatform(profile);

        // As in a commit, a payload is its bytes; copied, since they may be a view's.
        if (AssetCodecs.VerbatimPayloadOf(asset) is { } payload)
            return payload.ToArray();

        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static void ThrowIfNoPlatform(FormatProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.Platform is null)
            throw new ArgumentException(
                $"Assets can't be read or written without a platform: this {nameof(FormatProfile)} states none.", nameof(profile));
    }
}
