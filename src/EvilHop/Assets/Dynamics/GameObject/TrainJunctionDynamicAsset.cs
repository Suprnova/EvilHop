using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that joins the spline a train car comes in on to the splines it can go out on.
/// </summary>
public sealed class TrainJunctionDynamicAsset()
    : DynamicAsset(DynamicKind.TrainJunction, version: 1), Physical.ITrainJunctionDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Spline"/> a car comes in on.</summary>
    public AssetId InSplineId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the first <see cref="AssetType.Spline"/> a car can go out on.</summary>
    public AssetId OutSpline1Id { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ITrainJunctionDynamicAsset Physical => this;

    private byte _inIsFromForward;
    byte Physical.ITrainJunctionDynamicAsset.InIsFromForward { get => _inIsFromForward; set => _inIsFromForward = value; }

    private byte _out1IsForward;
    byte Physical.ITrainJunctionDynamicAsset.Out1IsForward { get => _out1IsForward; set => _out1IsForward = value; }

    private AssetId _outSpline2Id;
    AssetId Physical.ITrainJunctionDynamicAsset.OutSpline2Id { get => _outSpline2Id; set => _outSpline2Id = value; }

    private byte _out2IsForward;
    byte Physical.ITrainJunctionDynamicAsset.Out2IsForward { get => _out2IsForward; set => _out2IsForward = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.TrainJunction"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(TrainJunctionDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.InSplineId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.InIsFromForward = v);
        reader.SkipPadding(3); // always zero
        reader.ReadAssetId(asset, static (o, v) => o.OutSpline1Id = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Out1IsForward = v);
        reader.SkipPadding(3); // always zero
        reader.ReadAssetId(asset, static (o, v) => o.Physical.OutSpline2Id = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Out2IsForward = v);
        reader.SkipPadding(3); // always zero
    }

    internal static void Write(TrainJunctionDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.InSplineId);
        writer.Write(asset.Physical.InIsFromForward);
        writer.WriteZeros(3); // padding
        writer.Write(asset.OutSpline1Id);
        writer.Write(asset.Physical.Out1IsForward);
        writer.WriteZeros(3); // padding
        writer.Write(asset.Physical.OutSpline2Id);
        writer.Write(asset.Physical.Out2IsForward);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="TrainJunctionDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ITrainJunctionDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>in_is_from_forward</c> in the game's source.</summary>
        byte InIsFromForward { get; set; }

        /// <summary>Unknown. Named <c>out1_is_forward</c> in the game's source.</summary>
        byte Out1IsForward { get; set; }

        /// <summary>The <see cref="AssetId"/> of the second <see cref="AssetType.Spline"/> a car can go out on.</summary>
        AssetId OutSpline2Id { get; set; }

        /// <summary>Unknown. Named <c>out2_is_forward</c> in the game's source.</summary>
        byte Out2IsForward { get; set; }
    }
}
