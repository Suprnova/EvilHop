using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that tracks a mission or task's progression through its stages and
/// displays the corresponding <see cref="AssetType.Text"/>.
/// </summary>
public sealed class TaskBoxDynamicAsset() : DynamicAsset(DynamicKind.TaskBox, version: 2)
{
    /// <summary>
    /// Whether this task box sets its <see cref="BaseAsset.IsPersistent"/> flag.
    /// </summary>
    public bool MakesPersistent { get; set; }

    /// <summary>
    /// Whether the task box restarts at <see cref="TaskStage.Begin"/> once it completes.
    /// </summary>
    public bool Loop { get; set; }

    /// <summary>
    /// Whether the task box starts in its <see cref="TaskStage.Begin"/> stage rather than disabled.
    /// </summary>
    public bool StartsEnabled { get; set; }

    /// <summary>
    /// Whether the task box returns to <see cref="TaskStage.Description"/> after
    /// <see cref="TaskStage.Failure"/> instead of ending.
    /// </summary>
    public bool Retry { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="DynamicKind.TalkBox"/> that is stopped when this
    /// task box is told to stop talking.
    /// </summary>
    public AssetId TalkBoxId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="DynamicKind.TaskBox"/> that becomes current when
    /// this one completes.
    /// </summary>
    public AssetId NextTaskId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Text"/> shown at each
    /// <see cref="TaskStage"/>; <see cref="AssetId.None"/> if that stage is absent.
    /// </summary>
    /// <remarks>
    /// Always exactly 6 elements, indexed by <see cref="TaskStage"/>.
    /// </remarks>
    /// <exception cref="ArgumentException">The assigned value's length isn't 6.</exception>
    public ImmutableArray<AssetId> Stages
    {
        get;
        set => field = value.Length == 6
            ? value
            : throw new ArgumentException($"{nameof(Stages)} must contain exactly 6 elements.", nameof(value));
    } = [AssetId.None, AssetId.None, AssetId.None, AssetId.None, AssetId.None, AssetId.None];

    /// <summary>
    /// The layouts <see cref="DynamicKind.TaskBox"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 2),
        (GameVersion.Incredibles, 2),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(TaskBoxDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadByte(asset, static (o, v) => o.MakesPersistent = v != 0);
        reader.ReadByte(asset, static (o, v) => o.Loop = v != 0);
        reader.ReadByte(asset, static (o, v) => o.StartsEnabled = v != 0);
        reader.ReadByte(asset, static (o, v) => o.Retry = v != 0);
        reader.ReadAssetId(asset, static (o, v) => o.TalkBoxId = v);
        reader.ReadAssetId(asset, static (o, v) => o.NextTaskId = v);
        asset.Stages =
        [
            reader.ReadAssetId($"{nameof(Stages)}[0]"),
            reader.ReadAssetId($"{nameof(Stages)}[1]"),
            reader.ReadAssetId($"{nameof(Stages)}[2]"),
            reader.ReadAssetId($"{nameof(Stages)}[3]"),
            reader.ReadAssetId($"{nameof(Stages)}[4]"),
            reader.ReadAssetId($"{nameof(Stages)}[5]"),
        ];
    }

    internal static void Write(TaskBoxDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write((byte)(asset.MakesPersistent ? 1 : 0));
        writer.Write((byte)(asset.Loop ? 1 : 0));
        writer.Write((byte)(asset.StartsEnabled ? 1 : 0));
        writer.Write((byte)(asset.Retry ? 1 : 0));
        writer.Write(asset.TalkBoxId);
        writer.Write(asset.NextTaskId);
        foreach (var stage in asset.Stages)
            writer.Write(stage);
    }

    /// <summary>
    /// Identifies a stage in a <see cref="TaskBoxDynamicAsset"/>'s <see cref="Stages"/> array.
    /// </summary>
    public enum TaskStage
    {
        /// <summary>The initial stage when the task starts.</summary>
        Begin = 0,
        /// <summary>The task description stage.</summary>
        Description = 1,
        /// <summary>The reminder stage while the task is in progress.</summary>
        Reminder = 2,
        /// <summary>The stage shown when the task succeeds.</summary>
        Success = 3,
        /// <summary>The stage shown when the task fails.</summary>
        Failure = 4,
        /// <summary>The final stage when the task ends.</summary>
        End = 5,
    }
}
