using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Copies the fields an <see cref="Asset"/> sources from its <see cref="AssetHeader"/> and
/// <see cref="AssetDebug"/> blocks rather than from its own slice of <see cref="StreamData.Data"/>.
/// </summary>
/// <remarks>
/// Every codec's read path starts here, generic or concrete, so this population is written once
/// rather than repeated per type.
/// </remarks>
internal static class AssetFields
{
    /// <summary>
    /// Populates <paramref name="asset"/>'s header-sourced fields from <paramref name="header"/>
    /// and <paramref name="debug"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="AssetDebug.Checksum"/> is the one field left out, because whether it is an
    /// override depends on what the asset's own data hashes to - which a codec, mid-read, doesn't
    /// know yet. <see cref="AssetSession"/> applies it once the asset is built.
    /// </remarks>
    /// <param name="asset">The <see cref="Asset"/> to populate.</param>
    /// <param name="header">The <see cref="AssetHeader"/> the asset was declared by.</param>
    /// <param name="debug">The <see cref="AssetDebug"/> child of <paramref name="header"/>.</param>
    public static void Populate(Asset asset, AssetHeader header, AssetDebug debug)
    {
        asset.Id = new AssetId(header.Id);
        asset.Type = header.Type;
        asset.Name = debug.Name;
        asset.FileName = debug.FileName;

        asset.Physical.Type = header.Type;
        asset.Physical.Flags = header.Flags;
        asset.Physical.Alignment = debug.Alignment;
    }

    /// <summary>
    /// Writes <paramref name="asset"/>'s header-sourced fields back onto a freshly built
    /// <paramref name="header"/> and <paramref name="debug"/>. The inverse of
    /// <see cref="Populate"/>, minus the fields commit derives from the laid-out result
    /// (<see cref="AssetHeader.Offset"/>, <see cref="AssetHeader.Size"/>, and
    /// <see cref="AssetHeader.Plus"/>).
    /// </summary>
    /// <param name="asset">The <see cref="Asset"/> to read from.</param>
    /// <param name="header">The <see cref="AssetHeader"/> to populate.</param>
    /// <param name="debug">The <see cref="AssetDebug"/> to populate.</param>
    /// <param name="game">The game the archive is built for, which with <paramref name="platform"/> decides
    /// the flags of an asset that was never given any.</param>
    /// <param name="platform">The console the archive is built for.</param>
    public static void Apply(Asset asset, AssetHeader header, AssetDebug debug, GameVersion game, Platform platform)
    {
        header.Id = asset.Id.Value;
        header.Type = asset.Physical.Type;
        header.Flags = asset.AssignedFlags ?? AssetDefaults.FlagsOf(header.Type, game, platform);

        debug.Alignment = asset.Physical.Alignment;
        debug.Checksum = asset.Physical.Checksum;
        debug.Name = asset.Name;
        debug.FileName = asset.FileName;
    }
}
