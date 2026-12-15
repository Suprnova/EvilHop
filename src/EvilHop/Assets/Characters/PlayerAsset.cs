using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// The single entry point for the player character, containing a starting
/// <see cref="LightKitId"/> and whatever <see cref="BaseAsset.Links"/> respond to player events.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/PLYR">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class PlayerAsset() : EntityAsset(AssetType.Player, baseType: 0x03)
{
    /// <summary>
    /// The <see cref="AssetType.LightKit"/> applied to the player. Not present in
    /// <see cref="GameVersion.N100F"/>.
    /// </summary>
    public AssetId LightKitId { get; set; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Player"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };

    internal static PlayerAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new PlayerAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;

        if (profile.Game is not GameVersion.N100F)
            reader.ReadAssetId(asset, static (o, v) => o.LightKitId = v);

        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(PlayerAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);

        if (profile.Game is not GameVersion.N100F)
            writer.Write(asset.LightKitId);

        writer.Write(asset.GetUnparsedTail());
    }
}
