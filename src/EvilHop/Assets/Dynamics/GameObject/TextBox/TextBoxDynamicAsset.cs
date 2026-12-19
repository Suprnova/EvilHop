using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shows a box of text on screen.
/// </summary>
/// <remarks>
/// <see cref="GameVersion.BFBB"/> stores version 1; <see cref="GameVersion.TSSM"/> and
/// <see cref="GameVersion.Incredibles"/> version 3, which adds a vertical justification, a backdrop border and a text
/// shadow; and <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> version 4, which adds
/// <see cref="Physical.ITextBoxDynamicAsset.YAsBottom"/> and <see cref="Physical.ITextBoxDynamicAsset.AutoCenterOnScreen"/>.
/// A new instance is version 1: set <see cref="Physical.IDynamicAsset.Version"/> to the game's version for the others.
/// The body is laid out by <see cref="Physical.ITextBoxDynamicAsset.LayoutVersion"/>, which follows the version unless
/// the body read was another version's length.
/// </remarks>
public sealed partial class TextBoxDynamicAsset()
    : DynamicAsset(DynamicKind.TextBox, version: 1), Physical.ITextBoxDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Text"/> the box shows.</summary>
    public AssetId TextId { get; set; }

    /// <summary>What the box draws behind its text.</summary>
    public BackdropData Backdrop { get; set; } = new();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITextBoxDynamicAsset Physical => this;

    private short? _overriddenLayoutVersion;
    short Physical.ITextBoxDynamicAsset.LayoutVersion
    {
        get => _overriddenLayoutVersion ?? Physical.Version;
        // prevents equivalent layout assignments from being interpretted as an "override"
        set => _overriddenLayoutVersion = value == Physical.Version ? null : value;
    }

    private Vector2 _boundsPosition;
    Vector2 Physical.ITextBoxDynamicAsset.BoundsPosition { get => _boundsPosition; set => _boundsPosition = value; }

    private Vector2 _boundsSize;
    Vector2 Physical.ITextBoxDynamicAsset.BoundsSize { get => _boundsSize; set => _boundsSize = value; }

    private byte _yAsBottom;
    byte Physical.ITextBoxDynamicAsset.YAsBottom { get => _yAsBottom; set => _yAsBottom = value; }

    private byte _autoCenterOnScreen;
    byte Physical.ITextBoxDynamicAsset.AutoCenterOnScreen { get => _autoCenterOnScreen; set => _autoCenterOnScreen = value; }

    private uint _font;
    uint Physical.ITextBoxDynamicAsset.Font { get => _font; set => _font = value; }

    private Vector2 _size;
    Vector2 Physical.ITextBoxDynamicAsset.Size { get => _size; set => _size = value; }

    private Vector2 _space;
    Vector2 Physical.ITextBoxDynamicAsset.Space { get => _space; set => _space = value; }

    private Rgba _color;
    Rgba Physical.ITextBoxDynamicAsset.Color { get => _color; set => _color = value; }

    private float _insetLeft;
    float Physical.ITextBoxDynamicAsset.InsetLeft { get => _insetLeft; set => _insetLeft = value; }

    private float _insetTop;
    float Physical.ITextBoxDynamicAsset.InsetTop { get => _insetTop; set => _insetTop = value; }

    private float _insetRight;
    float Physical.ITextBoxDynamicAsset.InsetRight { get => _insetRight; set => _insetRight = value; }

    private float _insetBottom;
    float Physical.ITextBoxDynamicAsset.InsetBottom { get => _insetBottom; set => _insetBottom = value; }

    private uint _xJustify;
    uint Physical.ITextBoxDynamicAsset.XJustify { get => _xJustify; set => _xJustify = value; }

    private uint _yJustify;
    uint Physical.ITextBoxDynamicAsset.YJustify { get => _yJustify; set => _yJustify = value; }

    private uint _expand;
    uint Physical.ITextBoxDynamicAsset.Expand { get => _expand; set => _expand = value; }

    private float _maxHeight;
    float Physical.ITextBoxDynamicAsset.MaxHeight { get => _maxHeight; set => _maxHeight = value; }

    private Rgba _shadowColor;
    Rgba Physical.ITextBoxDynamicAsset.ShadowColor { get => _shadowColor; set => _shadowColor = value; }

    private Vector2 _shadowOffset;
    Vector2 Physical.ITextBoxDynamicAsset.ShadowOffset { get => _shadowOffset; set => _shadowOffset = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.TextBox"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 3),
        (GameVersion.Incredibles, 3),
        (GameVersion.ROTU, 4),
        (GameVersion.Ratatouille, 4),
    };

    /// <summary>The size, in bytes, of a body in <paramref name="layout"/>'s layout.</summary>
    private static int SizeOf(short layout) => layout switch { >= 4 => 120, 3 => 116, _ => 84 };

    /// <summary>The layout whose body is <paramref name="size"/> bytes, if any is.</summary>
    private static short? LayoutOfSize(int size) => size switch { 84 => 1, 116 => 3, 120 => 4, _ => null };

    internal static void Read(TextBoxDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        // a community-made TSSM archive stores version 1's body under version 3, so a body that is another
        // layout's size is read in that layout
        int bodySize = (int)(reader.BaseStream.Length - reader.BaseStream.Position) - Link.SizeOf(profile) * asset.Physical.LinkCount;
        short version = asset.Physical.Version;
        if (bodySize != SizeOf(version) && LayoutOfSize(bodySize) is { } fitted)
            version = fitted;
        asset.Physical.LayoutVersion = version;
        reader.ReadAssetId(asset, static (o, v) => o.TextId = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.BoundsPosition = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.BoundsSize = v);
        if (version >= 4)
        {
            reader.ReadByte(asset, static (o, v) => o.Physical.YAsBottom = v);
            reader.ReadByte(asset, static (o, v) => o.Physical.AutoCenterOnScreen = v);
            reader.SkipPadding(2); // always zero
        }
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Font = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.Size = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.Space = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InsetLeft = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InsetTop = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InsetRight = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.InsetBottom = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.XJustify = v);
        if (version >= 3)
            reader.ReadUInt32(asset, static (o, v) => o.Physical.YJustify = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Expand = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxHeight = v);
        using (reader.Field(nameof(asset.Backdrop))) asset.Backdrop = BackdropData.Read(reader, profile, version);
        if (version >= 3)
        {
            reader.ReadRgba32(asset, static (o, v) => o.Physical.ShadowColor = v);
            reader.ReadVector2(asset, static (o, v) => o.Physical.ShadowOffset = v);
        }
    }

    internal static void Write(TextBoxDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        short version = asset.Physical.LayoutVersion;
        writer.Write(asset.TextId);
        writer.Write(asset.Physical.BoundsPosition);
        writer.Write(asset.Physical.BoundsSize);
        if (version >= 4)
        {
            writer.Write(asset.Physical.YAsBottom);
            writer.Write(asset.Physical.AutoCenterOnScreen);
            writer.WriteZeros(2); // padding
        }
        writer.Write(asset.Physical.Font);
        writer.Write(asset.Physical.Size);
        writer.Write(asset.Physical.Space);
        writer.WriteRgba32(asset.Physical.Color);
        writer.Write(asset.Physical.InsetLeft);
        writer.Write(asset.Physical.InsetTop);
        writer.Write(asset.Physical.InsetRight);
        writer.Write(asset.Physical.InsetBottom);
        writer.Write(asset.Physical.XJustify);
        if (version >= 3)
            writer.Write(asset.Physical.YJustify);
        writer.Write(asset.Physical.Expand);
        writer.Write(asset.Physical.MaxHeight);
        BackdropData.Write(asset.Backdrop, writer, profile, version);
        if (version >= 3)
        {
            writer.WriteRgba32(asset.Physical.ShadowColor);
            writer.Write(asset.Physical.ShadowOffset);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TextBoxDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ITextBoxDynamicAsset : IDynamicAsset
    {
        /// <summary>The version whose layout the body is stored in.</summary>
        /// <remarks>
        /// Defaults to <see cref="IDynamicAsset.Version"/>, as every shipped text box has it. A body read at another
        /// version's length is read, and written back, in that version's layout: a community-made
        /// <see cref="GameVersion.TSSM"/> archive stores version 1's 84 bytes under version 3.
        /// </remarks>
        short LayoutVersion { get; set; }

        /// <summary>Unknown. Named <c>bounds.x</c> and <c>bounds.y</c> in the game's source.</summary>
        Vector2 BoundsPosition { get; set; }

        /// <summary>Unknown. Named <c>bounds.w</c> and <c>bounds.h</c> in the game's source.</summary>
        Vector2 BoundsSize { get; set; }

        /// <summary>Unknown. Named <c>yAsBottom</c> in the game's source.</summary>
        /// <remarks>Only present in version 4, which <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store.</remarks>
        byte YAsBottom { get; set; }

        /// <summary>Unknown. Named <c>autoCenterOnScreen</c> in the game's source.</summary>
        /// <remarks>Only present in version 4, which <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store.</remarks>
        byte AutoCenterOnScreen { get; set; }

        /// <summary>Unknown. Named <c>font</c> in the game's source.</summary>
        uint Font { get; set; }

        /// <summary>Unknown. Named <c>size.width</c> and <c>size.height</c> in the game's source.</summary>
        Vector2 Size { get; set; }

        /// <summary>Unknown. Named <c>space.x</c> and <c>space.y</c> in the game's source.</summary>
        Vector2 Space { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>inset.left</c> in the game's source.</summary>
        float InsetLeft { get; set; }

        /// <summary>Unknown. Named <c>inset.top</c> in the game's source.</summary>
        float InsetTop { get; set; }

        /// <summary>Unknown. Named <c>inset.right</c> in the game's source.</summary>
        float InsetRight { get; set; }

        /// <summary>Unknown. Named <c>inset.bottom</c> in the game's source.</summary>
        float InsetBottom { get; set; }

        /// <summary>Unknown. Named <c>xjustify</c> in the game's source.</summary>
        uint XJustify { get; set; }

        /// <summary>Unknown. Named <c>yjustify</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        uint YJustify { get; set; }

        /// <summary>Unknown. Named <c>expand</c> in the game's source.</summary>
        uint Expand { get; set; }

        /// <summary>Unknown. Named <c>max_height</c> in the game's source.</summary>
        float MaxHeight { get; set; }

        /// <summary>Unknown. Named <c>shadowColor</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        Rgba ShadowColor { get; set; }

        /// <summary>Unknown. Named <c>shadowOffsetX</c> and <c>shadowOffsetY</c> in the game's source.</summary>
        /// <remarks>Only present from version 3, which <see cref="GameVersion.TSSM"/> and <see cref="GameVersion.Incredibles"/> store.</remarks>
        Vector2 ShadowOffset { get; set; }
    }
}
