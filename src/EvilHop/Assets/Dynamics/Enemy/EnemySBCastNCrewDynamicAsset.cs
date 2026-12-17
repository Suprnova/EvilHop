using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for an enemy that is part of a boss fight (the Frogfish's
/// tongue spinner, and the SpongeBob of the Dennis fight).
/// </summary>
public sealed class EnemySBCastNCrewDynamicAsset() : EnemySBDynamicAsset(DynamicKind.EnemySBCastNCrew, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBCastNCrew"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
    };

    internal static void Read(EnemySBCastNCrewDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadEntity(asset, reader, profile);

    internal static void Write(EnemySBCastNCrewDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteEntity(asset, writer, profile);
}
