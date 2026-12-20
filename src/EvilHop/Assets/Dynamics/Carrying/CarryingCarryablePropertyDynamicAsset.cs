using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets how a <see cref="CarryingCarryableObjectDynamicAsset"/> is used, as the
/// fields every carryable property has followed by its kind's own.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the property.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class CarryingCarryablePropertyDynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), Physical.ICarryingCarryablePropertyDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICarryingCarryablePropertyDynamicAsset Physical => this;

    private AssetId _shrapnelId;
    AssetId Physical.ICarryingCarryablePropertyDynamicAsset.ShrapnelId { get => _shrapnelId; set => _shrapnelId = value; }

    private uint _animCode;
    uint Physical.ICarryingCarryablePropertyDynamicAsset.AnimCode { get => _animCode; set => _animCode = value; }

    private byte _destroyDrop;
    byte Physical.ICarryingCarryablePropertyDynamicAsset.DestroyDrop { get => _destroyDrop; set => _destroyDrop = value; }

    /// <summary>Reads the fields every carryable property has, which start its kind's region.</summary>
    internal static void ReadProperty(CarryingCarryablePropertyDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ShrapnelId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.AnimCode = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.DestroyDrop = v);
        reader.SkipPadding(3); // always zero
    }

    /// <summary>Writes what <see cref="ReadProperty"/> reads.</summary>
    internal static void WriteProperty(CarryingCarryablePropertyDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.ShrapnelId);
        writer.Write(asset.Physical.AnimCode);
        writer.Write(asset.Physical.DestroyDrop);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CarryingCarryablePropertyDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICarryingCarryablePropertyDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>shrapnelID</c> in the game's source.</summary>
        AssetId ShrapnelId { get; set; }

        /// <summary>Unknown. Named <c>animCode</c> in the game's source.</summary>
        uint AnimCode { get; set; }

        /// <summary>Unknown. Named <c>flags.destroyDrop</c> in the game's source.</summary>
        byte DestroyDrop { get; set; }
    }
}
