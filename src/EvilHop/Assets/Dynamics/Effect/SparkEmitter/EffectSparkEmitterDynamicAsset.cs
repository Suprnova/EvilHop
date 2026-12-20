using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that emits sparks, optionally from an entity it's attached to.
/// </summary>
public sealed partial class EffectSparkEmitterDynamicAsset()
    : DynamicAsset(DynamicKind.EffectSparkEmitter, version: 6), Physical.IEffectSparkEmitterDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the entity the emitter is attached to, if any, usually a
    /// <see cref="AssetType.Platform"/> or <see cref="AssetType.SimpleObject"/>.
    /// </summary>
    public AssetId AttachToId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the sparks play, if any.</summary>
    public AssetId SoundId { get; set; }

    /// <summary>The glint drawn with the sparks (<c>glint</c> in the game's source).</summary>
    public GlintData Glint { get; set; } = new();

    /// <summary>The light the sparks cast (<c>light</c> in the game's source).</summary>
    public LightData Light { get; set; } = new();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectSparkEmitterDynamicAsset Physical => this;

    private float _updateDistance;
    float Physical.IEffectSparkEmitterDynamicAsset.UpdateDistance { get => _updateDistance; set => _updateDistance = value; }

    private AssetId _textureId;
    AssetId Physical.IEffectSparkEmitterDynamicAsset.TextureId { get => _textureId; set => _textureId = value; }

    private uint _emitterFlags;
    uint Physical.IEffectSparkEmitterDynamicAsset.EmitterFlags { get => _emitterFlags; set => _emitterFlags = value; }

    private Vector3 _position;
    Vector3 Physical.IEffectSparkEmitterDynamicAsset.Position { get => _position; set => _position = value; }

    private int _sparkCount;
    int Physical.IEffectSparkEmitterDynamicAsset.SparkCount { get => _sparkCount; set => _sparkCount = value; }

    private float _period;
    float Physical.IEffectSparkEmitterDynamicAsset.Period { get => _period; set => _period = value; }

    private float _periodRand;
    float Physical.IEffectSparkEmitterDynamicAsset.PeriodRand { get => _periodRand; set => _periodRand = value; }

    private float _lifetimeMin;
    float Physical.IEffectSparkEmitterDynamicAsset.LifetimeMin { get => _lifetimeMin; set => _lifetimeMin = value; }

    private float _lifetimeRand;
    float Physical.IEffectSparkEmitterDynamicAsset.LifetimeRand { get => _lifetimeRand; set => _lifetimeRand = value; }

    private float _yaw;
    float Physical.IEffectSparkEmitterDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.IEffectSparkEmitterDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _directionVary;
    float Physical.IEffectSparkEmitterDynamicAsset.DirectionVary { get => _directionVary; set => _directionVary = value; }

    private float _velocityMin;
    float Physical.IEffectSparkEmitterDynamicAsset.VelocityMin { get => _velocityMin; set => _velocityMin = value; }

    private float _velocityRand;
    float Physical.IEffectSparkEmitterDynamicAsset.VelocityRand { get => _velocityRand; set => _velocityRand = value; }

    private float _gravity;
    float Physical.IEffectSparkEmitterDynamicAsset.Gravity { get => _gravity; set => _gravity = value; }

    private float _sizeMin;
    float Physical.IEffectSparkEmitterDynamicAsset.SizeMin { get => _sizeMin; set => _sizeMin = value; }

    private float _sizeRand;
    float Physical.IEffectSparkEmitterDynamicAsset.SizeRand { get => _sizeRand; set => _sizeRand = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectSparkEmitter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 6),
        (GameVersion.Ratatouille, 6),
    };

    internal static void Read(EffectSparkEmitterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.UpdateDistance = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.TextureId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.EmitterFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachToId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.SparkCount = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Period = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.PeriodRand = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LifetimeMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LifetimeRand = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DirectionVary = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityRand = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Gravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SizeMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SizeRand = v);
        asset.Glint = reader.Field(nameof(asset.Glint), profile, static (r, p) => GlintData.Read(r, p));
        asset.Light = reader.Field(nameof(asset.Light), profile, static (r, p) => LightData.Read(r, p));
        reader.ReadAssetId(asset, static (o, v) => o.SoundId = v);
    }

    internal static void Write(EffectSparkEmitterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.UpdateDistance);
        writer.Write(asset.Physical.TextureId);
        writer.Write(asset.Physical.EmitterFlags);
        writer.Write(asset.AttachToId);
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.SparkCount);
        writer.Write(asset.Physical.Period);
        writer.Write(asset.Physical.PeriodRand);
        writer.Write(asset.Physical.LifetimeMin);
        writer.Write(asset.Physical.LifetimeRand);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.DirectionVary);
        writer.Write(asset.Physical.VelocityMin);
        writer.Write(asset.Physical.VelocityRand);
        writer.Write(asset.Physical.Gravity);
        writer.Write(asset.Physical.SizeMin);
        writer.Write(asset.Physical.SizeRand);
        GlintData.Write(asset.Glint, writer, profile);
        LightData.Write(asset.Light, writer, profile);
        writer.Write(asset.SoundId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectSparkEmitterDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectSparkEmitterDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>update_distance</c> in the game's source.</summary>
        float UpdateDistance { get; set; }

        /// <summary>Unknown. Named <c>texture</c> in the game's source.</summary>
        AssetId TextureId { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint EmitterFlags { get; set; }

        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>num_sparks</c> in the game's source.</summary>
        int SparkCount { get; set; }

        /// <summary>Unknown. Named <c>period</c> in the game's source.</summary>
        float Period { get; set; }

        /// <summary>Unknown. Named <c>period_rand</c> in the game's source.</summary>
        float PeriodRand { get; set; }

        /// <summary>Unknown. Named <c>lifetime_min</c> in the game's source.</summary>
        float LifetimeMin { get; set; }

        /// <summary>Unknown. Named <c>lifetime_rand</c> in the game's source.</summary>
        float LifetimeRand { get; set; }

        /// <summary>Unknown. Named <c>yaw</c> in the game's source.</summary>
        float Yaw { get; set; }

        /// <summary>Unknown. Named <c>pitch</c> in the game's source.</summary>
        float Pitch { get; set; }

        /// <summary>Unknown. Named <c>dir_vary</c> in the game's source.</summary>
        float DirectionVary { get; set; }

        /// <summary>Unknown. Named <c>velocity_min</c> in the game's source.</summary>
        float VelocityMin { get; set; }

        /// <summary>Unknown. Named <c>velocity_rand</c> in the game's source.</summary>
        float VelocityRand { get; set; }

        /// <summary>Unknown. Named <c>gravity</c> in the game's source.</summary>
        float Gravity { get; set; }

        /// <summary>Unknown. Named <c>size_min</c> in the game's source.</summary>
        float SizeMin { get; set; }

        /// <summary>Unknown. Named <c>size_rand</c> in the game's source.</summary>
        float SizeRand { get; set; }
    }
}
