using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UIDynamicAsset"/> that shows a texture.
/// </summary>
public sealed class UIImageDynamicAsset() : UIDynamicAsset(DynamicKind.UIImage, version: 1), Physical.IUIImageDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> or <see cref="AssetType.StreamingTexture"/> the
    /// element shows, if any.
    /// </summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IUIImageDynamicAsset Physical => this;

    private Vector2 _uv1;
    Vector2 Physical.IUIImageDynamicAsset.UV1 { get => _uv1; set => _uv1 = value; }

    private Vector2 _uv2;
    Vector2 Physical.IUIImageDynamicAsset.UV2 { get => _uv2; set => _uv2 = value; }

    private Vector2 _uv3;
    Vector2 Physical.IUIImageDynamicAsset.UV3 { get => _uv3; set => _uv3 = value; }

    private Vector2 _uv4;
    Vector2 Physical.IUIImageDynamicAsset.UV4 { get => _uv4; set => _uv4 = value; }

    private float _rotation;
    float Physical.IUIImageDynamicAsset.Rotation { get => _rotation; set => _rotation = value; }

    private ushort _imageFlags;
    ushort Physical.IUIImageDynamicAsset.ImageFlags { get => _imageFlags; set => _imageFlags = value; }

    private byte _addressModeU;
    byte Physical.IUIImageDynamicAsset.AddressModeU { get => _addressModeU; set => _addressModeU = value; }

    private byte _addressModeV;
    byte Physical.IUIImageDynamicAsset.AddressModeV { get => _addressModeV; set => _addressModeV = value; }

    private Rgba _color1;
    Rgba Physical.IUIImageDynamicAsset.Color1 { get => _color1; set => _color1 = value; }

    private Rgba _color2;
    Rgba Physical.IUIImageDynamicAsset.Color2 { get => _color2; set => _color2 = value; }

    private Rgba _color3;
    Rgba Physical.IUIImageDynamicAsset.Color3 { get => _color3; set => _color3 = value; }

    private Rgba _color4;
    Rgba Physical.IUIImageDynamicAsset.Color4 { get => _color4; set => _color4 = value; }

    private byte _forceAlphaWrite;
    byte Physical.IUIImageDynamicAsset.ForceAlphaWrite { get => _forceAlphaWrite; set => _forceAlphaWrite = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.UIImage"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    /// <summary>Whether <paramref name="profile"/>'s images store <see cref="Physical.IUIImageDynamicAsset.ForceAlphaWrite"/>.</summary>
    private static bool HasForceAlphaWrite(FormatProfile profile) =>
        profile.Game != GameVersion.TSSM && profile.UIHasForceAlphaWrite;

    internal static void Read(UIImageDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadUI(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.UV1 = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.UV2 = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.UV3 = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.UV4 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Rotation = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.ImageFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AddressModeU = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AddressModeV = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color1 = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color2 = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color3 = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color4 = v);
        if (HasForceAlphaWrite(profile))
        {
            reader.ReadByte(asset, static (o, v) => o.Physical.ForceAlphaWrite = v);
            reader.SkipPadding(3); // always zero
        }
    }

    internal static void Write(UIImageDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteUI(asset, writer, profile);
        writer.Write(asset.TextureId);
        writer.Write(asset.Physical.UV1);
        writer.Write(asset.Physical.UV2);
        writer.Write(asset.Physical.UV3);
        writer.Write(asset.Physical.UV4);
        writer.Write(asset.Physical.Rotation);
        writer.Write(asset.Physical.ImageFlags);
        writer.Write(asset.Physical.AddressModeU);
        writer.Write(asset.Physical.AddressModeV);
        writer.WriteRgba32(asset.Physical.Color1);
        writer.WriteRgba32(asset.Physical.Color2);
        writer.WriteRgba32(asset.Physical.Color3);
        writer.WriteRgba32(asset.Physical.Color4);
        if (HasForceAlphaWrite(profile))
        {
            writer.Write(asset.Physical.ForceAlphaWrite);
            writer.Write((byte)0); // padding
            writer.Write((byte)0);
            writer.Write((byte)0);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="UIImageDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IUIImageDynamicAsset : IUIDynamicAsset
    {
        /// <summary>Unknown. Named <c>u1</c> and <c>v1</c> in the game's source.</summary>
        Vector2 UV1 { get; set; }

        /// <summary>Unknown. Named <c>u2</c> and <c>v2</c> in the game's source.</summary>
        Vector2 UV2 { get; set; }

        /// <summary>Unknown. Named <c>u3</c> and <c>v3</c> in the game's source.</summary>
        Vector2 UV3 { get; set; }

        /// <summary>Unknown. Named <c>u4</c> and <c>v4</c> in the game's source.</summary>
        Vector2 UV4 { get; set; }

        /// <summary>Unknown. Named <c>rotation</c> in the game's source.</summary>
        float Rotation { get; set; }

        /// <summary>Unknown. Named <c>iflags</c> in the game's source.</summary>
        ushort ImageFlags { get; set; }

        /// <summary>Unknown. Named <c>addressModeU</c> in the game's source.</summary>
        byte AddressModeU { get; set; }

        /// <summary>Unknown. Named <c>addressModeV</c> in the game's source.</summary>
        byte AddressModeV { get; set; }

        /// <summary>Unknown. Named <c>color1</c> in the game's source.</summary>
        Rgba Color1 { get; set; }

        /// <summary>Unknown. Named <c>color2</c> in the game's source.</summary>
        Rgba Color2 { get; set; }

        /// <summary>Unknown. Named <c>color3</c> in the game's source.</summary>
        Rgba Color3 { get; set; }

        /// <summary>Unknown. Named <c>color4</c> in the game's source.</summary>
        Rgba Color4 { get; set; }

        /// <summary>Unknown. Named <c>forceAlphaWrite</c> in the game's source.</summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.Incredibles"/>, <see cref="GameVersion.ROTU"/> and
        /// <see cref="GameVersion.Ratatouille"/>, and not in a build whose <see cref="FormatProfile.UIHasForceAlphaWrite"/> is
        /// <see langword="false"/>.
        /// </remarks>
        byte ForceAlphaWrite { get; set; }
    }
}
