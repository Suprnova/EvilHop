using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes an object a body of water, with the objects that draw its refraction and
/// reflection.
/// </summary>
public sealed class EffectWaterBodyDynamicAsset()
    : DynamicAsset(DynamicKind.EffectWaterBody, version: 1), Physical.IEffectWaterBodyDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SimpleObject"/> that is the water's surface.</summary>
    public AssetId BodyId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> or <see cref="AssetType.SimpleObject"/> drawn as
    /// the water's refraction, if any.
    /// </summary>
    public AssetId RefractionFacadeId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> or <see cref="AssetType.SimpleObject"/> drawn as
    /// the water's reflection, if any.
    /// </summary>
    public AssetId ReflectionFacadeId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectWaterBodyDynamicAsset Physical => this;

    private uint _waterFlags;
    uint Physical.IEffectWaterBodyDynamicAsset.WaterFlags { get => _waterFlags; set => _waterFlags = value; }

    private uint _motionType;
    uint Physical.IEffectWaterBodyDynamicAsset.MotionType { get => _motionType; set => _motionType = value; }

    private uint _lightDirection;
    uint Physical.IEffectWaterBodyDynamicAsset.LightDirection { get => _lightDirection; set => _lightDirection = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectWaterBody"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EffectWaterBodyDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.WaterFlags = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.MotionType = v);
        reader.ReadAssetId(asset, static (o, v) => o.BodyId = v);
        reader.ReadAssetId(asset, static (o, v) => o.RefractionFacadeId = v);
        reader.ReadAssetId(asset, static (o, v) => o.ReflectionFacadeId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LightDirection = v);
    }

    internal static void Write(EffectWaterBodyDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.WaterFlags);
        writer.Write(asset.Physical.MotionType);
        writer.Write(asset.BodyId);
        writer.Write(asset.RefractionFacadeId);
        writer.Write(asset.ReflectionFacadeId);
        writer.Write(asset.Physical.LightDirection);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectWaterBodyDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectWaterBodyDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint WaterFlags { get; set; }

        /// <summary>Unknown. Named <c>motion_type</c> in the game's source.</summary>
        uint MotionType { get; set; }

        /// <summary>Unknown. Named <c>light_dir</c> in the game's source.</summary>
        uint LightDirection { get; set; }
    }
}
