using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Frozen;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EvilHop.Assets;

/// <summary>
/// Owns an <see cref="Archive"/>'s assets for the duration of a scope. Opening one detaches the
/// blocks that describe assets from the block tree and parses them into <see cref="Layer"/>s of
/// <see cref="Asset"/>s; committing rebuilds those blocks and reattaches them.
/// </summary>
/// <remarks>
/// <para>The following blocks are locked and unavailable from <see cref="Archive"/> while open:</para>
/// <list type="bullet">
/// <item><see cref="Dictionary"/></item>
/// <item><see cref="AssetTable"/></item>
/// <item><see cref="LayerTable"/></item>
/// <item><see cref="AssetStream"/></item>
/// <item><see cref="StreamData"/></item>
/// </list>
/// </remarks>
public sealed class AssetSession : IDisposable
{
    /// <summary>The archive's <see cref="Layer"/>s, in the order they are listed on disk.</summary>
    public IReadOnlyList<Layer> Layers => _layers;
    private readonly List<Layer> _layers;

    /// <summary>
    /// Creates an empty <see cref="Layer"/> of the given <paramref name="type"/> and places it in
    /// <see cref="Layers"/>, directly after the last layer that shares its type, or at the end when
    /// there is none.
    /// </summary>
    /// <param name="type">The <see cref="LayerType"/> the new layer carries.</param>
    /// <returns>The new <see cref="Layer"/>, ready to <see cref="Layer.Add"/> assets to.</returns>
    /// <remarks>
    /// Placing rather than appending is what keeps same-type layers adjacent, which is how every
    /// N100F and Battle for Bikini Bottom archive stores them. Layers read from disk are never
    /// regrouped to match - from The SpongeBob SquarePants Movie on, a run of <see cref="LayerType.BSP"/>
    /// layers is followed by the <see cref="LayerType.JSPInfo"/> describing it and that pairing
    /// repeats, so regrouping an archive by type would both break byte-exact round-tripping and
    /// separate a <c>JSPInfo</c> from the layers it belongs to. To choose the position yourself, use
    /// <see cref="InsertLayer"/>.
    /// </remarks>
    public Layer CreateLayer(LayerType type)
    {
        int last = _layers.FindLastIndex(existing => existing.Type == type);
        return InsertLayer(last < 0 ? _layers.Count : last + 1, type);
    }

    /// <summary>
    /// Creates an empty <see cref="Layer"/> of the given <paramref name="type"/> at
    /// <paramref name="index"/> in <see cref="Layers"/>, moving the layers from there on back by one.
    /// </summary>
    /// <param name="index">The new layer's position, up to and including the number of layers to add it at the end.</param>
    /// <param name="type">The <see cref="LayerType"/> the new layer carries.</param>
    /// <returns>The new <see cref="Layer"/>, ready to <see cref="Layer.Add"/> assets to.</returns>
    /// <remarks>
    /// The position is the caller's choice and nothing is regrouped around it. Keeping the order the
    /// games' own archives follow, which <see cref="CreateLayer"/> describes, is up to the caller, and
    /// so is keeping a <see cref="LayerType.JSPInfo"/> after its <see cref="LayerType.BSP"/> layers. The
    /// same goes for <see cref="MoveLayer"/> and <see cref="RemoveLayer"/>. All of them keep the
    /// archive's <see cref="HIPB.LayerNames"/>, if it has any, with the layers they name.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index"/> is negative or above the number of layers.
    /// </exception>
    public Layer InsertLayer(int index, LayerType type)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, _layers.Count);

        var layer = new Layer { Type = type };
        _layers.Insert(index, layer);
        ReindexLayerNames(at => at >= index ? at + 1 : at);
        return layer;
    }

    /// <summary>
    /// Removes <paramref name="layer"/> from <see cref="Layers"/>, and the assets in it from the archive.
    /// </summary>
    /// <param name="layer">The <see cref="Layer"/> to remove.</param>
    /// <returns><see langword="true"/> if <paramref name="layer"/> was present, otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// The removed layer keeps its assets. To keep one in the archive, <see cref="Layer.Remove"/> it
    /// from this layer and <see cref="Layer.Add"/> it to another, before or after removing the layer.
    /// </remarks>
    public bool RemoveLayer(Layer layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        int index = _layers.IndexOf(layer);
        if (index < 0) return false;

        _layers.RemoveAt(index);
        ReindexLayerNames(at => at == index ? null : at > index ? at - 1 : at);
        return true;
    }

    /// <summary>
    /// Moves <paramref name="layer"/> to <paramref name="index"/> in <see cref="Layers"/>, shifting the
    /// layers between its old and new positions by one.
    /// </summary>
    /// <param name="layer">The <see cref="Layer"/> to move.</param>
    /// <param name="index">The position <paramref name="layer"/> has once moved.</param>
    /// <exception cref="ArgumentException"><paramref name="layer"/> isn't one of <see cref="Layers"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index"/> is negative, or not below the number of layers.
    /// </exception>
    public void MoveLayer(Layer layer, int index)
    {
        ArgumentNullException.ThrowIfNull(layer);
        int from = _layers.IndexOf(layer);
        if (from < 0) throw new ArgumentException("Layer doesn't belong to this session.", nameof(layer));
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _layers.Count);
        if (from == index) return;

        _layers.RemoveAt(from);
        _layers.Insert(index, layer);
        ReindexLayerNames(at =>
            at == from ? index
            : at > from && at <= index ? at - 1
            : at < from && at >= index ? at + 1
            : at);
    }

    /// <summary>
    /// Moves each of the archive's <see cref="HIPB.LayerNames"/> to the position
    /// <paramref name="reindex"/> gives for its current one, dropping it for <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// Names keep the order they are listed in, which is the order they are written in. Once the
    /// session has committed, its layers are no longer the archive's, so the names are left alone.
    /// </remarks>
    private void ReindexLayerNames(Func<int, int?> reindex)
    {
        if (_committed) return;

        foreach (var hipb in _archive.Roots.OfType<HIPB>())
        {
            var names = hipb.LayerNames.ToArray();
            hipb.LayerNames.Clear();
            foreach (var (at, name) in names)
                if (reindex(at) is { } index) hipb.LayerNames[index] = name;
        }
    }

    /// <summary>
    /// Problems encountered while opening. An asset that fails to parse degrades to its untyped form
    /// and is reported here rather than throwing.
    /// </summary>
    public IReadOnlyList<AssetDiagnostic> Diagnostics => _diagnostics;
    private readonly List<AssetDiagnostic> _diagnostics;

    /// <summary>
    /// The assets whose bytes differ from what they were at open, calculated via the session's checksum.
    /// </summary>
    public IReadOnlyList<AssetId> ChangedAssets { get; private set; } = [];

    private readonly Archive _archive;
    private readonly FormatProfile _profile;
    private readonly Platform _platform;
    private readonly Package _package;
    private readonly Dictionary _dictionary;
    private readonly AssetStream _stream;
    private readonly StreamData _streamData;
    private readonly uint _assetInfValue;
    private readonly uint _layerInfValue;
    private readonly byte _fillByte;
    private readonly bool _hadPaddingAmountField;
    private readonly List<AssetId> _originalAtocOrder;
    private readonly bool _originalAtocWasSorted;
    private readonly Dictionary<AssetId, uint> _openChecksums;
    private readonly Dictionary<(AssetId Before, AssetId After), byte[]> _capturedGaps;
    private readonly Dictionary<AssetId, uint> _originalZeroSizeOffsets;
    private HashSet<AssetId> _changedLookup = [];
    private bool _committed;

    /// <summary>The blocks this session was opened against.</summary>
    private readonly record struct SessionTarget(Archive Archive, FormatProfile Profile, Platform Platform, Package Package, Dictionary Dictionary, AssetStream Stream, StreamData StreamData);

    /// <summary>
    /// Scalars captured while opening, before the blocks that carried them are detached or cleared.
    /// </summary>
    private readonly record struct CapturedValues(uint AssetInfValue, uint LayerInfValue, byte FillByte, bool HadPaddingAmountField);

    /// <summary>
    /// State captured at open: what changed by the time of commit, and values with no computable
    /// rule that must simply be replayed.
    /// </summary>
    private readonly record struct ChangeTracking(
        List<AssetId> OriginalAtocOrder,
        Dictionary<AssetId, uint> OpenChecksums,
        Dictionary<(AssetId Before, AssetId After), byte[]> CapturedGaps,
        Dictionary<AssetId, uint> OriginalZeroSizeOffsets);

    private AssetSession(SessionTarget target, CapturedValues captured, AssetRead read, ChangeTracking changeTracking)
    {
        _layers = read.Layers;
        _diagnostics = read.Diagnostics;
        _archive = target.Archive;
        _profile = target.Profile;
        _platform = target.Platform;
        _package = target.Package;
        _dictionary = target.Dictionary;
        _stream = target.Stream;
        _streamData = target.StreamData;
        _assetInfValue = captured.AssetInfValue;
        _layerInfValue = captured.LayerInfValue;
        _fillByte = captured.FillByte;
        _hadPaddingAmountField = captured.HadPaddingAmountField;
        _originalAtocOrder = changeTracking.OriginalAtocOrder;
        _originalAtocWasSorted = IsSorted(_originalAtocOrder);
        _openChecksums = changeTracking.OpenChecksums;
        _capturedGaps = changeTracking.CapturedGaps;
        _originalZeroSizeOffsets = changeTracking.OriginalZeroSizeOffsets;
    }

    /// <summary>
    /// The fill byte assumed when an archive carries no padding to sample one from.
    /// </summary>
    private const byte DefaultFillByte = 0x33;

    /// <summary>
    /// The alignment assumed for an asset that declares a non-positive one, except the types in
    /// <see cref="WideAlignmentTypes"/> and <see cref="StreamingAlignmentTypes"/> - see
    /// <see cref="DefaultAlignmentFor"/>.
    /// </summary>
    private const uint DefaultAlignment = 16;

    /// <summary>
    /// The alignment <see cref="WideAlignmentTypes"/> default to on every platform, and
    /// <see cref="StreamingAlignmentTypes"/> default to off <see cref="Platform.GameCube"/>.
    /// </summary>
    private const uint WideDefaultAlignment = 2048;

    /// <summary>
    /// The alignment <see cref="StreamingAlignmentTypes"/> default to on <see cref="Platform.GameCube"/>.
    /// </summary>
    private const uint GameCubeStreamingAlignment = 32;

    /// <summary>
    /// Types that default to <see cref="WideDefaultAlignment"/> on every platform when their own
    /// declared alignment is non-positive - the wiki puts them at "at least 128" instead.
    /// </summary>
    private static readonly FrozenSet<AssetType> WideAlignmentTypes =
        [AssetType.ReactiveAnimation, AssetType.PickupTypes, AssetType.ThrowableTable];

    /// <summary>
    /// Types that default to <see cref="GameCubeStreamingAlignment"/> on GameCube and
    /// <see cref="WideDefaultAlignment"/> elsewhere when their own declared alignment is non-positive -
    /// plausibly for optical-disc sector-aligned streaming reads, which GameCube discs don't need. The
    /// wiki puts them all at 32 regardless of platform.
    /// </summary>
    private static readonly FrozenSet<AssetType> StreamingAlignmentTypes =
        [AssetType.BinkVideo, AssetType.CutsceneTable, AssetType.StreamingTexture, AssetType.Wireframe];

    /// <summary>
    /// The alignment to use for <paramref name="type"/> when its own declared alignment is
    /// non-positive, on <paramref name="platform"/>.
    /// </summary>
    private static uint DefaultAlignmentFor(AssetType type, Platform platform)
    {
        if (WideAlignmentTypes.Contains(type)) return WideDefaultAlignment;
        if (StreamingAlignmentTypes.Contains(type))
            return platform == Platform.GameCube ? GameCubeStreamingAlignment : WideDefaultAlignment;
        return DefaultAlignment;
    }

    /// <summary>
    /// The boundary <see cref="StreamData"/>'s data begins on.
    /// </summary>
    private static uint DataAlignmentFor(Platform platform) => platform == Platform.GameCube ? 32u : 2048u;

    /// <summary>
    /// Opens <paramref name="archive"/>'s assets under its serializer's profile, with
    /// <paramref name="supplied"/> filling in a platform the profile doesn't state.
    /// </summary>
    internal static AssetSession Open(Archive archive, Platform? supplied)
    {
        var profile = AssetReader.ResolveProfile(archive, supplied);
        var read = AssetReader.Read(archive, profile);

        var package = archive.Roots.OfType<Package>().Single();
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var stream = archive.Roots.OfType<AssetStream>().Single();
        var assetTable = dictionary.AssetTable;
        var layerTable = dictionary.LayerTable;
        var streamData = stream.Data;
        byte fillByte = streamData.Padding.Length > 0 ? streamData.Padding[0] : DefaultFillByte;

        var session = new AssetSession(
            new SessionTarget(archive, profile, profile.Platform!.Value, package, dictionary, stream, streamData),
            new CapturedValues(
                assetTable.Inf.Value,
                layerTable.Inf.Value,
                fillByte,
                // The reader always tries to parse PaddingAmount when 4+ bytes are available, so a
                // no-field archive's fill bytes get parsed as one anyway. Comparing the parsed value
                // against the padding actually read is what tells a real field from a false one.
                streamData.PaddingAmount == (uint?)streamData.Padding.Length),
            read,
            new ChangeTracking(
                [.. read.Placements.Select(p => p.Id)],
                read.Checksums,
                CaptureGaps(read.Placements, read.Data, read.DataStart, fillByte),
                CaptureZeroSizeOffsets(read.Placements)));

        assetTable.LockFields();
        layerTable.LockFields();

        dictionary.AssetTable = null!;
        dictionary.LayerTable = null!;
        dictionary.LockFields();

        streamData.Data = [];
        stream.LockFields();

        archive.OpenSession = session;
        return session;
    }

    /// <summary>
    /// Captures every zero-size asset's <c>Offset</c> as read, for <see cref="BuildData"/> to replay.
    /// </summary>
    private static Dictionary<AssetId, uint> CaptureZeroSizeOffsets(List<AssetPlacement> placements)
    {
        var offsets = new Dictionary<AssetId, uint>();
        foreach (var placement in placements.Where(p => p.Size == 0))
            offsets[placement.Id] = placement.Offset;
        return offsets;
    }

    /// <summary>
    /// Captures the bytes between each pair of assets adjacent in the data, for
    /// <see cref="GapFor"/> to replay, but for a gap of nothing but <paramref name="fillByte"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A gap missing from the result is written as fill, so one that is only fill is the same left
    /// out, and an archive's gaps nearly all are.
    /// </para>
    /// <para>
    /// An asset's end is summed in 64 bits: an <c>Offset</c> and <c>Size</c> that wrap in 32 would
    /// put its end back at the data's start, and each such pair would copy the whole data again. Summed
    /// whole, every gap starts past the asset before it ends, so no two gaps overlap and they hold no
    /// more than the data between them.
    /// </para>
    /// </remarks>
    internal static Dictionary<(AssetId Before, AssetId After), byte[]> CaptureGaps(
        List<AssetPlacement> placements, byte[] data, long dataStart, byte fillByte)
    {
        var gaps = new Dictionary<(AssetId Before, AssetId After), byte[]>();
        var all = CollectionsMarshal.AsSpan(placements);
        int[]? order = OffsetOrder(all);
        for (int i = 0; i < all.Length - 1; i++)
        {
            ref readonly var before = ref all[order is null ? i : order[i]];
            ref readonly var after = ref all[order is null ? i + 1 : order[i + 1]];
            long gapStart = (long)before.Offset + before.Size;
            if (after.Offset <= gapStart) continue;

            // gapStart is below the next offset here, so it fits a uint.
            uint gapSize = (uint)(after.Offset - gapStart);
            if (!AssetReader.TryGetRange(dataStart, data.Length, (uint)gapStart, gapSize, out var range)) continue;

            var gap = data.AsSpan(range);
            if (gap.ContainsAnyExcept(fillByte)) gaps[(before.Id, after.Id)] = gap.ToArray();
        }

        return gaps;
    }

    /// <summary>
    /// The indices of <paramref name="placements"/> by <c>Offset</c>, those at the same one in their
    /// order: <see langword="null"/> when they are already in that order, as an archive's usually are.
    /// </summary>
    private static int[]? OffsetOrder(ReadOnlySpan<AssetPlacement> placements)
    {
        int i = 1;
        while (i < placements.Length && placements[i - 1].Offset <= placements[i].Offset) i++;
        if (i >= placements.Length) return null;

        // Each key is the offset over the index, so sorting them is sorting by offset, ties in order.
        var keys = new ulong[placements.Length];
        for (int k = 0; k < keys.Length; k++) keys[k] = ((ulong)placements[k].Offset << 32) | (uint)k;
        Array.Sort(keys);

        var order = new int[keys.Length];
        for (int k = 0; k < order.Length; k++) order[k] = (int)(uint)keys[k];
        return order;
    }

    /// <summary>
    /// The largest <see cref="Physical.IAsset.Alignment"/> <see cref="Commit"/> lays an asset out to.
    /// </summary>
    /// <remarks>
    /// EvilHop's limit, not the format's: the padding in front of an asset runs up to its alignment
    /// less one, so an alignment an archive declares would otherwise decide how much memory a commit
    /// allocates. Official archives never declare more than 2048.
    /// </remarks>
    public const int MaxAlignment = 64 * 1024;

    /// <summary>
    /// Rebuilds <see cref="AssetTable"/>, <see cref="LayerTable"/>, and <see cref="StreamData"/>
    /// from the current assets and reattaches them. Calling this twice is a no-op the second time.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// An asset's <see cref="Physical.IAsset.Alignment"/> is above <see cref="MaxAlignment"/>.
    /// Nothing is committed, and the session stays open: lower it and commit again.
    /// </exception>
    public void Commit()
    {
        if (_committed) return;
        ThrowIfAlignmentUnsupported();
        _committed = true;
        _archive.OpenSession = null;

        int count = 0;
        foreach (var layer in _layers) count += layer.Assets.Count;
        var ordered = new List<Asset>(count);
        foreach (var layer in _layers) ordered.AddRange(layer.Assets);

        // Each asset's bytes, checksum and header by its place in ordered, not by its ID: nothing stops
        // two assets sharing an ID, and each is written as itself.
        var serialized = new ReadOnlyMemory<byte>[count];
        var checksums = new uint[count];

        using var stream = new FreshBufferStream();
        using var writer = new EndianWriter(stream, _profile.Endianness, leaveOpen: true);
        for (int i = 0; i < count; i++)
        {
            var asset = ordered[i];
            if (AssetCodecs.VerbatimPayloadOf(asset) is { } payload)
            {
                // Payloads are most of the data, and one left as it was opened or last committed keeps its hash.
                serialized[i] = payload;
                checksums[i] = ((PayloadAsset)asset).DataChecksum;
            }
            else
            {
                serialized[i] = Serialize(asset, stream, writer);
                checksums[i] = Crc32Mpeg2.Compute(serialized[i].Span);
            }
            asset.LastSize = serialized[i].Length;
        }

        // An ID is changed when any asset that has it differs from what that ID's asset was at open.
        var changed = new List<AssetId>();
        var changedLookup = new HashSet<AssetId>();
        for (int i = 0; i < count; i++)
        {
            var id = ordered[i].Id;
            if ((!_openChecksums.TryGetValue(id, out uint open) || open != checksums[i]) && changedLookup.Add(id))
                changed.Add(id);
        }
        ChangedAssets = changed;
        _changedLookup = changedLookup;

        // Only the derived baseline moves. An asset carrying an override keeps writing it, which is
        // how an archive that shipped a wrong checksum reproduces one.
        for (int i = 0; i < count; i++)
            ordered[i].ComputedChecksum = checksums[i];

        var headers = BuildHeaders(ordered, serialized);
        var assetTable = BuildAssetTable(ordered, headers);
        var layerTable = BuildLayerTable();

        _dictionary.UnlockFields();
        _dictionary.AssetTable = assetTable;
        _dictionary.LayerTable = layerTable;

        _stream.UnlockFields();
        _streamData.PaddingAmount = null;
        _streamData.Padding = [];
        _streamData.Data = [];

        // An empty archive usually omits PaddingAmount entirely; a minority keep it anyway, so
        // replay whichever convention this one was opened with.
        if (ordered.Count == 0 && !_hadPaddingAmountField)
        {
            var (_, emptyPadding) = MeasureDataStart();
            _streamData.Data = FillBytes(emptyPadding);
        }
        else
        {
            _streamData.PaddingAmount = 0;
            var (dataStart, paddingAmount) = MeasureDataStart();

            _streamData.PaddingAmount = (uint)paddingAmount;
            _streamData.Padding = FillBytes(paddingAmount);
            dataStart += paddingAmount;

            _streamData.Data = BuildData(ordered, serialized, headers, dataStart);
        }

        // todo: we should be locking this block if we aren't already
        UpdatePackageCounts(headers);
    }

    /// <summary>
    /// Throws, before <see cref="Commit"/> changes anything, for an asset whose alignment
    /// <see cref="BuildData"/> won't lay out - see <see cref="MaxAlignment"/>.
    /// </summary>
    private void ThrowIfAlignmentUnsupported()
    {
        var asset = _layers.SelectMany(layer => layer.Assets)
            .FirstOrDefault(asset => asset.Physical.Alignment > MaxAlignment);
        if (asset is not null)
            throw new InvalidOperationException(
                $"Asset {asset.Id} declares an alignment of {asset.Physical.Alignment} bytes, above the {MaxAlignment} " +
                $"{nameof(AssetSession)} lays out. Lower it (0 or less takes its type's default) and commit again.");
    }

    /// <summary>
    /// Recomputes <see cref="PackageCount"/> from the headers just serialized: how many assets and
    /// layers there are, and the largest asset, layer, and transform-asset sizes among them.
    /// </summary>
    private void UpdatePackageCounts(AssetHeader[] headers)
    {
        uint maxAssetSize = 0, maxXFormAssetSize = 0;
        foreach (var header in headers)
        {
            maxAssetSize = Math.Max(maxAssetSize, header.Size);
            if (header.Flags.HasFlag(AssetFlags.ReadTransform))
                maxXFormAssetSize = Math.Max(maxXFormAssetSize, header.Size);
        }

        // The headers are in load order, layer after layer.
        long maxLayerSize = 0;
        int at = 0;
        foreach (var layer in _layers)
        {
            long layerSize = 0;
            for (int end = at + layer.Assets.Count; at < end; at++)
                layerSize += (long)headers[at].Size + headers[at].Plus;
            maxLayerSize = Math.Max(maxLayerSize, layerSize);
        }

        var counts = _package.Counts;
        counts.AssetCount = (uint)headers.Length;
        counts.LayerCount = (uint)_layers.Count;
        counts.MaxAssetSize = maxAssetSize;
        counts.MaxXFormAssetSize = maxXFormAssetSize;
        counts.MaxLayerSize = (uint)maxLayerSize;
    }

    /// <summary>Each asset of <paramref name="ordered"/>'s header, at its place in it.</summary>
    private AssetHeader[] BuildHeaders(List<Asset> ordered, ReadOnlyMemory<byte>[] serialized)
    {
        var headers = new AssetHeader[ordered.Count];

        for (int i = 0; i < ordered.Count; i++)
        {
            var header = _archive.Serializer.CreateBlock<AssetHeader>();
            var debug = _archive.Serializer.CreateBlock<AssetDebug>();
            AssetFields.Apply(ordered[i], header, debug, _profile.Game, _platform);

            header.Size = (uint)serialized[i].Length;
            header.Debug = debug;

            headers[i] = header;
        }

        return headers;
    }

    private AssetTable BuildAssetTable(List<Asset> ordered, AssetHeader[] headers)
    {
        var table = _archive.Serializer.CreateBlock<AssetTable>();
        var inf = _archive.Serializer.CreateBlock<AssetInf>();
        inf.Value = _assetInfValue;
        table.Inf = inf;

        foreach (int i in ReplayAtocOrder(ordered))
            table.Children.Add(headers[i]);

        return table;
    }

    /// <summary>
    /// Rebuilds <see cref="AssetTable"/>'s ordering, as places in <paramref name="ordered"/>: surviving
    /// assets keep their captured relative order, removed ones simply drop out, and assets added during
    /// the session land at their sorted position when the original table was sorted, or at the end when
    /// it was not.
    /// </summary>
    /// <remarks>
    /// Assets sharing an ID take that ID's original listings in load order, one each. Every asset is
    /// listed once: one with no listing left is added, and a listing with no asset left drops out.
    /// </remarks>
    private List<int> ReplayAtocOrder(List<Asset> ordered)
    {
        // Each ID's first asset not yet listed, and after each asset the next with its ID, or -1.
        var nextOfId = new Dictionary<AssetId, int>(ordered.Count);
        var nextSameId = new int[ordered.Count];
        for (int i = ordered.Count - 1; i >= 0; i--)
        {
            ref int next = ref CollectionsMarshal.GetValueRefOrAddDefault(nextOfId, ordered[i].Id, out bool exists);
            nextSameId[i] = exists ? next : -1;
            next = i;
        }

        var replayed = new List<int>(ordered.Count);
        var listed = new bool[ordered.Count];
        foreach (var id in _originalAtocOrder)
        {
            ref int next = ref CollectionsMarshal.GetValueRefOrNullRef(nextOfId, id);
            if (Unsafe.IsNullRef(ref next) || next < 0) continue;
            replayed.Add(next);
            listed[next] = true;
            next = nextSameId[next];
        }

        if (replayed.Count == ordered.Count)
            return replayed;

        if (_originalAtocWasSorted)
        {
            // Ties stay in load order.
            var sorted = new List<int>(ordered.Count);
            for (int i = 0; i < ordered.Count; i++) sorted.Add(i);
            sorted.Sort((a, b) =>
            {
                int byId = ordered[a].Id.Value.CompareTo(ordered[b].Id.Value);
                return byId != 0 ? byId : a.CompareTo(b);
            });
            return sorted;
        }

        for (int i = 0; i < ordered.Count; i++)
            if (!listed[i]) replayed.Add(i);
        return replayed;
    }

    private static bool IsSorted(List<AssetId> order)
    {
        for (int i = 1; i < order.Count; i++)
            if (order[i].Value < order[i - 1].Value)
                return false;
        return true;
    }

    private LayerTable BuildLayerTable()
    {
        var table = _archive.Serializer.CreateBlock<LayerTable>();
        var inf = _archive.Serializer.CreateBlock<LayerInf>();
        inf.Value = _layerInfValue;
        table.Inf = inf;

        foreach (var layer in _layers)
        {
            var header = _archive.Serializer.CreateBlock<LayerHeader>();
            var debug = _archive.Serializer.CreateBlock<LayerDebug>();
            debug.Value = layer.DebugValue;

            header.Type = layer.Type;
            header.AssetCount = (uint)layer.Assets.Count;
            header.AssetIds = [.. layer.Assets.Select(asset => asset.Id.Value)];
            header.Debug = debug;

            table.Children.Add(header);
        }

        return table;
    }

    /// <summary>
    /// Lays every asset out in layer order, assigning <see cref="AssetHeader.Offset"/> and
    /// <see cref="AssetHeader.Plus"/> as it goes, and returns the resulting
    /// <see cref="StreamData"/> data.
    /// </summary>
    /// <remarks>
    /// Each <c>Layer</c> pads its own end up to the platform's data alignment, so every <c>Layer</c> -
    /// and the archive itself - starts and ends on that boundary. That padding belongs to the
    /// <c>Layer</c>, not its last <c>Asset</c>, so <see cref="AssetHeader.Plus"/> stays 0 there.
    /// </remarks>
    private byte[] BuildData(
        List<Asset> ordered,
        ReadOnlyMemory<byte>[] serialized,
        AssetHeader[] headers,
        long dataStart)
    {
        var lastInLayer = _layers
            .Where(layer => layer.Assets.Count > 0)
            .Select(layer => layer.Assets[^1])
            .ToHashSet();

        uint layerAlignment = DataAlignmentFor(_platform);

        // Laid out first, as the bytes to copy or the length to fill, so the data is allocated once
        // at its full length: the layout is decided here alone.
        var plan = new List<Stretch>(ordered.Count * 2);
        long position = dataStart;

        for (int i = 0; i < ordered.Count; i++)
        {
            var asset = ordered[i];
            var bytes = serialized[i];
            var header = headers[i];

            // A zero-size asset points at nothing real, and real archives don't agree on what to put
            // there (0, a shared address, even something platform-dependent) - so replay whatever an
            // asset that was already zero-size at open originally had, rather than guessing a rule.
            header.Offset = bytes.Length == 0 && _originalZeroSizeOffsets.TryGetValue(asset.Id, out uint originalOffset)
                ? originalOffset
                : (uint)position;
            plan.Add(new Stretch(bytes, bytes.Length));
            position += bytes.Length;

            if (i == ordered.Count - 1)
            {
                header.Plus = 0;
                plan.Add(new Stretch(null, (int)((layerAlignment - position % layerAlignment) % layerAlignment)));
                continue;
            }

            var next = ordered[i + 1];

            if (lastInLayer.Contains(asset))
            {
                header.Plus = 0;

                uint layerPadding = (uint)((layerAlignment - position % layerAlignment) % layerAlignment);
                plan.Add(GapFor(asset.Id, next.Id, (int)layerPadding));
                position += layerPadding;
                continue;
            }

            var nextHeader = headers[i + 1];
            int nextAlignment = nextHeader.Debug.Alignment;
            uint alignment = nextAlignment > 0
                ? (uint)nextAlignment
                : DefaultAlignmentFor(nextHeader.Type, _platform);
            uint plus = (uint)((alignment - position % alignment) % alignment);

            header.Plus = plus;
            plan.Add(GapFor(asset.Id, next.Id, (int)plus));
            position += plus;
        }

        long length = 0;
        foreach (var stretch in plan) length += stretch.Length;
        byte[] data = new byte[checked((int)length)];

        int at = 0;
        foreach (var stretch in plan)
        {
            var into = data.AsSpan(at, stretch.Length);
            if (stretch.Bytes is null) into.Fill(_fillByte);
            else stretch.Bytes.Value.Span.CopyTo(into);
            at += stretch.Length;
        }
        return data;
    }

    /// <summary>
    /// Writes <paramref name="asset"/> into a new array of <paramref name="stream"/>'s and returns its
    /// bytes, a slice of that array rather than a copy.
    /// </summary>
    /// <remarks>
    /// The array starts at <see cref="Asset.LastSize"/>, which an asset left as it was read fills
    /// exactly, so it is allocated once. A shared <see cref="MemoryStream"/> grew to the largest asset and
    /// each was then copied out of it: a 35 MB cutscene cost 68 MB that way. Each asset also starts at
    /// position 0, as it must: some codecs align to the position they write at.
    /// </remarks>
    private ReadOnlyMemory<byte> Serialize(Asset asset, FreshBufferStream stream, EndianWriter writer)
    {
        stream.Restart(asset.LastSize);
        AssetCodecs.Write(asset, writer, _profile);
        writer.Flush();
        return stream.Written;
    }

    /// <summary>A stretch of <see cref="StreamData"/> data: <see cref="Bytes"/> copied, or <see cref="Length"/> bytes of fill when null.</summary>
    private readonly record struct Stretch(ReadOnlyMemory<byte>? Bytes, int Length);

    /// <summary>
    /// The gap between two adjacent assets: the original bytes if both ends are unchanged and still
    /// adjacent (real gaps aren't always flat fill), otherwise flat fill.
    /// </summary>
    private Stretch GapFor(AssetId before, AssetId after, int expectedLength)
    {
        bool unchanged = !_changedLookup.Contains(before) && !_changedLookup.Contains(after);

        return unchanged
            && _capturedGaps.TryGetValue((before, after), out byte[]? captured)
            && captured.Length == expectedLength
                ? new Stretch(captured, expectedLength)
                : new Stretch(null, expectedLength);
    }

    private byte[] FillBytes(int length)
    {
        var bytes = new byte[length];
        Array.Fill(bytes, _fillByte);
        return bytes;
    }

    /// <summary>
    /// Where <see cref="StreamData.Data"/> would start if serialized right now, and how much fill
    /// that needs after it to reach the platform's data alignment.
    /// </summary>
    private (long DataStart, int PaddingAmount) MeasureDataStart()
    {
        long dataStart = AssetReader.MeasureThrough(_archive, _stream);
        long dataAlignment = DataAlignmentFor(_platform);
        return (dataStart, (int)((dataAlignment - dataStart % dataAlignment) % dataAlignment));
    }

    /// <summary>Commits, as <see cref="Commit"/> does.</summary>
    /// <exception cref="InvalidOperationException"><inheritdoc cref="Commit" path="/exception"/></exception>
    public void Dispose() => Commit();
}
