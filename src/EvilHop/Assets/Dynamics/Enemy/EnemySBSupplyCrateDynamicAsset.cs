using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for a supply crate, balloon box, supply computer, thunder
/// barrel, or steel safe.
/// </summary>
public sealed class EnemySBSupplyCrateDynamicAsset() : EnemySBDynamicAsset(DynamicKind.EnemySBSupplyCrate, version: 2)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> the crate uses, if any.</summary>
    /// TODO: find what the crate does with it.
    public AssetId MovePointId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBSupplyCrate"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
    };

    internal static void Read(EnemySBSupplyCrateDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
    }

    internal static void Write(EnemySBSupplyCrateDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.MovePointId);
    }
}
