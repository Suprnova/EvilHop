using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that lets the player lift an object by pressing a button repeatedly.
/// </summary>
/// <remarks>
/// Only <see cref="GameVersion.Incredibles"/>' version 1 is typed. <see cref="GameVersion.ROTU"/>'s version 2 is
/// laid out differently (it starts with a <see cref="AssetType.Trigger"/> and has one float fewer), and with no names
/// for its fields it reads as a <see cref="GenericDynamicAsset"/>.
/// </remarks>
public sealed class InteractionLiftDynamicAsset()
    : DynamicAsset(DynamicKind.InteractionLift, version: 1), Physical.IInteractionLiftDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> run as the lift rises, if any.</summary>
    public AssetId ForwardScriptId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> run as the lift falls, if any.</summary>
    public AssetId BackwardScriptId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the object lifted, a <see cref="AssetType.SimpleObject"/>.</summary>
    public AssetId LiftObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the pointer dynamic the player stands at.</summary>
    public AssetId StandPointerId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IInteractionLiftDynamicAsset Physical => this;

    private float _buttonFrequency;
    float Physical.IInteractionLiftDynamicAsset.ButtonFrequency { get => _buttonFrequency; set => _buttonFrequency = value; }

    private float _progressSpeed;
    float Physical.IInteractionLiftDynamicAsset.ProgressSpeed { get => _progressSpeed; set => _progressSpeed = value; }

    private float _slipSpeed;
    float Physical.IInteractionLiftDynamicAsset.SlipSpeed { get => _slipSpeed; set => _slipSpeed = value; }

    private float _finalPosition;
    float Physical.IInteractionLiftDynamicAsset.FinalPosition { get => _finalPosition; set => _finalPosition = value; }

    private float _tossSpeed;
    float Physical.IInteractionLiftDynamicAsset.TossSpeed { get => _tossSpeed; set => _tossSpeed = value; }

    private float _dropGravity;
    float Physical.IInteractionLiftDynamicAsset.DropGravity { get => _dropGravity; set => _dropGravity = value; }

    private uint _liftFlags;
    uint Physical.IInteractionLiftDynamicAsset.LiftFlags { get => _liftFlags; set => _liftFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InteractionLift"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(InteractionLiftDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ForwardScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.BackwardScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.LiftObjectId = v);
        reader.ReadAssetId(asset, static (o, v) => o.StandPointerId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ButtonFrequency = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ProgressSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SlipSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FinalPosition = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TossSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DropGravity = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.LiftFlags = v);
    }

    internal static void Write(InteractionLiftDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.ForwardScriptId);
        writer.Write(asset.BackwardScriptId);
        writer.Write(asset.LiftObjectId);
        writer.Write(asset.StandPointerId);
        writer.Write(asset.Physical.ButtonFrequency);
        writer.Write(asset.Physical.ProgressSpeed);
        writer.Write(asset.Physical.SlipSpeed);
        writer.Write(asset.Physical.FinalPosition);
        writer.Write(asset.Physical.TossSpeed);
        writer.Write(asset.Physical.DropGravity);
        writer.Write(asset.Physical.LiftFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="InteractionLiftDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IInteractionLiftDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>buttonFreq</c> in the game's source.</summary>
        float ButtonFrequency { get; set; }

        /// <summary>Unknown. Named <c>progressSpeed</c> in the game's source.</summary>
        float ProgressSpeed { get; set; }

        /// <summary>Unknown. Named <c>slipSpeed</c> in the game's source.</summary>
        float SlipSpeed { get; set; }

        /// <summary>Unknown. Named <c>finalPos</c> in the game's source.</summary>
        float FinalPosition { get; set; }

        /// <summary>Unknown. Named <c>tossSpeed</c> in the game's source.</summary>
        float TossSpeed { get; set; }

        /// <summary>Unknown. Named <c>dropGravity</c> in the game's source.</summary>
        float DropGravity { get; set; }

        /// <summary>Unknown. Named <c>liftFlags</c> in the game's source.</summary>
        uint LiftFlags { get; set; }
    }
}
