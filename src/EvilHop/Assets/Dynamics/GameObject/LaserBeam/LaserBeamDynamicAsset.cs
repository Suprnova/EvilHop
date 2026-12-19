using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a laser beam between the entity it's attached to and its target.
/// </summary>
/// <remarks>
/// <see cref="GameVersion.Incredibles"/> stores version 2 and <see cref="GameVersion.ROTU"/> version 4, which adds
/// <see cref="Physical.ILaserBeamDynamicAsset.TargetOffset"/> and drops <see cref="Physical.ILaserBeamDynamicAsset.DamageNPC"/>.
/// A new instance is version 2: set <see cref="Physical.IDynamicAsset.Version"/> to 4 for ROTU.
/// </remarks>
public sealed partial class LaserBeamDynamicAsset()
    : DynamicAsset(DynamicKind.LaserBeam, version: 2), Physical.ILaserBeamDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the entity the beam starts from, if any.</summary>
    public AssetId AttachToId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the entity or <see cref="AssetType.MovePoint"/> the beam aims at, if any.</summary>
    public AssetId TargetId { get; set; }

    /// <summary>How the beam itself is drawn.</summary>
    public BeamData Beam { get; set; } = new();

    /// <summary>How the ribbon the beam leaves behind is drawn.</summary>
    public RibbonData Ribbon { get; set; } = new();

    /// <summary>How the beam's color changes over time.</summary>
    public ColorAnimationData ColorAnimation { get; set; } = new ColorAnimationData.None();

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ILaserBeamDynamicAsset Physical => this;

    private uint _beamFlags;
    uint Physical.ILaserBeamDynamicAsset.BeamFlags { get => _beamFlags; set => _beamFlags = value; }

    private AssetId _originEmitterId;
    AssetId Physical.ILaserBeamDynamicAsset.OriginEmitterId { get => _originEmitterId; set => _originEmitterId = value; }

    private AssetId _strikeEmitterId;
    AssetId Physical.ILaserBeamDynamicAsset.StrikeEmitterId { get => _strikeEmitterId; set => _strikeEmitterId = value; }

    private Vector3 _origin;
    Vector3 Physical.ILaserBeamDynamicAsset.Origin { get => _origin; set => _origin = value; }

    private Vector3 _targetOffset;
    Vector3 Physical.ILaserBeamDynamicAsset.TargetOffset { get => _targetOffset; set => _targetOffset = value; }

    private float _speed;
    float Physical.ILaserBeamDynamicAsset.Speed { get => _speed; set => _speed = value; }

    private float _segmentDist;
    float Physical.ILaserBeamDynamicAsset.SegmentDist { get => _segmentDist; set => _segmentDist = value; }

    private float _knockback;
    float Physical.ILaserBeamDynamicAsset.Knockback { get => _knockback; set => _knockback = value; }

    private byte _movement;
    byte Physical.ILaserBeamDynamicAsset.Movement { get => _movement; set => _movement = value; }

    private byte _attachBone;
    byte Physical.ILaserBeamDynamicAsset.AttachBone { get => _attachBone; set => _attachBone = value; }

    private byte _targetBone;
    byte Physical.ILaserBeamDynamicAsset.TargetBone { get => _targetBone; set => _targetBone = value; }

    private byte? _overriddenColorAnimType;
    byte Physical.ILaserBeamDynamicAsset.ColorAnimType
    {
        get => _overriddenColorAnimType ?? ColorAnimation.Type;
        // prevents equivalent type assignments from being interpretted as an "override"
        set => _overriddenColorAnimType = value == ColorAnimation.Type ? null : value;
    }

    private byte _fadeInType;
    byte Physical.ILaserBeamDynamicAsset.FadeInType { get => _fadeInType; set => _fadeInType = value; }

    private byte _fadeOutType;
    byte Physical.ILaserBeamDynamicAsset.FadeOutType { get => _fadeOutType; set => _fadeOutType = value; }

    private float _fadeInTime;
    float Physical.ILaserBeamDynamicAsset.FadeInTime { get => _fadeInTime; set => _fadeInTime = value; }

    private float _fadeOutTime;
    float Physical.ILaserBeamDynamicAsset.FadeOutTime { get => _fadeOutTime; set => _fadeOutTime = value; }

    private float _damagePlayer;
    float Physical.ILaserBeamDynamicAsset.DamagePlayer { get => _damagePlayer; set => _damagePlayer = value; }

    private float _damageNPC;
    float Physical.ILaserBeamDynamicAsset.DamageNPC { get => _damageNPC; set => _damageNPC = value; }

    private float _damageOther;
    float Physical.ILaserBeamDynamicAsset.DamageOther { get => _damageOther; set => _damageOther = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.LaserBeam"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
        (GameVersion.ROTU, 4),
    };

    /// <summary>Whether <paramref name="version"/> lays the beam out as ROTU does, with a target offset and no NPC damage.</summary>
    private static bool IsRevised(short version) => version >= 4;

    internal static void Read(LaserBeamDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        bool revised = IsRevised(asset.Physical.Version);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.BeamFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachToId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.OriginEmitterId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.StrikeEmitterId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Origin = v);
        if (revised)
            reader.ReadVector3(asset, static (o, v) => o.Physical.TargetOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Speed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SegmentDist = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Knockback = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Movement = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AttachBone = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TargetBone = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ColorAnimType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FadeInType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FadeOutType = v);
        reader.SkipPadding(2); // always zero
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeInTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeOutTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DamagePlayer = v);
        if (!revised)
            reader.ReadSingle(asset, static (o, v) => o.Physical.DamageNPC = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DamageOther = v);
        asset.Beam = reader.Field(nameof(asset.Beam), profile, static (r, p) => BeamData.Read(r, p));
        asset.Ribbon = reader.Field(nameof(asset.Ribbon), profile, static (r, p) => RibbonData.Read(r, p));

        byte colorAnimType = asset.Physical.ColorAnimType;
        using (reader.Field(nameof(asset.ColorAnimation))) asset.ColorAnimation = ColorAnimationData.Read(reader, profile, colorAnimType);

        // the block was read as the kind its type selects, so the type agrees and derives
        asset.Physical.ColorAnimType = colorAnimType;
    }

    internal static void Write(LaserBeamDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        bool revised = IsRevised(asset.Physical.Version);
        writer.Write(asset.Physical.BeamFlags);
        writer.Write(asset.AttachToId);
        writer.Write(asset.TargetId);
        writer.Write(asset.Physical.OriginEmitterId);
        writer.Write(asset.Physical.StrikeEmitterId);
        writer.Write(asset.Physical.Origin);
        if (revised)
            writer.Write(asset.Physical.TargetOffset);
        writer.Write(asset.Physical.Speed);
        writer.Write(asset.Physical.SegmentDist);
        writer.Write(asset.Physical.Knockback);
        writer.Write(asset.Physical.Movement);
        writer.Write(asset.Physical.AttachBone);
        writer.Write(asset.Physical.TargetBone);
        writer.Write(asset.Physical.ColorAnimType);
        writer.Write(asset.Physical.FadeInType);
        writer.Write(asset.Physical.FadeOutType);
        writer.WriteZeros(2); // padding
        writer.Write(asset.Physical.FadeInTime);
        writer.Write(asset.Physical.FadeOutTime);
        writer.Write(asset.Physical.DamagePlayer);
        if (!revised)
            writer.Write(asset.Physical.DamageNPC);
        writer.Write(asset.Physical.DamageOther);
        BeamData.Write(asset.Beam, writer, profile);
        RibbonData.Write(asset.Ribbon, writer, profile);
        ColorAnimationData.Write(asset.ColorAnimation, writer, profile);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="LaserBeamDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ILaserBeamDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint BeamFlags { get; set; }

        /// <summary>Unknown. Named <c>origin_emitter</c> in the game's source.</summary>
        AssetId OriginEmitterId { get; set; }

        /// <summary>Unknown. Named <c>strike_emitter</c> in the game's source.</summary>
        AssetId StrikeEmitterId { get; set; }

        /// <summary>Unknown. Named <c>origin</c> in the game's source.</summary>
        Vector3 Origin { get; set; }

        /// <summary>Unknown. Named <c>target_offset</c> in the game's source.</summary>
        /// <remarks>Only present in version 4, which <see cref="GameVersion.ROTU"/> stores.</remarks>
        Vector3 TargetOffset { get; set; }

        /// <summary>Unknown. Named <c>speed</c> in the game's source.</summary>
        float Speed { get; set; }

        /// <summary>Unknown. Named <c>segment_dist</c> in the game's source.</summary>
        float SegmentDist { get; set; }

        /// <summary>Unknown. Named <c>knockback</c> in the game's source.</summary>
        float Knockback { get; set; }

        /// <summary>Unknown. Named <c>movement</c> in the game's source.</summary>
        byte Movement { get; set; }

        /// <summary>Unknown. Named <c>attach_bone</c> in the game's source.</summary>
        byte AttachBone { get; set; }

        /// <summary>Unknown. Named <c>target_bone</c> in the game's source.</summary>
        byte TargetBone { get; set; }

        /// <summary>The byte that selects <see cref="LaserBeamDynamicAsset.ColorAnimation"/>'s kind.</summary>
        /// <remarks>Defaults to the value for <see cref="LaserBeamDynamicAsset.ColorAnimation"/>'s kind.</remarks>
        byte ColorAnimType { get; set; }

        /// <summary>Unknown. Named <c>fade_in_type</c> in the game's source.</summary>
        byte FadeInType { get; set; }

        /// <summary>Unknown. Named <c>fade_out_type</c> in the game's source.</summary>
        byte FadeOutType { get; set; }

        /// <summary>Unknown. Named <c>fade_in_time</c> in the game's source.</summary>
        float FadeInTime { get; set; }

        /// <summary>Unknown. Named <c>fade_out_time</c> in the game's source.</summary>
        float FadeOutTime { get; set; }

        /// <summary>Unknown. Named <c>damage.player</c> in the game's source.</summary>
        float DamagePlayer { get; set; }

        /// <summary>Unknown. Named <c>damage.npc</c> in the game's source.</summary>
        /// <remarks>Only present in version 2, which <see cref="GameVersion.Incredibles"/> stores.</remarks>
        float DamageNPC { get; set; }

        /// <summary>Unknown. Named <c>damage.other</c> in the game's source.</summary>
        float DamageOther { get; set; }
    }
}
