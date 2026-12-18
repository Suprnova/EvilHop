using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSDynamicAsset"/> of the <c>Enemy:RATS:LeftArm</c> kind.
/// </summary>
public sealed class EnemyRATSLeftArmDynamicAsset() : EnemyRATSDynamicAsset(DynamicKind.EnemyRATSLeftArm, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyRATSLeftArm"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EnemyRATSLeftArmDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadEnemy(asset, reader, profile);

    internal static void Write(EnemyRATSLeftArmDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteEnemy(asset, writer, profile);
}
