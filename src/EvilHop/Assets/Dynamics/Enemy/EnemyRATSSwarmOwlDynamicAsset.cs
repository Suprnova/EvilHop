using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSSwarmDynamicAsset"/> of the <c>Enemy:RATS:Swarm:Owl</c> kind.
/// </summary>
public sealed class EnemyRATSSwarmOwlDynamicAsset() : EnemyRATSSwarmDynamicAsset(DynamicKind.EnemyRATSSwarmOwl, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyRATSSwarmOwl"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EnemyRATSSwarmOwlDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadSwarm(asset, reader, profile);

    internal static void Write(EnemyRATSSwarmOwlDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteSwarm(asset, writer, profile);
}
