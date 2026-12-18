using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> holding a camera preset.
/// </summary>
public sealed class CameraPresetDynamicAsset()
    : DynamicAsset(DynamicKind.CameraPreset, version: 1), Physical.ICameraPresetDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the preset's checkpoint, a <see cref="AssetType.Player"/>, if any.</summary>
    public AssetId CheckpointId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICameraPresetDynamicAsset Physical => this;

    private uint _presetFlags;
    uint Physical.ICameraPresetDynamicAsset.PresetFlags { get => _presetFlags; set => _presetFlags = value; }

    private Vector3 _location;
    Vector3 Physical.ICameraPresetDynamicAsset.Location { get => _location; set => _location = value; }

    private float _yaw;
    float Physical.ICameraPresetDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.ICameraPresetDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _roll;
    float Physical.ICameraPresetDynamicAsset.Roll { get => _roll; set => _roll = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CameraPreset"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(CameraPresetDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.PresetFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.CheckpointId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Roll = v);
    }

    internal static void Write(CameraPresetDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.PresetFlags);
        writer.Write(asset.CheckpointId);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.Roll);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CameraPresetDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICameraPresetDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint PresetFlags { get; set; }

        /// <summary>Unknown. Named <c>loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>dir.yaw</c> in the game's source.</summary>
        float Yaw { get; set; }

        /// <summary>Unknown. Named <c>dir.pitch</c> in the game's source.</summary>
        float Pitch { get; set; }

        /// <summary>Unknown. Named <c>dir.roll</c> in the game's source.</summary>
        float Roll { get; set; }
    }
}
