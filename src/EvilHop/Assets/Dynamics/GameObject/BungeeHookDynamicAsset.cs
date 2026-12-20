using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that hangs the player from an object on a bungee.
/// </summary>
public sealed class BungeeHookDynamicAsset()
    : DynamicAsset(DynamicKind.BungeeHook, version: 13), Physical.IBungeeHookDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the object the bungee hangs from, such as a <see cref="AssetType.Platform"/>.</summary>
    public AssetId EntityId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBungeeHookDynamicAsset Physical => this;

    private Vector3 _center;
    Vector3 Physical.IBungeeHookDynamicAsset.Center { get => _center; set => _center = value; }

    private float _attachDistance;
    float Physical.IBungeeHookDynamicAsset.AttachDistance { get => _attachDistance; set => _attachDistance = value; }

    private float _attachTravelTime;
    float Physical.IBungeeHookDynamicAsset.AttachTravelTime { get => _attachTravelTime; set => _attachTravelTime = value; }

    private float _detachDistance;
    float Physical.IBungeeHookDynamicAsset.DetachDistance { get => _detachDistance; set => _detachDistance = value; }

    private float _detachFreeFallTime;
    float Physical.IBungeeHookDynamicAsset.DetachFreeFallTime { get => _detachFreeFallTime; set => _detachFreeFallTime = value; }

    private float _detachAcceleration;
    float Physical.IBungeeHookDynamicAsset.DetachAcceleration { get => _detachAcceleration; set => _detachAcceleration = value; }

    private float _turnUnused1;
    float Physical.IBungeeHookDynamicAsset.TurnUnused1 { get => _turnUnused1; set => _turnUnused1 = value; }

    private float _turnUnused2;
    float Physical.IBungeeHookDynamicAsset.TurnUnused2 { get => _turnUnused2; set => _turnUnused2 = value; }

    private float _verticalFrequency;
    float Physical.IBungeeHookDynamicAsset.VerticalFrequency { get => _verticalFrequency; set => _verticalFrequency = value; }

    private float _verticalGravity;
    float Physical.IBungeeHookDynamicAsset.VerticalGravity { get => _verticalGravity; set => _verticalGravity = value; }

    private float _verticalDive;
    float Physical.IBungeeHookDynamicAsset.VerticalDive { get => _verticalDive; set => _verticalDive = value; }

    private float _verticalMinDistance;
    float Physical.IBungeeHookDynamicAsset.VerticalMinDistance { get => _verticalMinDistance; set => _verticalMinDistance = value; }

    private float _verticalMaxDistance;
    float Physical.IBungeeHookDynamicAsset.VerticalMaxDistance { get => _verticalMaxDistance; set => _verticalMaxDistance = value; }

    private float _verticalDamp;
    float Physical.IBungeeHookDynamicAsset.VerticalDamp { get => _verticalDamp; set => _verticalDamp = value; }

    private float _horizontalMaxDistance;
    float Physical.IBungeeHookDynamicAsset.HorizontalMaxDistance { get => _horizontalMaxDistance; set => _horizontalMaxDistance = value; }

    private float _cameraRestDistance;
    float Physical.IBungeeHookDynamicAsset.CameraRestDistance { get => _cameraRestDistance; set => _cameraRestDistance = value; }

    private float _cameraViewAngle;
    float Physical.IBungeeHookDynamicAsset.CameraViewAngle { get => _cameraViewAngle; set => _cameraViewAngle = value; }

    private float _cameraOffset;
    float Physical.IBungeeHookDynamicAsset.CameraOffset { get => _cameraOffset; set => _cameraOffset = value; }

    private float _cameraOffsetDirection;
    float Physical.IBungeeHookDynamicAsset.CameraOffsetDirection { get => _cameraOffsetDirection; set => _cameraOffsetDirection = value; }

    private float _cameraTurnSpeed;
    float Physical.IBungeeHookDynamicAsset.CameraTurnSpeed { get => _cameraTurnSpeed; set => _cameraTurnSpeed = value; }

    private float _cameraVelocityScale;
    float Physical.IBungeeHookDynamicAsset.CameraVelocityScale { get => _cameraVelocityScale; set => _cameraVelocityScale = value; }

    private float _cameraRollSpeed;
    float Physical.IBungeeHookDynamicAsset.CameraRollSpeed { get => _cameraRollSpeed; set => _cameraRollSpeed = value; }

    private Vector3 _cameraUnused1;
    Vector3 Physical.IBungeeHookDynamicAsset.CameraUnused1 { get => _cameraUnused1; set => _cameraUnused1 = value; }

    private float _collisionHitLoss;
    float Physical.IBungeeHookDynamicAsset.CollisionHitLoss { get => _collisionHitLoss; set => _collisionHitLoss = value; }

    private float _collisionDamageVelocity;
    float Physical.IBungeeHookDynamicAsset.CollisionDamageVelocity { get => _collisionDamageVelocity; set => _collisionDamageVelocity = value; }

    private float _collisionHitVelocity;
    float Physical.IBungeeHookDynamicAsset.CollisionHitVelocity { get => _collisionHitVelocity; set => _collisionHitVelocity = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BungeeHook"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 13),
        (GameVersion.TSSM, 13),
    };

    internal static void Read(BungeeHookDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.EntityId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Center = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AttachDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AttachTravelTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DetachDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DetachFreeFallTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DetachAcceleration = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TurnUnused1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TurnUnused2 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalFrequency = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalGravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalDive = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalMinDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalMaxDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalDamp = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.HorizontalMaxDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraRestDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraViewAngle = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraOffsetDirection = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraTurnSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraVelocityScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CameraRollSpeed = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.CameraUnused1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CollisionHitLoss = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CollisionDamageVelocity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CollisionHitVelocity = v);
    }

    internal static void Write(BungeeHookDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.EntityId);
        writer.Write(asset.Physical.Center);
        writer.Write(asset.Physical.AttachDistance);
        writer.Write(asset.Physical.AttachTravelTime);
        writer.Write(asset.Physical.DetachDistance);
        writer.Write(asset.Physical.DetachFreeFallTime);
        writer.Write(asset.Physical.DetachAcceleration);
        writer.Write(asset.Physical.TurnUnused1);
        writer.Write(asset.Physical.TurnUnused2);
        writer.Write(asset.Physical.VerticalFrequency);
        writer.Write(asset.Physical.VerticalGravity);
        writer.Write(asset.Physical.VerticalDive);
        writer.Write(asset.Physical.VerticalMinDistance);
        writer.Write(asset.Physical.VerticalMaxDistance);
        writer.Write(asset.Physical.VerticalDamp);
        writer.Write(asset.Physical.HorizontalMaxDistance);
        writer.Write(asset.Physical.CameraRestDistance);
        writer.Write(asset.Physical.CameraViewAngle);
        writer.Write(asset.Physical.CameraOffset);
        writer.Write(asset.Physical.CameraOffsetDirection);
        writer.Write(asset.Physical.CameraTurnSpeed);
        writer.Write(asset.Physical.CameraVelocityScale);
        writer.Write(asset.Physical.CameraRollSpeed);
        writer.Write(asset.Physical.CameraUnused1);
        writer.Write(asset.Physical.CollisionHitLoss);
        writer.Write(asset.Physical.CollisionDamageVelocity);
        writer.Write(asset.Physical.CollisionHitVelocity);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BungeeHookDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IBungeeHookDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>center</c> in the game's source.</summary>
        Vector3 Center { get; set; }

        /// <summary>Unknown. Named <c>attach.dist</c> in the game's source.</summary>
        float AttachDistance { get; set; }

        /// <summary>Unknown. Named <c>attach.travel_time</c> in the game's source.</summary>
        float AttachTravelTime { get; set; }

        /// <summary>Unknown. Named <c>detach.dist</c> in the game's source.</summary>
        float DetachDistance { get; set; }

        /// <summary>Unknown. Named <c>detach.free_fall_time</c> in the game's source.</summary>
        float DetachFreeFallTime { get; set; }

        /// <summary>Unknown. Named <c>detach.accel</c> in the game's source.</summary>
        float DetachAcceleration { get; set; }

        /// <summary>Unknown. Named <c>turn.unused1</c> in the game's source.</summary>
        float TurnUnused1 { get; set; }

        /// <summary>Unknown. Named <c>turn.unused2</c> in the game's source.</summary>
        float TurnUnused2 { get; set; }

        /// <summary>Unknown. Named <c>vertical.frequency</c> in the game's source.</summary>
        float VerticalFrequency { get; set; }

        /// <summary>Unknown. Named <c>vertical.gravity</c> in the game's source.</summary>
        float VerticalGravity { get; set; }

        /// <summary>Unknown. Named <c>vertical.dive</c> in the game's source.</summary>
        float VerticalDive { get; set; }

        /// <summary>Unknown. Named <c>vertical.min_dist</c> in the game's source.</summary>
        float VerticalMinDistance { get; set; }

        /// <summary>Unknown. Named <c>vertical.max_dist</c> in the game's source.</summary>
        float VerticalMaxDistance { get; set; }

        /// <summary>Unknown. Named <c>vertical.damp</c> in the game's source.</summary>
        float VerticalDamp { get; set; }

        /// <summary>Unknown. Named <c>horizontal.max_dist</c> in the game's source.</summary>
        float HorizontalMaxDistance { get; set; }

        /// <summary>Unknown. Named <c>camera.rest_dist</c> in the game's source.</summary>
        float CameraRestDistance { get; set; }

        /// <summary>Unknown. Named <c>camera.view_angle</c> in the game's source.</summary>
        float CameraViewAngle { get; set; }

        /// <summary>Unknown. Named <c>camera.offset</c> in the game's source.</summary>
        float CameraOffset { get; set; }

        /// <summary>Unknown. Named <c>camera.offset_dir</c> in the game's source.</summary>
        float CameraOffsetDirection { get; set; }

        /// <summary>Unknown. Named <c>camera.turn_speed</c> in the game's source.</summary>
        float CameraTurnSpeed { get; set; }

        /// <summary>Unknown. Named <c>camera.vel_scale</c> in the game's source.</summary>
        float CameraVelocityScale { get; set; }

        /// <summary>Unknown. Named <c>camera.roll_speed</c> in the game's source.</summary>
        float CameraRollSpeed { get; set; }

        /// <summary>Unknown. Named <c>camera.unused1</c> in the game's source.</summary>
        Vector3 CameraUnused1 { get; set; }

        /// <summary>Unknown. Named <c>collision.hit_loss</c> in the game's source.</summary>
        float CollisionHitLoss { get; set; }

        /// <summary>Unknown. Named <c>collision.damage_velocity</c> in the game's source.</summary>
        float CollisionDamageVelocity { get; set; }

        /// <summary>Unknown. Named <c>collision.hit_velocity</c> in the game's source.</summary>
        float CollisionHitVelocity { get; set; }
    }
}
