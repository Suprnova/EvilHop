using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="CarryingCarryablePropertyDynamicAsset"/> for a carryable used in a generic way.
/// </summary>
public sealed class CarryingCarryablePropertyGenericUsePropertyDynamicAsset()
    : CarryingCarryablePropertyDynamicAsset(DynamicKind.CarryingCarryablePropertyGenericUseProperty, version: 1),
        Physical.ICarryingCarryablePropertyGenericUsePropertyDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICarryingCarryablePropertyGenericUsePropertyDynamicAsset Physical => this;

    private uint _useAnimCode;
    uint Physical.ICarryingCarryablePropertyGenericUsePropertyDynamicAsset.UseAnimCode { get => _useAnimCode; set => _useAnimCode = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CarryingCarryablePropertyGenericUseProperty"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(CarryingCarryablePropertyGenericUsePropertyDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadProperty(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.UseAnimCode = v);
    }

    internal static void Write(CarryingCarryablePropertyGenericUsePropertyDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteProperty(asset, writer, profile);
        writer.Write(asset.Physical.UseAnimCode);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CarryingCarryablePropertyGenericUsePropertyDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface ICarryingCarryablePropertyGenericUsePropertyDynamicAsset : ICarryingCarryablePropertyDynamicAsset
    {
        /// <summary>Unknown. Named <c>useAnimCode</c> in the game's source.</summary>
        uint UseAnimCode { get; set; }
    }
}
