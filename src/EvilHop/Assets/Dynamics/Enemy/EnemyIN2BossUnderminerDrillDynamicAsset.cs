using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyIN2DynamicAsset"/> of the <c>Enemy:IN2:BossUnderminerDrill</c> kind.
/// </summary>
public sealed class EnemyIN2BossUnderminerDrillDynamicAsset() : EnemyIN2DynamicAsset(DynamicKind.EnemyIN2BossUnderminerDrill, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyIN2BossUnderminerDrill"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EnemyIN2BossUnderminerDrillDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadEnemy(asset, reader, profile);

    internal static void Write(EnemyIN2BossUnderminerDrillDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteEnemy(asset, writer, profile);
}
