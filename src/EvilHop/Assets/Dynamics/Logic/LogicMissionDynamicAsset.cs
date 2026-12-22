using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that is a mission, made of <see cref="LogicTaskDynamicAsset"/>s.
/// </summary>
public sealed class LogicMissionDynamicAsset()
    : DynamicAsset(DynamicKind.LogicMission, version: 2), Physical.ILogicMissionDynamicAsset
{
    /// <summary>A mission's status, as <see cref="Physical.ILogicMissionDynamicAsset.InitialLockStatus"/> stores it.</summary>
    public enum MissionStatus : uint
    {
        /// <summary>Named <c>eMS_Locked</c> in the game's source.</summary>
        Locked = 0,

        /// <summary>Named <c>eMS_Unlocked</c> in the game's source.</summary>
        Unlocked = 1,

        /// <summary>Named <c>eMS_Completed</c> in the game's source.</summary>
        Completed = 2,
    }

    /// <summary>The number of slots in <see cref="TaskIds"/>.</summary>
    public const int TaskSlots = 16;

    /// <summary>The number of slots in <see cref="Physical.ILogicMissionDynamicAsset.RequiredMissionIds"/>.</summary>
    public const int RequiredMissionSlots = 4;

    /// <summary>
    /// The mission's 16 task slots, each the <see cref="AssetId"/> of a <see cref="LogicTaskDynamicAsset"/>. An unused
    /// slot is <see cref="AssetId.None"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The assigned value's length isn't 16.</exception>
    public ImmutableArray<AssetId> TaskIds
    {
        get;
        set => field = value.Length == TaskSlots
            ? value
            : throw new ArgumentException($"{nameof(TaskIds)} must contain exactly {TaskSlots} elements.", nameof(value));
    } = [.. new AssetId[TaskSlots]];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ILogicMissionDynamicAsset Physical => this;

    private ImmutableArray<AssetId> _requiredMissionIds = [.. new AssetId[RequiredMissionSlots]];
    ImmutableArray<AssetId> Physical.ILogicMissionDynamicAsset.RequiredMissionIds
    {
        get => _requiredMissionIds;
        set => _requiredMissionIds = value.Length == RequiredMissionSlots
            ? value
            : throw new ArgumentException($"{nameof(Physical.RequiredMissionIds)} must contain exactly {RequiredMissionSlots} elements.");
    }

    private MissionStatus _initialLockStatus;
    MissionStatus Physical.ILogicMissionDynamicAsset.InitialLockStatus { get => _initialLockStatus; set => _initialLockStatus = value; }

    private byte _onceOnly;
    byte Physical.ILogicMissionDynamicAsset.OnceOnly { get => _onceOnly; set => _onceOnly = value; }

    private byte _loadInSlot;
    byte Physical.ILogicMissionDynamicAsset.LoadInSlot { get => _loadInSlot; set => _loadInSlot = value; }

    private AssetId _externalLoadId;
    AssetId Physical.ILogicMissionDynamicAsset.ExternalLoadId { get => _externalLoadId; set => _externalLoadId = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.LogicMission"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(LogicMissionDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        asset.Physical.RequiredMissionIds = [.. Enumerable.Range(0, RequiredMissionSlots)
            .Select(i => reader.Element(PhysicalPrefix + nameof(asset.Physical.RequiredMissionIds), i).ReadAssetId())];
        reader.ReadUInt32(asset, static (LogicMissionDynamicAsset o, MissionStatus v) => o.Physical.InitialLockStatus = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.OnceOnly = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.LoadInSlot = v);
        reader.SkipPadding(2); // always zero
        asset.TaskIds = [.. Enumerable.Range(0, TaskSlots).Select(i => reader.Element(nameof(asset.TaskIds), i).ReadAssetId())];
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ExternalLoadId = v);
    }

    internal static void Write(LogicMissionDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        foreach (var id in asset.Physical.RequiredMissionIds)
            writer.Write(id);
        writer.Write((uint)asset.Physical.InitialLockStatus);
        writer.Write(asset.Physical.OnceOnly);
        writer.Write(asset.Physical.LoadInSlot);
        writer.WriteZeros(2); // padding
        foreach (var id in asset.TaskIds)
            writer.Write(id);
        writer.Write(asset.Physical.ExternalLoadId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="LogicMissionDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ILogicMissionDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>requiredMission</c> in the game's source, an array of 4.</summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 4.</exception>
        ImmutableArray<AssetId> RequiredMissionIds { get; set; }

        /// <summary>Unknown. Named <c>initialLockStatus</c> in the game's source.</summary>
        LogicMissionDynamicAsset.MissionStatus InitialLockStatus { get; set; }

        /// <summary>Unknown. Named <c>onceOnly</c> in the game's source.</summary>
        byte OnceOnly { get; set; }

        /// <summary>Unknown. Named <c>loadInSlot</c> in the game's source.</summary>
        byte LoadInSlot { get; set; }

        /// <summary>Unknown. Named <c>externalLoadID</c> in the game's source.</summary>
        AssetId ExternalLoadId { get; set; }
    }
}
