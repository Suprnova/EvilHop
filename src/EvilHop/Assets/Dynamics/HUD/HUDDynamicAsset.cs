using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an element of the HUD, as the fields every such element has followed by
/// its kind's own.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the element.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class HUDDynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), Physical.IHUDDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.IHUDDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _size;
    Vector3 Physical.IHUDDynamicAsset.Size { get => _size; set => _size = value; }

    /// <summary>Reads the fields every HUD element has, which start its kind's region.</summary>
    internal static void ReadHUD(HUDDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Size = v);
    }

    /// <summary>Writes what <see cref="ReadHUD"/> reads.</summary>
    internal static void WriteHUD(HUDDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Size);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>size</c> in the game's source.</summary>
        Vector3 Size { get; set; }
    }
}
