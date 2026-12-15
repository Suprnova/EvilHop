using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that plays a <see cref="AssetType.Fly"/> camera flythrough.
/// </summary>
public sealed class FlythroughDynamicAsset() : DynamicAsset(DynamicKind.Flythrough, version: 1)
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Fly"/> asset this flythrough plays.
    /// </summary>
    public AssetId FlyId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Flythrough"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(FlythroughDynamicAsset asset, EndianReader reader, FormatProfile _) =>
        reader.ReadAssetId(asset, static (o, v) => o.FlyId = v);

    internal static void Write(FlythroughDynamicAsset asset, EndianWriter writer, FormatProfile _) =>
        writer.Write(asset.FlyId);
}
