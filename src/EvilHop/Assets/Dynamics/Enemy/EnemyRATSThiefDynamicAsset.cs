using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSDynamicAsset"/> of the <c>Enemy:RATS:Thief</c> kind.
/// </summary>
public sealed class EnemyRATSThiefDynamicAsset() : EnemyRATSDynamicAsset(DynamicKind.EnemyRATSThief, version: 4)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> the thief uses, if any.</summary>
    public AssetId MovePointId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the dynamic that attracts the thief, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId AttractorId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> of hiding circles the thief uses, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId HideCirclesGroupId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyRATSThief"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 4),
    };

    internal static void Read(EnemyRATSThiefDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEnemy(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttractorId = v);
        reader.ReadAssetId(asset, static (o, v) => o.HideCirclesGroupId = v);
    }

    internal static void Write(EnemyRATSThiefDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEnemy(asset, writer, profile);
        writer.Write(asset.MovePointId);
        writer.Write(asset.AttractorId);
        writer.Write(asset.HideCirclesGroupId);
    }
}
