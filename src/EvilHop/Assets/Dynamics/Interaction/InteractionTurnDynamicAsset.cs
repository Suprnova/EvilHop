using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that lets the player turn an object in steps.
/// </summary>
public sealed class InteractionTurnDynamicAsset()
    : DynamicAsset(DynamicKind.InteractionTurn, version: 1), Physical.IInteractionTurnDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> run as the object turns forward, if any.</summary>
    public AssetId ForwardScriptId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> run as the object turns back, if any.</summary>
    public AssetId BackwardScriptId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the object turned, a <see cref="AssetType.SimpleObject"/>.</summary>
    public AssetId TurnObjectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IInteractionTurnDynamicAsset Physical => this;

    private float _increment;
    float Physical.IInteractionTurnDynamicAsset.Increment { get => _increment; set => _increment = value; }

    private float _turnRate;
    float Physical.IInteractionTurnDynamicAsset.TurnRate { get => _turnRate; set => _turnRate = value; }

    private float _restoreRate;
    float Physical.IInteractionTurnDynamicAsset.RestoreRate { get => _restoreRate; set => _restoreRate = value; }

    private int _goalIncrement;
    int Physical.IInteractionTurnDynamicAsset.GoalIncrement { get => _goalIncrement; set => _goalIncrement = value; }

    private int _minIncrement;
    int Physical.IInteractionTurnDynamicAsset.MinIncrement { get => _minIncrement; set => _minIncrement = value; }

    private int _maxIncrement;
    int Physical.IInteractionTurnDynamicAsset.MaxIncrement { get => _maxIncrement; set => _maxIncrement = value; }

    private uint _turnFlags;
    uint Physical.IInteractionTurnDynamicAsset.TurnFlags { get => _turnFlags; set => _turnFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InteractionTurn"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(InteractionTurnDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ForwardScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.BackwardScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TurnObjectId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Increment = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TurnRate = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RestoreRate = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.GoalIncrement = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.MinIncrement = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.MaxIncrement = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TurnFlags = v);
    }

    internal static void Write(InteractionTurnDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.ForwardScriptId);
        writer.Write(asset.BackwardScriptId);
        writer.Write(asset.TurnObjectId);
        writer.Write(asset.Physical.Increment);
        writer.Write(asset.Physical.TurnRate);
        writer.Write(asset.Physical.RestoreRate);
        writer.Write(asset.Physical.GoalIncrement);
        writer.Write(asset.Physical.MinIncrement);
        writer.Write(asset.Physical.MaxIncrement);
        writer.Write(asset.Physical.TurnFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="InteractionTurnDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IInteractionTurnDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>increment</c> in the game's source.</summary>
        float Increment { get; set; }

        /// <summary>Unknown. Named <c>turnRate</c> in the game's source.</summary>
        float TurnRate { get; set; }

        /// <summary>Unknown. Named <c>restoreRate</c> in the game's source.</summary>
        float RestoreRate { get; set; }

        /// <summary>Unknown. Named <c>goalIncrement</c> in the game's source.</summary>
        int GoalIncrement { get; set; }

        /// <summary>Unknown. Named <c>minIncrement</c> in the game's source.</summary>
        int MinIncrement { get; set; }

        /// <summary>Unknown. Named <c>maxIncrement</c> in the game's source.</summary>
        int MaxIncrement { get; set; }

        /// <summary>Unknown. Named <c>turnFlags</c> in the game's source.</summary>
        uint TurnFlags { get; set; }
    }
}
