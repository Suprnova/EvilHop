using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a bus stop that switches the active player character.
/// </summary>
public sealed class BusStopDynamicAsset() : DynamicAsset(DynamicKind.BusStop, version: 2), Physical.IBusStopDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> associated with this bus stop.
    /// </summary>
    public AssetId MarkerId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Camera"/> used by this bus stop.
    /// </summary>
    public AssetId CameraId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the bus entity associated with this bus stop.
    /// </summary>
    public AssetId BusId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBusStopDynamicAsset Physical => this;

    private uint _character;
    uint Physical.IBusStopDynamicAsset.Character { get => _character; set => _character = value; }

    private float _delay;
    float Physical.IBusStopDynamicAsset.Delay { get => _delay; set => _delay = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BusStop"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 2),
        (GameVersion.TSSM, 2),
    };

    internal static void Read(BusStopDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.MarkerId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Character = v);
        reader.ReadAssetId(asset, static (o, v) => o.CameraId = v);
        reader.ReadAssetId(asset, static (o, v) => o.BusId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Delay = v);
    }

    internal static void Write(BusStopDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.MarkerId);
        writer.Write(asset.Physical.Character);
        writer.Write(asset.CameraId);
        writer.Write(asset.BusId);
        writer.Write(asset.Physical.Delay);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BusStopDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IBusStopDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>character</c> in the game's source.</summary>
        uint Character { get; set; }

        /// <summary>Unknown. Named <c>delay</c> in the game's source.</summary>
        float Delay { get; set; }
    }
}
