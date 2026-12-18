using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSDynamicAsset"/> of the <c>Enemy:RATS:Waiter</c> kind.
/// </summary>
public sealed class EnemyRATSWaiterDynamicAsset() : EnemyRATSDynamicAsset(DynamicKind.EnemyRATSWaiter, version: 2)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> the waiter uses, if any.</summary>
    public AssetId MovePointId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyRATSWaiter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(EnemyRATSWaiterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEnemy(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
    }

    internal static void Write(EnemyRATSWaiterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEnemy(asset, writer, profile);
        writer.Write(asset.MovePointId);
    }
}
