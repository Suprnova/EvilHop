using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UIDynamicAsset"/> that shows a text.
/// </summary>
public class UITextDynamicAsset : UIDynamicAsset, Physical.IUITextDynamicAsset
{
    /// <summary>Creates a <c>ui:text</c> element.</summary>
    public UITextDynamicAsset() : this(DynamicKind.UIText, version: 2) { }

    /// <summary>Creates an element of a kind that extends a text's fields with its own.</summary>
    /// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the element.</param>
    /// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
    private protected UITextDynamicAsset(DynamicKind kind, short version) : base(kind, version) { }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Text"/> the element shows, if any.</summary>
    public AssetId TextId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IUITextDynamicAsset Physical => this;

    private byte _font;
    byte Physical.IUITextDynamicAsset.Font { get => _font; set => _font = value; }

    private byte _fontSizeW;
    byte Physical.IUITextDynamicAsset.FontSizeW { get => _fontSizeW; set => _fontSizeW = value; }

    private byte _fontSizeH;
    byte Physical.IUITextDynamicAsset.FontSizeH { get => _fontSizeH; set => _fontSizeH = value; }

    private byte _fontSpacingX;
    byte Physical.IUITextDynamicAsset.FontSpacingX { get => _fontSpacingX; set => _fontSpacingX = value; }

    private byte _fontSpacingY;
    byte Physical.IUITextDynamicAsset.FontSpacingY { get => _fontSpacingY; set => _fontSpacingY = value; }

    private byte _textBoxInsetTop;
    byte Physical.IUITextDynamicAsset.TextBoxInsetTop { get => _textBoxInsetTop; set => _textBoxInsetTop = value; }

    private byte _textBoxInsetLeft;
    byte Physical.IUITextDynamicAsset.TextBoxInsetLeft { get => _textBoxInsetLeft; set => _textBoxInsetLeft = value; }

    private byte _textBoxInsetRight;
    byte Physical.IUITextDynamicAsset.TextBoxInsetRight { get => _textBoxInsetRight; set => _textBoxInsetRight = value; }

    private byte _textBoxInsetBottom;
    byte Physical.IUITextDynamicAsset.TextBoxInsetBottom { get => _textBoxInsetBottom; set => _textBoxInsetBottom = value; }

    private byte _justifyX;
    byte Physical.IUITextDynamicAsset.JustifyX { get => _justifyX; set => _justifyX = value; }

    private byte _justifyY;
    byte Physical.IUITextDynamicAsset.JustifyY { get => _justifyY; set => _justifyY = value; }

    private byte _textFlags;
    byte Physical.IUITextDynamicAsset.TextFlags { get => _textFlags; set => _textFlags = value; }

    private Rgba _shadowColor;
    Rgba Physical.IUITextDynamicAsset.ShadowColor { get => _shadowColor; set => _shadowColor = value; }

    private Vector2 _shadowOffset;
    Vector2 Physical.IUITextDynamicAsset.ShadowOffset { get => _shadowOffset; set => _shadowOffset = value; }

    private Vector2 _textScale;
    Vector2 Physical.IUITextDynamicAsset.TextScale { get => _textScale; set => _textScale = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.UIText"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
        (GameVersion.Incredibles, 2),
        (GameVersion.ROTU, 2),
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(UITextDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadUI(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.TextId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Font = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FontSizeW = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FontSizeH = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FontSpacingX = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FontSpacingY = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TextBoxInsetTop = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TextBoxInsetLeft = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TextBoxInsetRight = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TextBoxInsetBottom = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.JustifyX = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.JustifyY = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TextFlags = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.ShadowColor = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.ShadowOffset = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.TextScale = v);
    }

    internal static void Write(UITextDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteUI(asset, writer, profile);
        writer.Write(asset.TextId);
        writer.Write(asset.Physical.Font);
        writer.Write(asset.Physical.FontSizeW);
        writer.Write(asset.Physical.FontSizeH);
        writer.Write(asset.Physical.FontSpacingX);
        writer.Write(asset.Physical.FontSpacingY);
        writer.Write(asset.Physical.TextBoxInsetTop);
        writer.Write(asset.Physical.TextBoxInsetLeft);
        writer.Write(asset.Physical.TextBoxInsetRight);
        writer.Write(asset.Physical.TextBoxInsetBottom);
        writer.Write(asset.Physical.JustifyX);
        writer.Write(asset.Physical.JustifyY);
        writer.Write(asset.Physical.TextFlags);
        writer.WriteRgba32(asset.Physical.ShadowColor);
        writer.Write(asset.Physical.ShadowOffset);
        writer.Write(asset.Physical.TextScale);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="UITextDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IUITextDynamicAsset : IUIDynamicAsset
    {
        /// <summary>Unknown. Named <c>font</c> in the game's source.</summary>
        byte Font { get; set; }

        /// <summary>Unknown. Named <c>fontSizeW</c> in the game's source.</summary>
        byte FontSizeW { get; set; }

        /// <summary>Unknown. Named <c>fontSizeH</c> in the game's source.</summary>
        byte FontSizeH { get; set; }

        /// <summary>Unknown. Named <c>fontSpacingX</c> in the game's source.</summary>
        byte FontSpacingX { get; set; }

        /// <summary>Unknown. Named <c>fontSpacingY</c> in the game's source.</summary>
        byte FontSpacingY { get; set; }

        /// <summary>Unknown. Named <c>textBoxInsetTop</c> in the game's source.</summary>
        byte TextBoxInsetTop { get; set; }

        /// <summary>Unknown. Named <c>textBoxInsetLeft</c> in the game's source.</summary>
        byte TextBoxInsetLeft { get; set; }

        /// <summary>Unknown. Named <c>textBoxInsetRight</c> in the game's source.</summary>
        byte TextBoxInsetRight { get; set; }

        /// <summary>Unknown. Named <c>textBoxInsetBottom</c> in the game's source.</summary>
        byte TextBoxInsetBottom { get; set; }

        /// <summary>Unknown. Named <c>justifyX</c> in the game's source.</summary>
        byte JustifyX { get; set; }

        /// <summary>Unknown. Named <c>justifyY</c> in the game's source.</summary>
        byte JustifyY { get; set; }

        /// <summary>Unknown. Named <c>textFlags</c> in the game's source.</summary>
        byte TextFlags { get; set; }

        /// <summary>Unknown. Named <c>shadowColor</c> in the game's source.</summary>
        Rgba ShadowColor { get; set; }

        /// <summary>Unknown. Named <c>shadowOffsetX</c> and <c>shadowOffsetY</c> in the game's source.</summary>
        Vector2 ShadowOffset { get; set; }

        /// <summary>Unknown. Named <c>textScaleX</c> and <c>textScaleY</c> in the game's source.</summary>
        Vector2 TextScale { get; set; }
    }
}
