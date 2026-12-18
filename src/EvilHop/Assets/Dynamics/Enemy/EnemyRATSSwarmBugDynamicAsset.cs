using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSSwarmDynamicAsset"/> of the <c>Enemy:RATS:Swarm:Bug</c> kind.
/// </summary>
public sealed class EnemyRATSSwarmBugDynamicAsset() : EnemyRATSSwarmDynamicAsset(DynamicKind.EnemyRATSSwarmBug, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyRATSSwarmBug"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EnemyRATSSwarmBugDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadSwarm(asset, reader, profile);

    internal static void Write(EnemyRATSSwarmBugDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteSwarm(asset, writer, profile);
}
