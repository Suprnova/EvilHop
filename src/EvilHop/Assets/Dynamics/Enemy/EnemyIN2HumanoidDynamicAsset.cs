using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyIN2DynamicAsset"/> of the <c>Enemy:IN2:Humanoid</c> kind.
/// </summary>
public sealed class EnemyIN2HumanoidDynamicAsset() : EnemyIN2DynamicAsset(DynamicKind.EnemyIN2Humanoid, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyIN2Humanoid"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EnemyIN2HumanoidDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadEnemy(asset, reader, profile);

    internal static void Write(EnemyIN2HumanoidDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteEnemy(asset, writer, profile);
}
