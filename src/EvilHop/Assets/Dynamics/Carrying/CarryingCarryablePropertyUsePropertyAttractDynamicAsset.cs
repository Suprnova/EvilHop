using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="CarryingCarryablePropertyDynamicAsset"/> for a carryable that attracts.
/// </summary>
public sealed class CarryingCarryablePropertyUsePropertyAttractDynamicAsset()
    : CarryingCarryablePropertyDynamicAsset(DynamicKind.CarryingCarryablePropertyUsePropertyAttract, version: 1)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.CarryingCarryablePropertyUsePropertyAttract"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(CarryingCarryablePropertyUsePropertyAttractDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadProperty(asset, reader, profile);

    internal static void Write(CarryingCarryablePropertyUsePropertyAttractDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteProperty(asset, writer, profile);
}
