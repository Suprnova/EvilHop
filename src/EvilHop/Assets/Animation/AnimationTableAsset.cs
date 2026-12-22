using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// Builds an <see cref="AssetType.NPC"/> (or similar entity)'s runtime animation table: a set of
/// named states, each mapping to one or more raw <see cref="AssetType.Animation"/> files.
/// </summary>
/// <remarks>
/// <para>
/// Each <see cref="File"/> references its raw animation data - and each
/// <see cref="State"/> its playback effects, if any - via offsets into a trailing pool
/// this type does not individually parse; see <see cref="Asset.GetUnparsedTail"/>.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/ATBL">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed partial class AnimationTableAsset() : Asset(AssetType.AnimationTable), Physical.IAnimationTableAsset
{
    /// <summary>
    /// Selects which game-specific "constructor" function builds this table's runtime
    /// <c>xAnimTable</c> - effectively which entity type this table belongs to.
    /// </summary>
    public uint ConstructFunc { get; set; }

    /// <summary>
    /// The raw <see cref="AssetType.Animation"/> ids <see cref="Files"/>' entries are built from.
    /// </summary>
    public Collection<AssetId> Raw { get; } = [];

    /// <summary>
    /// The table's animation files, each wrapping one or more of <see cref="Raw"/>'s entries.
    /// </summary>
    public Collection<File> Files { get; } = [];

    /// <summary>
    /// The table's named states, each playing one of <see cref="Files"/>' entries.
    /// </summary>
    public Collection<State> States { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IAnimationTableAsset Physical => this;

    private uint? _overriddenRawCount;
    uint Physical.IAnimationTableAsset.RawCount
    {
        get => _overriddenRawCount ?? (uint)Raw.Count;
        set => _overriddenRawCount = value == (uint)Raw.Count ? null : value;
    }

    private uint? _overriddenFileCount;
    uint Physical.IAnimationTableAsset.FileCount
    {
        get => _overriddenFileCount ?? (uint)Files.Count;
        set => _overriddenFileCount = value == (uint)Files.Count ? null : value;
    }

    private uint? _overriddenStateCount;
    uint Physical.IAnimationTableAsset.StateCount
    {
        get => _overriddenStateCount ?? (uint)States.Count;
        set => _overriddenStateCount = value == (uint)States.Count ? null : value;
    }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.AnimationTable"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
        GameVersion.BFBB,
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };
    internal static AnimationTableAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new AnimationTableAsset();
        AssetFields.Populate(asset, header, debug);

        reader.ReadUInt32(PhysicalPrefix + "Magic");
        uint rawCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.RawCount));
        uint fileCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.FileCount));
        uint stateCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.StateCount));
        reader.ReadUInt32(asset, static (o, v) => o.ConstructFunc = v);

        for (uint i = 0; i < rawCount; i++) asset.Raw.Add(reader.Element(nameof(asset.Raw), asset.Raw.Count).ReadAssetId());

        for (uint i = 0; i < fileCount; i++) using (reader.Field(nameof(asset.Files), asset.Files.Count)) asset.Files.Add(File.Read(reader, profile));

        for (uint i = 0; i < stateCount; i++) using (reader.Field(nameof(asset.States), asset.States.Count)) asset.States.Add(State.Read(reader, profile));

        asset.Physical.RawCount = rawCount;
        asset.Physical.FileCount = fileCount;
        asset.Physical.StateCount = stateCount;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(AnimationTableAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(0x4C425441u); // Magic
        writer.Write(asset.Physical.RawCount);
        writer.Write(asset.Physical.FileCount);
        writer.Write(asset.Physical.StateCount);
        writer.Write(asset.ConstructFunc);

        foreach (var id in asset.Raw) writer.Write(id);

        foreach (var file in asset.Files) File.Write(file, writer, profile);

        foreach (var state in asset.States) State.Write(state, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="AnimationTableAsset"/>'s underlying values.
    /// </summary>
    public interface IAnimationTableAsset : IAsset
    {
        /// <summary>
        /// The number of <see cref="AnimationTableAsset.Raw"/> ids stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.Raw"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint RawCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationTableAsset.Files"/> stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.Files"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint FileCount { get; set; }

        /// <summary>
        /// The number of <see cref="AnimationTableAsset.States"/> stored for this asset, read directly
        /// from its header.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.States"/>.Count exist, this field wins
        /// during serialization.
        /// </remarks>
        uint StateCount { get; set; }
    }
}
