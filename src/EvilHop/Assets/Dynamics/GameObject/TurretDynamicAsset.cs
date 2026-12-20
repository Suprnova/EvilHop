using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes a pair of objects a laser turret the player can aim and fire.
/// </summary>
public sealed class TurretDynamicAsset()
    : DynamicAsset(DynamicKind.Turret, version: 7), Physical.ITurretDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SimpleObject"/> that is the turret's base.</summary>
    public AssetId BaseObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SimpleObject"/> that is the turret's gun.</summary>
    public AssetId GunObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Dynamic"/> named <c>finalPointer</c> in the game's source, if any.</summary>
    public AssetId FinalPointerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the laser plays, if any.</summary>
    public AssetId LaserSoundGroupId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> drawn as the target, if any.</summary>
    public AssetId TargetTextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITurretDynamicAsset Physical => this;

    private float _yawRange;
    float Physical.ITurretDynamicAsset.YawRange { get => _yawRange; set => _yawRange = value; }

    private float _yawSpeed;
    float Physical.ITurretDynamicAsset.YawSpeed { get => _yawSpeed; set => _yawSpeed = value; }

    private float _pitchRange;
    float Physical.ITurretDynamicAsset.PitchRange { get => _pitchRange; set => _pitchRange = value; }

    private float _pitchSpeed;
    float Physical.ITurretDynamicAsset.PitchSpeed { get => _pitchSpeed; set => _pitchSpeed = value; }

    private float _recoveryTime;
    float Physical.ITurretDynamicAsset.RecoveryTime { get => _recoveryTime; set => _recoveryTime = value; }

    private float _overheatFraction;
    float Physical.ITurretDynamicAsset.OverheatFraction { get => _overheatFraction; set => _overheatFraction = value; }

    private float _coolingSpeed;
    float Physical.ITurretDynamicAsset.CoolingSpeed { get => _coolingSpeed; set => _coolingSpeed = value; }

    private float _overheatTime;
    float Physical.ITurretDynamicAsset.OverheatTime { get => _overheatTime; set => _overheatTime = value; }

    private short _hitPoints;
    short Physical.ITurretDynamicAsset.HitPoints { get => _hitPoints; set => _hitPoints = value; }

    private ushort _damage;
    ushort Physical.ITurretDynamicAsset.Damage { get => _damage; set => _damage = value; }

    private Vector3 _cameraOffset;
    Vector3 Physical.ITurretDynamicAsset.CameraOffset { get => _cameraOffset; set => _cameraOffset = value; }

    private Rgba _laserColor;
    Rgba Physical.ITurretDynamicAsset.LaserColor { get => _laserColor; set => _laserColor = value; }

    private Vector3 _offset0;
    Vector3 Physical.ITurretDynamicAsset.Offset0 { get => _offset0; set => _offset0 = value; }

    private Vector3 _offset1;
    Vector3 Physical.ITurretDynamicAsset.Offset1 { get => _offset1; set => _offset1 = value; }

    private float _laserLength;
    float Physical.ITurretDynamicAsset.LaserLength { get => _laserLength; set => _laserLength = value; }

    private float _laserThickness;
    float Physical.ITurretDynamicAsset.LaserThickness { get => _laserThickness; set => _laserThickness = value; }

    private float _laserSpeed;
    float Physical.ITurretDynamicAsset.LaserSpeed { get => _laserSpeed; set => _laserSpeed = value; }

    private Vector2 _targetTextureSize;
    Vector2 Physical.ITurretDynamicAsset.TargetTextureSize { get => _targetTextureSize; set => _targetTextureSize = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Turret"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 7),
    };

    internal static void Read(TurretDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.BaseObjectId = v);
        reader.ReadAssetId(asset, static (o, v) => o.GunObjectId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.YawRange = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.YawSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.PitchRange = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.PitchSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RecoveryTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OverheatFraction = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CoolingSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OverheatTime = v);
        reader.ReadInt16(asset, static (o, v) => o.Physical.HitPoints = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.Damage = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.CameraOffset = v);
        reader.ReadAssetId(asset, static (o, v) => o.FinalPointerId = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.LaserColor = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset0 = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LaserLength = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LaserThickness = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.LaserSpeed = v);
        reader.ReadAssetId(asset, static (o, v) => o.LaserSoundGroupId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetTextureId = v);
        reader.ReadVector2(asset, static (o, v) => o.Physical.TargetTextureSize = v);
    }

    internal static void Write(TurretDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.BaseObjectId);
        writer.Write(asset.GunObjectId);
        writer.Write(asset.Physical.YawRange);
        writer.Write(asset.Physical.YawSpeed);
        writer.Write(asset.Physical.PitchRange);
        writer.Write(asset.Physical.PitchSpeed);
        writer.Write(asset.Physical.RecoveryTime);
        writer.Write(asset.Physical.OverheatFraction);
        writer.Write(asset.Physical.CoolingSpeed);
        writer.Write(asset.Physical.OverheatTime);
        writer.Write(asset.Physical.HitPoints);
        writer.Write(asset.Physical.Damage);
        writer.Write(asset.Physical.CameraOffset);
        writer.Write(asset.FinalPointerId);
        writer.WriteRgba32(asset.Physical.LaserColor);
        writer.Write(asset.Physical.Offset0);
        writer.Write(asset.Physical.Offset1);
        writer.Write(asset.Physical.LaserLength);
        writer.Write(asset.Physical.LaserThickness);
        writer.Write(asset.Physical.LaserSpeed);
        writer.Write(asset.LaserSoundGroupId);
        writer.Write(asset.TargetTextureId);
        writer.Write(asset.Physical.TargetTextureSize);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TurretDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ITurretDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>yawRange</c> in the game's source.</summary>
        float YawRange { get; set; }

        /// <summary>Unknown. Named <c>yawSpeed</c> in the game's source.</summary>
        float YawSpeed { get; set; }

        /// <summary>Unknown. Named <c>pitchRange</c> in the game's source.</summary>
        float PitchRange { get; set; }

        /// <summary>Unknown. Named <c>pitchSpeed</c> in the game's source.</summary>
        float PitchSpeed { get; set; }

        /// <summary>Unknown. Named <c>recoveryTime</c> in the game's source.</summary>
        float RecoveryTime { get; set; }

        /// <summary>Unknown. Named <c>overheatFraction</c> in the game's source.</summary>
        float OverheatFraction { get; set; }

        /// <summary>Unknown. Named <c>coolingSpeed</c> in the game's source.</summary>
        float CoolingSpeed { get; set; }

        /// <summary>Unknown. Named <c>overheatTime</c> in the game's source.</summary>
        float OverheatTime { get; set; }

        /// <summary>Unknown. Named <c>hitPoints</c> in the game's source.</summary>
        short HitPoints { get; set; }

        /// <summary>Unknown. Named <c>damage</c> in the game's source.</summary>
        ushort Damage { get; set; }

        /// <summary>Unknown. Named <c>cameraOffset</c> in the game's source.</summary>
        Vector3 CameraOffset { get; set; }

        /// <summary>Unknown. Named <c>laserColor</c> in the game's source.</summary>
        Rgba LaserColor { get; set; }

        /// <summary>Unknown. Named <c>offsets[0]</c> in the game's source.</summary>
        Vector3 Offset0 { get; set; }

        /// <summary>Unknown. Named <c>offsets[1]</c> in the game's source.</summary>
        Vector3 Offset1 { get; set; }

        /// <summary>Unknown. Named <c>laserLength</c> in the game's source.</summary>
        float LaserLength { get; set; }

        /// <summary>Unknown. Named <c>laserThickness</c> in the game's source.</summary>
        float LaserThickness { get; set; }

        /// <summary>Unknown. Named <c>laserSpeed</c> in the game's source.</summary>
        float LaserSpeed { get; set; }

        /// <summary>Unknown. Named <c>targetTextureSizeX</c> and <c>targetTextureSizeY</c> in the game's source.</summary>
        Vector2 TargetTextureSize { get; set; }
    }
}
