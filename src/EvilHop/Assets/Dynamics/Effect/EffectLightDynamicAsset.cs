using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a light.
/// </summary>
public sealed class EffectLightDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLight, version: 2), Physical.IEffectLightDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the dynamic that animates the light, if any.</summary>
    public AssetId LightEffectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity the light is attached to, if any.</summary>
    public AssetId AttachId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the light card's <see cref="AssetType.Model"/>, if any.</summary>
    public AssetId LightCardId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLightDynamicAsset Physical => this;

    private LightKind _lightType;
    LightKind Physical.IEffectLightDynamicAsset.LightType { get => _lightType; set => _lightType = value; }

    private float _lightEffectSpeed;
    float Physical.IEffectLightDynamicAsset.LightEffectSpeed { get => _lightEffectSpeed; set => _lightEffectSpeed = value; }

    private uint _lightFlags;
    uint Physical.IEffectLightDynamicAsset.LightFlags { get => _lightFlags; set => _lightFlags = value; }

    private Rgba _lightColor;
    Rgba Physical.IEffectLightDynamicAsset.LightColor { get => _lightColor; set => _lightColor = value; }

    private Vector3 _center;
    Vector3 Physical.IEffectLightDynamicAsset.Center { get => _center; set => _center = value; }

    private float _radius;
    float Physical.IEffectLightDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private float _lightCardScale;
    float Physical.IEffectLightDynamicAsset.LightCardScale { get => _lightCardScale; set => _lightCardScale = value; }

    /// <summary>
    /// The kinds of light a <see cref="EffectLightDynamicAsset"/> can be.
    /// </summary>
    public enum LightKind : uint
    {
        /// <summary>An ambient light.</summary>
        Ambient = 0,

        /// <summary>A spotlight.</summary>
        Spotlight = 1,

        /// <summary>A directional light.</summary>
        Directional = 2,

        /// <summary>A point light.</summary>
        Point = 3,
    }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLight"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 2),
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(EffectLightDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (EffectLightDynamicAsset o, LightKind v) => o.Physical.LightType = v);
        reader.ReadAssetId(asset, static (o, v) => o.LightEffectId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LightEffectSpeed = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LightFlags = v);
        reader.ReadRgba(asset, static (o, v) => o.Physical.LightColor = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Center = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachId = v);
        reader.ReadAssetId(asset, static (o, v) => o.LightCardId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LightCardScale = v);
    }

    internal static void Write(EffectLightDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write((uint)asset.Physical.LightType);
        writer.Write(asset.LightEffectId);
        writer.Write(asset.Physical.LightEffectSpeed);
        writer.Write(asset.Physical.LightFlags);
        writer.Write(asset.Physical.LightColor);
        writer.Write(asset.Physical.Center);
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.AttachId);
        writer.Write(asset.LightCardId);
        writer.Write(asset.Physical.LightCardScale);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLightDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLightDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>lightType</c> in the game's source.</summary>
        EffectLightDynamicAsset.LightKind LightType { get; set; }

        /// <summary>Unknown. Named <c>lightEffectSpeed</c> in the game's source.</summary>
        float LightEffectSpeed { get; set; }

        /// <summary>Unknown. Named <c>lightFlags</c> in the game's source.</summary>
        uint LightFlags { get; set; }

        /// <summary>Unknown. Named <c>lightColor</c> in the game's source.</summary>
        Rgba LightColor { get; set; }

        /// <summary>Unknown. Named <c>lightSphere.center</c> in the game's source.</summary>
        Vector3 Center { get; set; }

        /// <summary>Unknown. Named <c>lightSphere.r</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>lightCardScale</c> in the game's source.</summary>
        float LightCardScale { get; set; }
    }
}
