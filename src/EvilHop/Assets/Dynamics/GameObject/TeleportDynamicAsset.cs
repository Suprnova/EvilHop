using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a teleport box that transports the player to a
/// partner teleport.
/// </summary>
public sealed class TeleportDynamicAsset() : DynamicAsset(DynamicKind.Teleport, version: 2), Physical.ITeleportDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the player arrives at.
    /// </summary>
    public AssetId MarkerId { get; set; }

    /// <summary>
    /// The launch angle in whole degrees.
    /// </summary>
    public uint LaunchAngle { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the partner <see cref="DynamicKind.Teleport"/>.
    /// </summary>
    public AssetId TargetId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITeleportDynamicAsset Physical => this;

    private uint _opened;
    uint Physical.ITeleportDynamicAsset.Opened { get => _opened; set => _opened = value; }

    private uint _cameraAngle;
    uint Physical.ITeleportDynamicAsset.CameraAngle { get => _cameraAngle; set => _cameraAngle = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Teleport"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.BFBB, 2),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(TeleportDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.MarkerId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Opened = v);
        reader.ReadUInt32(asset, static (o, v) => o.LaunchAngle = v);
        if ((profile.Game, asset.Physical.Version) is (GameVersion.BFBB, 2))
            reader.ReadUInt32(asset, static (o, v) => o.Physical.CameraAngle = v);
        reader.ReadAssetId(asset, static (o, v) => o.TargetId = v);
    }

    internal static void Write(TeleportDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.MarkerId);
        writer.Write(asset.Physical.Opened);
        writer.Write(asset.LaunchAngle);
        if ((profile.Game, asset.Physical.Version) is (GameVersion.BFBB, 2))
            writer.Write(asset.Physical.CameraAngle);
        writer.Write(asset.TargetId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TeleportDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface ITeleportDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>opened</c> in the game's source.</summary>
        uint Opened { get; set; }

        /// <summary>
        /// Unknown. Named <c>camAngle</c> in the game's source. Only present in BFBB version 2.
        /// </summary>
        uint CameraAngle { get; set; }
    }
}
