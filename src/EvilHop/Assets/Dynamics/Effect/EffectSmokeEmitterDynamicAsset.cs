using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a smoke emitter.
/// </summary>
public sealed class EffectSmokeEmitterDynamicAsset()
    : DynamicAsset(DynamicKind.EffectSmokeEmitter, version: 1), Physical.IEffectSmokeEmitterDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the entity the emitter is attached to, if any.</summary>
    public AssetId AttachToId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the smoke's <see cref="AssetType.Texture"/>.</summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectSmokeEmitterDynamicAsset Physical => this;

    private uint _emitterFlags;
    uint Physical.IEffectSmokeEmitterDynamicAsset.EmitterFlags { get => _emitterFlags; set => _emitterFlags = value; }

    private Vector3 _location;
    Vector3 Physical.IEffectSmokeEmitterDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _direction;
    Vector3 Physical.IEffectSmokeEmitterDynamicAsset.Direction { get => _direction; set => _direction = value; }

    private Vector3 _scale;
    Vector3 Physical.IEffectSmokeEmitterDynamicAsset.Scale { get => _scale; set => _scale = value; }

    private ushort _textureRows;
    ushort Physical.IEffectSmokeEmitterDynamicAsset.TextureRows { get => _textureRows; set => _textureRows = value; }

    private ushort _textureColumns;
    ushort Physical.IEffectSmokeEmitterDynamicAsset.TextureColumns { get => _textureColumns; set => _textureColumns = value; }

    private float _rate;
    float Physical.IEffectSmokeEmitterDynamicAsset.Rate { get => _rate; set => _rate = value; }

    private float _lifeMin;
    float Physical.IEffectSmokeEmitterDynamicAsset.LifeMin { get => _lifeMin; set => _lifeMin = value; }

    private float _lifeMax;
    float Physical.IEffectSmokeEmitterDynamicAsset.LifeMax { get => _lifeMax; set => _lifeMax = value; }

    private float _sizeMin;
    float Physical.IEffectSmokeEmitterDynamicAsset.SizeMin { get => _sizeMin; set => _sizeMin = value; }

    private float _sizeMax;
    float Physical.IEffectSmokeEmitterDynamicAsset.SizeMax { get => _sizeMax; set => _sizeMax = value; }

    private float _velocityMin;
    float Physical.IEffectSmokeEmitterDynamicAsset.VelocityMin { get => _velocityMin; set => _velocityMin = value; }

    private float _velocityMax;
    float Physical.IEffectSmokeEmitterDynamicAsset.VelocityMax { get => _velocityMax; set => _velocityMax = value; }

    private float _growth;
    float Physical.IEffectSmokeEmitterDynamicAsset.Growth { get => _growth; set => _growth = value; }

    private Vector3 _velocityDirection;
    Vector3 Physical.IEffectSmokeEmitterDynamicAsset.VelocityDirection { get => _velocityDirection; set => _velocityDirection = value; }

    private float _velocityDirectionVary;
    float Physical.IEffectSmokeEmitterDynamicAsset.VelocityDirectionVary { get => _velocityDirectionVary; set => _velocityDirectionVary = value; }

    private float _wind;
    float Physical.IEffectSmokeEmitterDynamicAsset.Wind { get => _wind; set => _wind = value; }

    private Rgba _colorBirth;
    Rgba Physical.IEffectSmokeEmitterDynamicAsset.ColorBirth { get => _colorBirth; set => _colorBirth = value; }

    private Rgba _colorDeath;
    Rgba Physical.IEffectSmokeEmitterDynamicAsset.ColorDeath { get => _colorDeath; set => _colorDeath = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectSmokeEmitter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EffectSmokeEmitterDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.EmitterFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachToId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Direction = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Scale = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.TextureRows = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.TextureColumns = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Rate = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LifeMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LifeMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SizeMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SizeMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Growth = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.VelocityDirection = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityDirectionVary = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Wind = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.ColorBirth = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.ColorDeath = v);
    }

    internal static void Write(EffectSmokeEmitterDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.EmitterFlags);
        writer.Write(asset.AttachToId);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Direction);
        writer.Write(asset.Physical.Scale);
        writer.Write(asset.TextureId);
        writer.Write(asset.Physical.TextureRows);
        writer.Write(asset.Physical.TextureColumns);
        writer.Write(asset.Physical.Rate);
        writer.Write(asset.Physical.LifeMin);
        writer.Write(asset.Physical.LifeMax);
        writer.Write(asset.Physical.SizeMin);
        writer.Write(asset.Physical.SizeMax);
        writer.Write(asset.Physical.VelocityMin);
        writer.Write(asset.Physical.VelocityMax);
        writer.Write(asset.Physical.Growth);
        writer.Write(asset.Physical.VelocityDirection);
        writer.Write(asset.Physical.VelocityDirectionVary);
        writer.Write(asset.Physical.Wind);
        writer.WriteRgba32(asset.Physical.ColorBirth);
        writer.WriteRgba32(asset.Physical.ColorDeath);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectSmokeEmitterDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectSmokeEmitterDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint EmitterFlags { get; set; }

        /// <summary>Unknown. Named <c>region.loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>region.dir</c> in the game's source.</summary>
        Vector3 Direction { get; set; }

        /// <summary>Unknown. Named <c>region.scale</c> in the game's source.</summary>
        Vector3 Scale { get; set; }

        /// <summary>Unknown. Named <c>texture_rows</c> in the game's source.</summary>
        ushort TextureRows { get; set; }

        /// <summary>Unknown. Named <c>texture_columns</c> in the game's source.</summary>
        ushort TextureColumns { get; set; }

        /// <summary>Unknown. Named <c>rate</c> in the game's source.</summary>
        float Rate { get; set; }

        /// <summary>Unknown. Named <c>life_min</c> in the game's source.</summary>
        float LifeMin { get; set; }

        /// <summary>Unknown. Named <c>life_max</c> in the game's source.</summary>
        float LifeMax { get; set; }

        /// <summary>Unknown. Named <c>size_min</c> in the game's source.</summary>
        float SizeMin { get; set; }

        /// <summary>Unknown. Named <c>size_max</c> in the game's source.</summary>
        float SizeMax { get; set; }

        /// <summary>Unknown. Named <c>vel_min</c> in the game's source.</summary>
        float VelocityMin { get; set; }

        /// <summary>Unknown. Named <c>vel_max</c> in the game's source.</summary>
        float VelocityMax { get; set; }

        /// <summary>Unknown. Named <c>growth</c> in the game's source.</summary>
        float Growth { get; set; }

        /// <summary>Unknown. Named <c>vel_dir</c> in the game's source.</summary>
        Vector3 VelocityDirection { get; set; }

        /// <summary>Unknown. Named <c>vel_dir_vary</c> in the game's source.</summary>
        float VelocityDirectionVary { get; set; }

        /// <summary>Unknown. Named <c>wind</c> in the game's source.</summary>
        float Wind { get; set; }

        /// <summary>Unknown. Named <c>color_birth</c> in the game's source.</summary>
        Rgba ColorBirth { get; set; }

        /// <summary>Unknown. Named <c>color_death</c> in the game's source.</summary>
        Rgba ColorDeath { get; set; }
    }
}
