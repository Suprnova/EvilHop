using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that moves the camera to another camera over a set time.
/// </summary>
/// <remarks>
/// The game's <c>xCamTransitionAsset</c> stores either a time, acceleration and deceleration or a source camera, curve
/// and trigger in its last three words, by <see cref="Physical.ICameraTransitionTimeDynamicAsset.TransitionType"/>.
/// Every shipped transition time has type 0 and is read as the former; a nonzero type still round-trips, read as
/// floats.
/// </remarks>
public sealed class CameraTransitionTimeDynamicAsset()
    : DynamicAsset(DynamicKind.CameraTransitionTime, version: 1), Physical.ICameraTransitionTimeDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.CameraCurve"/> or camera <see cref="DynamicAsset"/>
    /// the transition moves to.
    /// </summary>
    public AssetId DestinationCameraId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICameraTransitionTimeDynamicAsset Physical => this;

    private uint _transitionVersion = 1;
    uint Physical.ICameraTransitionTimeDynamicAsset.TransitionVersion { get => _transitionVersion; set => _transitionVersion = value; }

    private int _transitionType;
    int Physical.ICameraTransitionTimeDynamicAsset.TransitionType { get => _transitionType; set => _transitionType = value; }

    private uint _transitionFlags;
    uint Physical.ICameraTransitionTimeDynamicAsset.TransitionFlags { get => _transitionFlags; set => _transitionFlags = value; }

    private float _time;
    float Physical.ICameraTransitionTimeDynamicAsset.Time { get => _time; set => _time = value; }

    private float _acceleration;
    float Physical.ICameraTransitionTimeDynamicAsset.Acceleration { get => _acceleration; set => _acceleration = value; }

    private float _deceleration;
    float Physical.ICameraTransitionTimeDynamicAsset.Deceleration { get => _deceleration; set => _deceleration = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CameraTransitionTime"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(CameraTransitionTimeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TransitionVersion = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.TransitionType = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TransitionFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.DestinationCameraId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Time = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Acceleration = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Deceleration = v);
    }

    internal static void Write(CameraTransitionTimeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.TransitionVersion);
        writer.Write(asset.Physical.TransitionType);
        writer.Write(asset.Physical.TransitionFlags);
        writer.Write(asset.DestinationCameraId);
        writer.Write(asset.Physical.Time);
        writer.Write(asset.Physical.Acceleration);
        writer.Write(asset.Physical.Deceleration);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CameraTransitionTimeDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICameraTransitionTimeDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>mVersion</c> in the game's source.</summary>
        uint TransitionVersion { get; set; }

        /// <summary>
        /// Unknown. Named <c>mType</c> in the game's source; selects what the last three words hold.
        /// </summary>
        int TransitionType { get; set; }

        /// <summary>Unknown. Named <c>mFlags</c> in the game's source.</summary>
        uint TransitionFlags { get; set; }

        /// <summary>Unknown. Named <c>mTime</c> in the game's source.</summary>
        float Time { get; set; }

        /// <summary>Unknown. Named <c>mAccel</c> in the game's source.</summary>
        float Acceleration { get; set; }

        /// <summary>Unknown. Named <c>mDecel</c> in the game's source.</summary>
        float Deceleration { get; set; }
    }
}
