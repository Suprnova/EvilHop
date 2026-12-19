using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an element of a menu or HUD, as the fields every such element has followed
/// by its kind's own.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the element.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class UIDynamicAsset(DynamicKind kind, short version)
    : DynamicAsset(kind, version), Physical.IUIDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.UIMotion"/> the element runs when it's selected, if any.</summary>
    public AssetId SelectedMotionId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.UIMotion"/> the element runs when it's unselected, if any.</summary>
    public AssetId UnselectedMotionId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the UI dynamic that up moves to from this one, if any.</summary>
    public AssetId AutoMenuUpId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the UI dynamic that down moves to from this one, if any.</summary>
    public AssetId AutoMenuDownId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the UI dynamic that left moves to from this one, if any.</summary>
    public AssetId AutoMenuLeftId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the UI dynamic that right moves to from this one, if any.</summary>
    public AssetId AutoMenuRightId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the asset the element's custom behavior uses, if any.</summary>
    /// <remarks>
    /// Which type of asset it names depends on the behavior <see cref="Physical.IUIDynamicAsset.Custom"/> selects: a
    /// <see cref="AssetType.Group"/>, a <see cref="AssetType.Texture"/>, a <see cref="AssetType.Counter"/> or another
    /// dynamic, among others.
    /// </remarks>
    public AssetId CustomWidgetId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IUIDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IUIDynamicAsset.Position { get => _position; set => _position = value; }

    private float _width;
    float Physical.IUIDynamicAsset.Width { get => _width; set => _width = value; }

    private float _height;
    float Physical.IUIDynamicAsset.Height { get => _height; set => _height = value; }

    private uint _uiFlags;
    uint Physical.IUIDynamicAsset.UIFlags { get => _uiFlags; set => _uiFlags = value; }

    private uint _color;
    uint Physical.IUIDynamicAsset.Color { get => _color; set => _color = value; }

    private byte _brightness;
    byte Physical.IUIDynamicAsset.Brightness { get => _brightness; set => _brightness = value; }

    private uint _custom;
    uint Physical.IUIDynamicAsset.Custom { get => _custom; set => _custom = value; }

    /// <summary>Reads the fields every UI element has, which start its kind's region.</summary>
    internal static void ReadUI(UIDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Width = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Height = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.UIFlags = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Color = v);
        reader.ReadAssetId(asset, static (o, v) => o.SelectedMotionId = v);
        reader.ReadAssetId(asset, static (o, v) => o.UnselectedMotionId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Brightness = v);
        reader.SkipPadding(3); // always zero
        reader.ReadAssetId(asset, static (o, v) => o.AutoMenuUpId = v);
        reader.ReadAssetId(asset, static (o, v) => o.AutoMenuDownId = v);
        reader.ReadAssetId(asset, static (o, v) => o.AutoMenuLeftId = v);
        reader.ReadAssetId(asset, static (o, v) => o.AutoMenuRightId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Custom = v);
        reader.ReadAssetId(asset, static (o, v) => o.CustomWidgetId = v);
    }

    /// <summary>Writes what <see cref="ReadUI"/> reads.</summary>
    internal static void WriteUI(UIDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Width);
        writer.Write(asset.Physical.Height);
        writer.Write(asset.Physical.UIFlags);
        writer.Write(asset.Physical.Color);
        writer.Write(asset.SelectedMotionId);
        writer.Write(asset.UnselectedMotionId);
        writer.Write(asset.Physical.Brightness);
        writer.Write((byte)0); // padding
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write(asset.AutoMenuUpId);
        writer.Write(asset.AutoMenuDownId);
        writer.Write(asset.AutoMenuLeftId);
        writer.Write(asset.AutoMenuRightId);
        writer.Write(asset.Physical.Custom);
        writer.Write(asset.CustomWidgetId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="UIDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IUIDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>x</c>, <c>y</c> and <c>z</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>width</c> in the game's source.</summary>
        float Width { get; set; }

        /// <summary>Unknown. Named <c>height</c> in the game's source.</summary>
        float Height { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint UIFlags { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        uint Color { get; set; }

        /// <summary>Unknown. Named <c>brightness</c> in the game's source.</summary>
        byte Brightness { get; set; }

        /// <summary>Unknown. Named <c>custom</c> in the game's source.</summary>
        uint Custom { get; set; }
    }
}
