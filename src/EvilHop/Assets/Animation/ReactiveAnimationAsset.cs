using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A table of "reactive" behaviors - models, animations, and sounds to swap to when something
/// touches, passes through, or sets fire to the objects that reference it.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/RANM">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class ReactiveAnimationAsset() : BaseAsset(AssetType.ReactiveAnimation, baseType: 0x00), Physical.IReactiveAnimationAsset
{
    /// <summary>
    /// The table's format version.
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// The table's rows, each describing one reactive behavior.
    /// </summary>
    public Collection<Row> Rows { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IReactiveAnimationAsset Physical => this;

    private int? _overriddenRowCount;
    int Physical.IReactiveAnimationAsset.RowCount
    {
        get => _overriddenRowCount ?? Rows.Count;
        set => _overriddenRowCount = value == Rows.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.ReactiveAnimation"/> is known to be read
    /// by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.TSSM,
        GameVersion.Incredibles,
    };

    internal static ReactiveAnimationAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new ReactiveAnimationAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadInt32(asset, static (o, v) => o.Version = v);
        int rowCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.RowCount));
        for (int i = 0; i < rowCount; i++) using (reader.Field(nameof(asset.Rows), asset.Rows.Count)) asset.Rows.Add(Row.Read(reader, profile));

        asset.Physical.RowCount = asset.Rows.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(ReactiveAnimationAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.Version);
        writer.Write(asset.Physical.RowCount);
        foreach (var row in asset.Rows) Row.Write(row, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="ReactiveAnimationAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IReactiveAnimationAsset : IBaseAsset
    {
        /// <summary>
        /// The number of <see cref="ReactiveAnimationAsset.Rows"/> stored for this asset, read directly
        /// from its leading row count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="ReactiveAnimationAsset.Rows"/>.Count exist, this field
        /// wins during serialization.
        /// </remarks>
        int RowCount { get; set; }
    }
}
