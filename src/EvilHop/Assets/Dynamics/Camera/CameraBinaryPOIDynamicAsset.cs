using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets up a binary camera, which keeps both the player and a target in view.
/// </summary>
public sealed class CameraBinaryPOIDynamicAsset()
    : DynamicAsset(DynamicKind.CameraBinaryPOI, version: 1), Physical.ICameraBinaryPOIDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the camera's target, such as a <see cref="AssetType.SimpleObject"/>,
    /// <see cref="AssetType.Platform"/> or dynamic.
    /// </summary>
    public AssetId TargetId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICameraBinaryPOIDynamicAsset Physical => this;

    private ushort _binaryVersion;
    ushort Physical.ICameraBinaryPOIDynamicAsset.BinaryVersion { get => _binaryVersion; set => _binaryVersion = value; }

    private ushort _binaryFlags;
    ushort Physical.ICameraBinaryPOIDynamicAsset.BinaryFlags { get => _binaryFlags; set => _binaryFlags = value; }

    private float _targetMarginAngle;
    float Physical.ICameraBinaryPOIDynamicAsset.TargetMarginAngle { get => _targetMarginAngle; set => _targetMarginAngle = value; }

    private float _targetRadiusScale;
    float Physical.ICameraBinaryPOIDynamicAsset.TargetRadiusScale { get => _targetRadiusScale; set => _targetRadiusScale = value; }

    private float _distanceScale;
    float Physical.ICameraBinaryPOIDynamicAsset.DistanceScale { get => _distanceScale; set => _distanceScale = value; }

    private float _phiOffset;
    float Physical.ICameraBinaryPOIDynamicAsset.PhiOffset { get => _phiOffset; set => _phiOffset = value; }

    private float _yawOffset;
    float Physical.ICameraBinaryPOIDynamicAsset.YawOffset { get => _yawOffset; set => _yawOffset = value; }

    private float _nearWallScale;
    float Physical.ICameraBinaryPOIDynamicAsset.NearWallScale { get => _nearWallScale; set => _nearWallScale = value; }

    private float _farWallScale;
    float Physical.ICameraBinaryPOIDynamicAsset.FarWallScale { get => _farWallScale; set => _farWallScale = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CameraBinaryPOI"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(CameraBinaryPOIDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt16(asset, static (o, v) => o.Physical.BinaryVersion = v);
        reader.ReadUInt16(asset, static (o, v) => o.Physical.BinaryFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TargetMarginAngle = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TargetRadiusScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DistanceScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.PhiOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.YawOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.NearWallScale = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FarWallScale = v);
    }

    internal static void Write(CameraBinaryPOIDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.BinaryVersion);
        writer.Write(asset.Physical.BinaryFlags);
        writer.Write(asset.TargetId);
        writer.Write(asset.Physical.TargetMarginAngle);
        writer.Write(asset.Physical.TargetRadiusScale);
        writer.Write(asset.Physical.DistanceScale);
        writer.Write(asset.Physical.PhiOffset);
        writer.Write(asset.Physical.YawOffset);
        writer.Write(asset.Physical.NearWallScale);
        writer.Write(asset.Physical.FarWallScale);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CameraBinaryPOIDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICameraBinaryPOIDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>mVersion</c> in the game's source.</summary>
        ushort BinaryVersion { get; set; }

        /// <summary>Unknown. Named <c>mFlags</c> in the game's source.</summary>
        ushort BinaryFlags { get; set; }

        /// <summary>Unknown. Named <c>mTargetMarginAngle</c> in the game's source.</summary>
        float TargetMarginAngle { get; set; }

        /// <summary>Unknown. Named <c>mTargetRadiusScale</c> in the game's source.</summary>
        float TargetRadiusScale { get; set; }

        /// <summary>Unknown. Named <c>mDistanceScale</c> in the game's source.</summary>
        float DistanceScale { get; set; }

        /// <summary>Unknown. Named <c>mPhiOffset</c> in the game's source.</summary>
        float PhiOffset { get; set; }

        /// <summary>Unknown. Named <c>mYawOffset</c> in the game's source.</summary>
        float YawOffset { get; set; }

        /// <summary>Unknown. Named <c>mNearWallScale</c> in the game's source.</summary>
        float NearWallScale { get; set; }

        /// <summary>Unknown. Named <c>mFarWallScale</c> in the game's source.</summary>
        float FarWallScale { get; set; }
    }
}
