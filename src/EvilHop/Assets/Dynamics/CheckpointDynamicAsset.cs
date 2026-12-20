using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that marks a checkpoint the player restarts from.
/// </summary>
public sealed class CheckpointDynamicAsset()
    : DynamicAsset(DynamicKind.Checkpoint, version: 1), Physical.ICheckpointDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Trigger"/> that reaches the checkpoint, if any.</summary>
    public AssetId TriggerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Script"/> the checkpoint runs, if any.</summary>
    public AssetId ScriptId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Camera"/> or <see cref="AssetType.CameraCurve"/> the
    /// checkpoint uses, if any.
    /// </summary>
    public AssetId CameraId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the pointer dynamic Mr. Incredible restarts at, if any.</summary>
    public AssetId MrIncrediblePointerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the pointer dynamic Frozone restarts at, if any.</summary>
    public AssetId FrozonePointerId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICheckpointDynamicAsset Physical => this;

    private uint _number;
    uint Physical.ICheckpointDynamicAsset.Number { get => _number; set => _number = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Checkpoint"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(CheckpointDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Number = v);
        reader.ReadAssetId(asset, static (o, v) => o.TriggerId = v);
        reader.ReadAssetId(asset, static (o, v) => o.ScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.CameraId = v);
        reader.ReadAssetId(asset, static (o, v) => o.MrIncrediblePointerId = v);
        reader.ReadAssetId(asset, static (o, v) => o.FrozonePointerId = v);
    }

    internal static void Write(CheckpointDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Number);
        writer.Write(asset.TriggerId);
        writer.Write(asset.ScriptId);
        writer.Write(asset.CameraId);
        writer.Write(asset.MrIncrediblePointerId);
        writer.Write(asset.FrozonePointerId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CheckpointDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICheckpointDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>number</c> in the game's source.</summary>
        uint Number { get; set; }
    }
}
