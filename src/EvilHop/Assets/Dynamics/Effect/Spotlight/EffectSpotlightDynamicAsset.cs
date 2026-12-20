using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shines a spotlight from the entity it's attached to at its target.
/// </summary>
public sealed partial class EffectSpotlightDynamicAsset()
    : DynamicAsset(DynamicKind.EffectSpotlight, version: 2), Physical.IEffectSpotlightDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the entity the spotlight is attached to.</summary>
    public AssetId AttachToId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity, or <see cref="AssetType.Player"/>, the spotlight aims at.</summary>
    public AssetId TargetId { get; set; }

    /// <summary>The flare drawn at the spotlight's source.</summary>
    public FlareData Flare { get; set; } = new();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectSpotlightDynamicAsset Physical => this;

    private uint _spotlightFlags;
    uint Physical.IEffectSpotlightDynamicAsset.SpotlightFlags { get => _spotlightFlags; set => _spotlightFlags = value; }

    private byte _attachBone;
    byte Physical.IEffectSpotlightDynamicAsset.AttachBone { get => _attachBone; set => _attachBone = value; }

    private byte _targetBone;
    byte Physical.IEffectSpotlightDynamicAsset.TargetBone { get => _targetBone; set => _targetBone = value; }

    private float _radius;
    float Physical.IEffectSpotlightDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private float _viewAngle;
    float Physical.IEffectSpotlightDynamicAsset.ViewAngle { get => _viewAngle; set => _viewAngle = value; }

    private float _maxDist;
    float Physical.IEffectSpotlightDynamicAsset.MaxDist { get => _maxDist; set => _maxDist = value; }

    private Rgba _lightColor;
    Rgba Physical.IEffectSpotlightDynamicAsset.LightColor { get => _lightColor; set => _lightColor = value; }

    private Rgba _auraColor;
    Rgba Physical.IEffectSpotlightDynamicAsset.AuraColor { get => _auraColor; set => _auraColor = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectSpotlight"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
        (GameVersion.Incredibles, 2),
        (GameVersion.ROTU, 2),
    };

    internal static void Read(EffectSpotlightDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SpotlightFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachToId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AttachBone = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TargetBone = v);
        reader.SkipPadding(2); // always zero
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ViewAngle = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxDist = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.LightColor = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.AuraColor = v);
        asset.Flare = reader.Field(nameof(asset.Flare), profile, static (r, p) => FlareData.Read(r, p));
    }

    internal static void Write(EffectSpotlightDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.SpotlightFlags);
        writer.Write(asset.AttachToId);
        writer.Write(asset.TargetId);
        writer.Write(asset.Physical.AttachBone);
        writer.Write(asset.Physical.TargetBone);
        writer.WriteZeros(2); // padding
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.ViewAngle);
        writer.Write(asset.Physical.MaxDist);
        writer.WriteRgba32(asset.Physical.LightColor);
        writer.WriteRgba32(asset.Physical.AuraColor);
        FlareData.Write(asset.Flare, writer, profile);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectSpotlightDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectSpotlightDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint SpotlightFlags { get; set; }

        /// <summary>Unknown. Named <c>attach_bone</c> in the game's source.</summary>
        byte AttachBone { get; set; }

        /// <summary>Unknown. Named <c>target_bone</c> in the game's source.</summary>
        byte TargetBone { get; set; }

        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>view_angle</c> in the game's source.</summary>
        float ViewAngle { get; set; }

        /// <summary>Unknown. Named <c>max_dist</c> in the game's source.</summary>
        float MaxDist { get; set; }

        /// <summary>Unknown. Named <c>light.color</c> in the game's source.</summary>
        Rgba LightColor { get; set; }

        /// <summary>Unknown. Named <c>aura.color</c> in the game's source.</summary>
        Rgba AuraColor { get; set; }
    }
}
