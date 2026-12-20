using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that lets the player lift an object and toss it up.
/// </summary>
/// <remarks>
/// <para>
/// The player stands at <see cref="StandPointerId"/> and works the lift, advancing their lifting animation at
/// <see cref="ProgressSpeed"/>. When it finishes, the object is tossed: it rises at <see cref="TossSpeed"/> until it is
/// <see cref="FinalPosition"/> above where it started, and the lift succeeds. A lift stopped before the toss drops
/// back to its start under <see cref="DropGravity"/>. With <see cref="Tilts"/> set, the object rotates instead of
/// rising.
/// </para>
/// <para>
/// <see cref="GameVersion.Incredibles"/> stores version 1 and <see cref="GameVersion.ROTU"/> version 2. Version 2
/// adds <see cref="TriggerId"/> and <see cref="StartsActive"/>, and drops <see cref="BackwardScriptId"/>,
/// <see cref="ButtonFrequency"/> and <see cref="SlipSpeed"/>: the lift never slips, and fails as soon as the player
/// stops working it. Each version writes only its own fields. A new instance is version 1: set
/// <see cref="Physical.IDynamicAsset.Version"/> to 2 for ROTU.
/// </para>
/// </remarks>
public sealed class InteractionLiftDynamicAsset() : DynamicAsset(DynamicKind.InteractionLift, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Trigger"/> the player starts the lift from.</summary>
    /// <remarks>Only in version 2.</remarks>
    public AssetId TriggerId { get; set; }

    /// <summary>Whether the lift can be started when the scene begins.</summary>
    /// <remarks>
    /// Only in version 2. The lift's <c>Activate</c> and <c>Deactivate</c> events change it, and succeeding
    /// deactivates the lift.
    /// </remarks>
    public bool StartsActive { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> that plays as the lift rises, if any.
    /// </summary>
    /// <remarks>
    /// It moves to 100 when the object is tossed. In version 1 it also moves with the lifting animation's progress, 0
    /// to 100, and jumps back as the lift slips or drops; in version 2 it jumps to 0 when the lift starts and after a
    /// drop.
    /// </remarks>
    public AssetId ForwardScriptId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.ProgressScript"/> that plays as the lift slips or drops
    /// back, if any.
    /// </summary>
    /// <remarks>
    /// Only in version 1. It follows the same progress as <see cref="ForwardScriptId"/>, moving where that one jumps.
    /// </remarks>
    public AssetId BackwardScriptId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the object lifted, a <see cref="AssetType.SimpleObject"/> or <see cref="AssetType.Platform"/>.</summary>
    public AssetId LiftObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the pointer dynamic the player stands at to lift.</summary>
    public AssetId StandPointerId { get; set; }

    /// <summary>The button presses a second the player must keep up to stop the lift slipping.</summary>
    /// <remarks>
    /// Only in version 1. The lift slips once 1 / <see cref="ButtonFrequency"/> seconds pass without a press; near 0,
    /// it never slips.
    /// </remarks>
    public float ButtonFrequency { get; set; }

    /// <summary>How fast the player's lifting animation advances while they work the lift, as a multiple of its own rate.</summary>
    public float ProgressSpeed { get; set; }

    /// <summary>How fast the lifting animation runs back while the lift slips, as a multiple of its own rate.</summary>
    /// <remarks>Only in version 1. Slipping back to the start fails the lift.</remarks>
    public float SlipSpeed { get; set; }

    /// <summary>How far the tossed object rises above its start, in degrees when <see cref="Tilts"/> is set.</summary>
    public float FinalPosition { get; set; }

    /// <summary>How fast the tossed object rises, per second, in degrees when <see cref="Tilts"/> is set.</summary>
    public float TossSpeed { get; set; }

    /// <summary>How fast a dropped object accelerates back to its start, per second squared, in degrees when <see cref="Tilts"/> is set.</summary>
    public float DropGravity { get; set; }

    /// <summary>Whether the object rotates up rather than rising.</summary>
    public bool Tilts { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InteractionLift"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 2),
    };

    /// <summary>Whether <paramref name="version"/> lays the lift out as ROTU does, behind an interaction's trigger.</summary>
    private static bool IsRevised(short version) => version >= 2;

    internal static void Read(InteractionLiftDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        bool revised = IsRevised(asset.Physical.Version);
        if (revised)
        {
            reader.ReadAssetId(asset, static (o, v) => o.TriggerId = v);
            reader.ReadByte(asset, static (o, v) => o.StartsActive = v != 0);
            reader.SkipPadding(3); // always zero
        }
        reader.ReadAssetId(asset, static (o, v) => o.ForwardScriptId = v);
        if (!revised)
            reader.ReadAssetId(asset, static (o, v) => o.BackwardScriptId = v);
        reader.ReadAssetId(asset, static (o, v) => o.LiftObjectId = v);
        reader.ReadAssetId(asset, static (o, v) => o.StandPointerId = v);
        if (!revised)
            reader.ReadSingle(asset, static (o, v) => o.ButtonFrequency = v);
        reader.ReadSingle(asset, static (o, v) => o.ProgressSpeed = v);
        if (!revised)
            reader.ReadSingle(asset, static (o, v) => o.SlipSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.FinalPosition = v);
        reader.ReadSingle(asset, static (o, v) => o.TossSpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.DropGravity = v);
        reader.ReadUInt32(asset, static (o, v) => o.Tilts = (v & 1) != 0);
    }

    internal static void Write(InteractionLiftDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        bool revised = IsRevised(asset.Physical.Version);
        if (revised)
        {
            writer.Write(asset.TriggerId);
            writer.Write((byte)(asset.StartsActive ? 1 : 0));
            writer.WriteZeros(3); // padding
        }
        writer.Write(asset.ForwardScriptId);
        if (!revised)
            writer.Write(asset.BackwardScriptId);
        writer.Write(asset.LiftObjectId);
        writer.Write(asset.StandPointerId);
        if (!revised)
            writer.Write(asset.ButtonFrequency);
        writer.Write(asset.ProgressSpeed);
        if (!revised)
            writer.Write(asset.SlipSpeed);
        writer.Write(asset.FinalPosition);
        writer.Write(asset.TossSpeed);
        writer.Write(asset.DropGravity);
        writer.Write(asset.Tilts ? 1u : 0u);
    }
}
