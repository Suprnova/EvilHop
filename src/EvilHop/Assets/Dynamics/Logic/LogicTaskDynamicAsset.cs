using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that is one task of a mission.
/// </summary>
public sealed class LogicTaskDynamicAsset()
    : DynamicAsset(DynamicKind.LogicTask, version: 2), Physical.ILogicTaskDynamicAsset
{
    /// <summary>A task's availability, as <see cref="Physical.ILogicTaskDynamicAsset.InitialAvailability"/> stores it.</summary>
    public enum TaskAvailability : uint
    {
        /// <summary>Named <c>eTS_Unavailable</c> in the game's source.</summary>
        Unavailable = 0,

        /// <summary>Named <c>eTS_Available</c> in the game's source.</summary>
        Available = 1,
    }

    /// <summary>The number of slots in <see cref="Physical.ILogicTaskDynamicAsset.RequiredTaskIds"/>.</summary>
    public const int RequiredTaskSlots = 16;

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ILogicTaskDynamicAsset Physical => this;

    private AssetId _checkpointId;
    AssetId Physical.ILogicTaskDynamicAsset.CheckpointId { get => _checkpointId; set => _checkpointId = value; }

    private byte _required;
    byte Physical.ILogicTaskDynamicAsset.Required { get => _required; set => _required = value; }

    private TaskAvailability _initialAvailability;
    TaskAvailability Physical.ILogicTaskDynamicAsset.InitialAvailability { get => _initialAvailability; set => _initialAvailability = value; }

    private ImmutableArray<AssetId> _requiredTaskIds = [.. new AssetId[RequiredTaskSlots]];
    ImmutableArray<AssetId> Physical.ILogicTaskDynamicAsset.RequiredTaskIds
    {
        get => _requiredTaskIds;
        set => _requiredTaskIds = value.Length == RequiredTaskSlots
            ? value
            : throw new ArgumentException($"{nameof(Physical.RequiredTaskIds)} must contain exactly {RequiredTaskSlots} elements.");
    }

    /// <summary>
    /// The layouts <see cref="DynamicKind.LogicTask"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(LogicTaskDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.CheckpointId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Required = v);
        reader.SkipPadding(3); // always zero
        reader.ReadUInt32(asset, static (LogicTaskDynamicAsset o, TaskAvailability v) => o.Physical.InitialAvailability = v);
        asset.Physical.RequiredTaskIds = [.. Enumerable.Range(0, RequiredTaskSlots)
            .Select(i => reader.Element(PhysicalPrefix + nameof(asset.Physical.RequiredTaskIds), i).ReadAssetId())];
    }

    internal static void Write(LogicTaskDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.CheckpointId);
        writer.Write(asset.Physical.Required);
        writer.WriteZeros(3); // padding
        writer.Write((uint)asset.Physical.InitialAvailability);
        foreach (var id in asset.Physical.RequiredTaskIds)
            writer.Write(id);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="LogicTaskDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ILogicTaskDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>checkpointID</c> in the game's source.</summary>
        AssetId CheckpointId { get; set; }

        /// <summary>Unknown. Named <c>required</c> in the game's source.</summary>
        byte Required { get; set; }

        /// <summary>Unknown. Named <c>initialAvailability</c> in the game's source.</summary>
        LogicTaskDynamicAsset.TaskAvailability InitialAvailability { get; set; }

        /// <summary>Unknown. Named <c>requiredTask</c> in the game's source, an array of 16.</summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 16.</exception>
        ImmutableArray<AssetId> RequiredTaskIds { get; set; }
    }
}
