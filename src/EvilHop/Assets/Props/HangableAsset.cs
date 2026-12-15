using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EntityAsset"/> that hangs and swings from a pivot point above it, such as a
/// chandelier or vine. Not functional in <see cref="GameVersion.BFBB"/> - it displays its model but
/// does not swing or respond to being grabbed.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/HANG">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class HangableAsset() : EntityAsset(AssetType.Hangable, baseType: 0x17), IHasModel, Physical.IHangableAsset
{
    /// <summary>
    /// The vertical offset from <see cref="EntityAsset.Position"/> up to the pivot the object swings
    /// from.
    /// </summary>
    public float PivotOffset { get; set; }

    /// <summary>
    /// The length of the arm connecting the pivot to the hanging object.
    /// </summary>
    public float LeverArm { get; set; }

    /// <summary>
    /// The strength of gravity pulling the object back towards its resting position.
    /// </summary>
    public float Gravity { get; set; }

    /// <summary>
    /// How quickly the object accelerates while swinging.
    /// </summary>
    public float Accel { get; set; }

    /// <summary>
    /// How quickly the object's swing velocity decays over time.
    /// </summary>
    public float Decay { get; set; }

    /// <summary>
    /// The delay, in seconds, before the object can be grabbed again after being released.
    /// </summary>
    public float GrabDelay { get; set; }

    /// <summary>
    /// How quickly the object decelerates once it stops swinging.
    /// </summary>
    public float StopDecel { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHangableAsset Physical => this;

    private uint _hangFlags;
    uint Physical.IHangableAsset.HangFlags { get => _hangFlags; set => _hangFlags = value; }

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Hangable"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.ROTU,
    };

    internal static HangableAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new HangableAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        reader.ReadUInt32(asset, static (o, v) => o.Physical.HangFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.PivotOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.LeverArm = v);
        reader.ReadSingle(asset, static (o, v) => o.Gravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Accel = v);
        reader.ReadSingle(asset, static (o, v) => o.Decay = v);
        reader.ReadSingle(asset, static (o, v) => o.GrabDelay = v);
        reader.ReadSingle(asset, static (o, v) => o.StopDecel = v);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(HangableAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        writer.Write(asset.Physical.HangFlags);
        writer.Write(asset.PivotOffset);
        writer.Write(asset.LeverArm);
        writer.Write(asset.Gravity);
        writer.Write(asset.Accel);
        writer.Write(asset.Decay);
        writer.Write(asset.GrabDelay);
        writer.Write(asset.StopDecel);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HangableAsset"/>'s underlying values.
    /// </summary>
    public interface IHangableAsset : IEntityAsset
    {
        /// <summary>
        /// Unknown.
        /// </summary>
        uint HangFlags { get; set; }
    }
}
