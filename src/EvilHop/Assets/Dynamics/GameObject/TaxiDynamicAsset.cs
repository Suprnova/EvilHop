using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a taxi stop that offers SpongeBob a ride through a portal.
/// </summary>
/// <remarks>
/// When the player stands at the stop, the taxi's talk box asks whether to ride. Accepting shows the taxi and plays
/// its animation, switches to its camera, then hides the player after <see cref="InvisibleDelay"/> and sends them
/// through the portal after <see cref="PortalDelay"/>. A player other than SpongeBob is shown a warning instead.
/// </remarks>
public sealed class TaxiDynamicAsset() : DynamicAsset(DynamicKind.Taxi, version: 1)
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the stop stands at.
    /// </summary>
    /// <remarks>
    /// The player is at the stop inside an upright cylinder 5 units tall at the marker, 1.3 units in radius, widening
    /// to 2.5 once the conversation starts.
    /// </remarks>
    public AssetId MarkerId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Camera"/> switched to as the taxi leaves.
    /// </summary>
    public AssetId CameraId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Portal"/> that teleports the player.
    /// </summary>
    public AssetId PortalId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="DynamicKind.TalkBox"/> that asks the player to ride.
    /// </summary>
    public AssetId TalkBoxId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Text"/> the talk box shows SpongeBob.
    /// </summary>
    public AssetId TextId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the taxi itself, a <see cref="AssetType.SimpleObject"/> made visible and
    /// animated when the player accepts.
    /// </summary>
    public AssetId TaxiId { get; set; }

    /// <summary>
    /// The seconds from the player accepting until they are hidden.
    /// </summary>
    public float InvisibleDelay { get; set; }

    /// <summary>
    /// The seconds from the player accepting until the portal teleports them.
    /// </summary>
    public float PortalDelay { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Taxi"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
    };

    internal static void Read(TaxiDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.MarkerId = v);
        reader.ReadAssetId(asset, static (o, v) => o.CameraId = v);
        reader.ReadAssetId(asset, static (o, v) => o.PortalId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TalkBoxId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TaxiId = v);
        reader.ReadSingle(asset, static (o, v) => o.InvisibleDelay = v);
        reader.ReadSingle(asset, static (o, v) => o.PortalDelay = v);
    }

    internal static void Write(TaxiDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.MarkerId);
        writer.Write(asset.CameraId);
        writer.Write(asset.PortalId);
        writer.Write(asset.TalkBoxId);
        writer.Write(asset.TextId);
        writer.Write(asset.TaxiId);
        writer.Write(asset.InvisibleDelay);
        writer.Write(asset.PortalDelay);
    }
}
