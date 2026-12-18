using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a particle generator, which feeds particles to one of the game's particle
/// systems.
/// </summary>
public sealed partial class EffectParticleGeneratorDynamicAsset()
    : DynamicAsset(DynamicKind.EffectParticleGenerator, version: 1), Physical.IEffectParticleGeneratorDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the particles' <see cref="AssetType.Texture"/>.</summary>
    public AssetId TextureId { get; set; }

    /// <summary>What the generator is attached to.</summary>
    public AttachData Attach { get; set; } = new AttachData.Fixed();

    /// <summary>How the generator moves.</summary>
    public MotionData Motion { get; set; } = new MotionData.None();

    /// <summary>The volume the generator emits from.</summary>
    public VolumeData Volume { get; set; } = new VolumeData.Point();

    /// <summary>The particle system the generator feeds, and that system's settings.</summary>
    public SystemSettings Settings { get; set; } = new SystemSettings.Dummy();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectParticleGeneratorDynamicAsset Physical => this;

    private byte _generatorFlags;
    byte Physical.IEffectParticleGeneratorDynamicAsset.GeneratorFlags { get => _generatorFlags; set => _generatorFlags = value; }

    private byte _attachFlags;
    byte Physical.IEffectParticleGeneratorDynamicAsset.AttachFlags { get => _attachFlags; set => _attachFlags = value; }

    private byte _motionFlags;
    byte Physical.IEffectParticleGeneratorDynamicAsset.MotionFlags { get => _motionFlags; set => _motionFlags = value; }

    private byte _volumeFlags;
    byte Physical.IEffectParticleGeneratorDynamicAsset.VolumeFlags { get => _volumeFlags; set => _volumeFlags = value; }

    private float _rate;
    float Physical.IEffectParticleGeneratorDynamicAsset.Rate { get => _rate; set => _rate = value; }

    private float _emitDistance;
    float Physical.IEffectParticleGeneratorDynamicAsset.EmitDistance { get => _emitDistance; set => _emitDistance = value; }

    private byte? _overriddenAttachType;
    byte Physical.IEffectParticleGeneratorDynamicAsset.AttachType
    {
        get => _overriddenAttachType ?? Attach.Type;
        // prevents equivalent type assignments from being interpretted as an "override"
        set => _overriddenAttachType = value == Attach.Type ? null : value;
    }

    private byte? _overriddenMotionType;
    byte Physical.IEffectParticleGeneratorDynamicAsset.MotionType
    {
        get => _overriddenMotionType ?? Motion.Type;
        set => _overriddenMotionType = value == Motion.Type ? null : value;
    }

    private byte? _overriddenVolumeType;
    byte Physical.IEffectParticleGeneratorDynamicAsset.VolumeType
    {
        get => _overriddenVolumeType ?? Volume.Type;
        set => _overriddenVolumeType = value == Volume.Type ? null : value;
    }

    private byte? _overriddenSystemType;
    byte Physical.IEffectParticleGeneratorDynamicAsset.SystemType
    {
        get => _overriddenSystemType ?? Settings.Type;
        set => _overriddenSystemType = value == Settings.Type ? null : value;
    }

    private Vector3 _location;
    Vector3 Physical.IEffectParticleGeneratorDynamicAsset.Location { get => _location; set => _location = value; }

    private float _yaw;
    float Physical.IEffectParticleGeneratorDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.IEffectParticleGeneratorDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _roll;
    float Physical.IEffectParticleGeneratorDynamicAsset.Roll { get => _roll; set => _roll = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectParticleGenerator"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EffectParticleGeneratorDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadByte(asset, static (o, v) => o.Physical.GeneratorFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AttachFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.MotionFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.VolumeFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Rate = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        if (profile.Game is GameVersion.ROTU or GameVersion.Ratatouille)
            reader.ReadSingle(asset, static (o, v) => o.Physical.EmitDistance = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AttachType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.MotionType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.VolumeType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.SystemType = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Roll = v);

        byte attachType = asset.Physical.AttachType, motionType = asset.Physical.MotionType;
        byte volumeType = asset.Physical.VolumeType, systemType = asset.Physical.SystemType;
        using (reader.Field(nameof(asset.Attach))) asset.Attach = AttachData.Read(reader, profile, attachType);
        using (reader.Field(nameof(asset.Motion))) asset.Motion = MotionData.Read(reader, profile, motionType);
        using (reader.Field(nameof(asset.Volume))) asset.Volume = VolumeData.Read(reader, profile, volumeType);
        using (reader.Field(nameof(asset.Settings))) asset.Settings = SystemSettings.Read(reader, profile, systemType);

        // each block was read as the kind its type selects, so the types agree and derive
        asset.Physical.AttachType = attachType;
        asset.Physical.MotionType = motionType;
        asset.Physical.VolumeType = volumeType;
        asset.Physical.SystemType = systemType;
    }

    internal static void Write(EffectParticleGeneratorDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.GeneratorFlags);
        writer.Write(asset.Physical.AttachFlags);
        writer.Write(asset.Physical.MotionFlags);
        writer.Write(asset.Physical.VolumeFlags);
        writer.Write(asset.Physical.Rate);
        writer.Write(asset.TextureId);
        if (profile.Game is GameVersion.ROTU or GameVersion.Ratatouille)
            writer.Write(asset.Physical.EmitDistance);
        writer.Write(asset.Physical.AttachType);
        writer.Write(asset.Physical.MotionType);
        writer.Write(asset.Physical.VolumeType);
        writer.Write(asset.Physical.SystemType);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.Roll);
        AttachData.Write(asset.Attach, writer, profile);
        MotionData.Write(asset.Motion, writer, profile);
        VolumeData.Write(asset.Volume, writer, profile);
        SystemSettings.Write(asset.Settings, writer, profile);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectParticleGeneratorDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IEffectParticleGeneratorDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        byte GeneratorFlags { get; set; }

        /// <summary>Unknown. Named <c>attach_flags</c> in the game's source.</summary>
        byte AttachFlags { get; set; }

        /// <summary>Unknown. Named <c>motion_flags</c> in the game's source.</summary>
        byte MotionFlags { get; set; }

        /// <summary>Unknown. Named <c>volume_flags</c> in the game's source.</summary>
        byte VolumeFlags { get; set; }

        /// <summary>Unknown. Named <c>rate</c> in the game's source.</summary>
        float Rate { get; set; }

        /// <summary>Unknown.</summary>
        /// <remarks>Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.</remarks>
        /// TODO: IndustrialPark names it EmitDistance; validate against the game.
        float EmitDistance { get; set; }

        /// <summary>The byte that selects <see cref="EffectParticleGeneratorDynamicAsset.Attach"/>'s kind.</summary>
        /// <remarks>Defaults to the value for <see cref="EffectParticleGeneratorDynamicAsset.Attach"/>'s kind.</remarks>
        byte AttachType { get; set; }

        /// <summary>The byte that selects <see cref="EffectParticleGeneratorDynamicAsset.Motion"/>'s kind.</summary>
        /// <remarks>Defaults to the value for <see cref="EffectParticleGeneratorDynamicAsset.Motion"/>'s kind.</remarks>
        byte MotionType { get; set; }

        /// <summary>The byte that selects <see cref="EffectParticleGeneratorDynamicAsset.Volume"/>'s kind.</summary>
        /// <remarks>Defaults to the value for <see cref="EffectParticleGeneratorDynamicAsset.Volume"/>'s kind.</remarks>
        byte VolumeType { get; set; }

        /// <summary>The byte that selects <see cref="EffectParticleGeneratorDynamicAsset.Settings"/>' system.</summary>
        /// <remarks>Defaults to the value for <see cref="EffectParticleGeneratorDynamicAsset.Settings"/>' kind.</remarks>
        byte SystemType { get; set; }

        /// <summary>Unknown. Named <c>location</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>axis.yaw</c> in the game's source.</summary>
        float Yaw { get; set; }

        /// <summary>Unknown. Named <c>axis.pitch</c> in the game's source.</summary>
        float Pitch { get; set; }

        /// <summary>Unknown. Named <c>axis.roll</c> in the game's source.</summary>
        float Roll { get; set; }
    }
}
