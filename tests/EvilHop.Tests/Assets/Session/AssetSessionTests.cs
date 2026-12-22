using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Runtime.InteropServices;

namespace EvilHop.Tests.Assets;

public class AssetSessionTests
{
    public static TheoryData<string> Games =>
        ["n100f", "bfbb", "tssm", "incredibles", "rotu", "ratatouille"];

    private static Serializer SerializerFor(string game) => Serializer.Create(
        game switch
        {
            "n100f" => GameVersion.N100F,
            "bfbb" => GameVersion.BFBB,
            "tssm" => GameVersion.TSSM,
            "incredibles" => GameVersion.Incredibles,
            "rotu" => GameVersion.ROTU,
            _ => GameVersion.Ratatouille
        },
        Platform.GameCube);

    /// <summary>
    /// The committed archives use <c>AHDR.Offset</c> as a byte index into the file, which the
    /// block-layer fixtures leave at 0 - they were built to exercise blocks, where the field is
    /// opaque. Loading one and pointing its offsets at the real data start makes it a valid archive
    /// at the asset layer without hand-assembling a second set of fixtures.
    /// </summary>
    private static Archive LoadRepaired(string game) => LoadRepaired(game, SerializerFor(game));

    /// <summary>
    /// <paramref name="mutate"/> runs before offsets are repaired, so a change that resizes a block
    /// (e.g. a <see cref="LayerHeader"/>'s <see cref="LayerHeader.AssetIds"/>) is still reflected in
    /// the recomputed data start.
    /// </summary>
    /// <remarks>
    /// An asset <paramref name="mutate"/> adds gets bytes of its own, a copy of the fixture's data
    /// appended after it: reading refuses assets that claim more bytes between them than the data holds.
    /// </remarks>
    private static Archive LoadRepaired(string game, Serializer serializer, Action<Dictionary>? mutate = null)
    {
        byte[] bytes = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "TestData", game, "minimal.hip"));

        var archive = Archive.Load(new MemoryStream(bytes), serializer);
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var fixtureHeaders = dictionary.AssetTable.Headers.ToHashSet();
        mutate?.Invoke(dictionary);

        uint dataStart = (uint)(Save(archive).Length - streamData.Data.Length);
        byte[] fixtureData = streamData.Data;
        var data = new List<byte>(fixtureData);
        foreach (var header in dictionary.AssetTable.Headers)
        {
            if (fixtureHeaders.Contains(header) || header.Size == 0)
            {
                header.Offset = dataStart;
                continue;
            }

            header.Offset = dataStart + (uint)data.Count;
            data.AddRange(fixtureData.Take((int)header.Size));
            data.AddRange(new byte[Math.Max(0, (int)header.Size - fixtureData.Length)]);
        }
        streamData.Data = (byte[])[.. data];

        return archive;
    }

    /// <summary>
    /// An archive that has already been through a commit, so its layout is what this library
    /// produces rather than what the fixture happened to contain.
    /// </summary>
    private static byte[] Canonical(string game)
    {
        var archive = LoadRepaired(game);
        using (archive.OpenAssets()) { }
        return Save(archive);
    }

    private static byte[] Save(Archive archive)
    {
        using var stream = new MemoryStream();
        archive.Save(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// <paramref name="archive"/> with a <see cref="HIPB"/> appended after its last root, the way a
    /// HipHopFile-based tool writes one - after <see cref="AssetStream"/>, so after the asset data.
    /// </summary>
    private static Archive WithTrailingHIPB(Archive archive) =>
        new(archive.Serializer, [.. archive.Roots, archive.Serializer.CreateBlock<HIPB>()]);

    private static byte[] SinglePayload(Archive archive)
    {
        using var session = archive.OpenAssets();
        using var payload = new MemoryStream();
        ((PayloadAsset)session.Layers.Single().Assets.Single()).SaveTo(payload);
        return payload.ToArray();
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void OpenAssets_ThenCommit_NoEdits_ProducesIdenticalBytes(string game)
    {
        byte[] canonical = Canonical(game);
        var archive = Archive.Load(new MemoryStream(canonical), SerializerFor(game));

        using (archive.OpenAssets()) { }

        Assert.Equal(canonical, Save(archive));
    }

    /// <summary>
    /// The last <c>Layer</c>'s trailing padding is the archive's own: without it the file stops
    /// wherever the last asset happened to end. Every <c>DefaultProfile</c> is GameCube, so the
    /// boundary here is 32 bytes.
    /// </summary>
    [Theory]
    [MemberData(nameof(Games))]
    public void Commit_PadsTheArchivesEndToThePlatformsDataAlignment(string game)
    {
        var archive = LoadRepaired(game);

        using (archive.OpenAssets()) { }

        Assert.Equal(0, Save(archive).Length % 32);
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void OpenAssets_SerializerStatingNoPlatform_ThrowsInvalidOperationException(string game)
    {
        var bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", game, "minimal.hip"));
        var archive = Archive.Load(new MemoryStream(bytes), Serializer.Create(SerializerFor(game).Profile.Game));

        Assert.Throws<InvalidOperationException>(() => archive.OpenAssets());
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void OpenAssets_WithPlatform_OnSerializerStatingNone_Opens(string game)
    {
        var gameVersion = SerializerFor(game).Profile.Game;
        var archive = LoadRepaired(game, Serializer.Create(gameVersion));

        using var session = archive.OpenAssets(Platform.GameCube);

        Assert.Empty(session.Diagnostics);
    }

    [Fact]
    public void OpenAssets_WithPlatform_CommitsAsIfTheSerializerHadStatedIt()
    {
        static byte[] Committed(Archive archive, Func<Archive, AssetSession> open)
        {
            using (open(archive)) { }
            return Save(archive);
        }

        byte[] stated = Committed(
            LoadRepaired("n100f", Serializer.Create(GameVersion.N100F, Platform.Xbox)), archive => archive.OpenAssets());
        byte[] supplied = Committed(
            LoadRepaired("n100f", Serializer.Create(GameVersion.N100F)), archive => archive.OpenAssets(Platform.Xbox));
        byte[] otherPlatform = Committed(
            LoadRepaired("n100f", Serializer.Create(GameVersion.N100F)), archive => archive.OpenAssets(Platform.GameCube));

        Assert.Equal(stated, supplied);
        Assert.NotEqual(stated, otherPlatform);
    }

    [Fact]
    public void OpenAssets_WithPlatform_MatchingTheStatedOne_Opens()
    {
        var archive = LoadRepaired("n100f", Serializer.Create(GameVersion.N100F, Platform.Xbox));

        using var session = archive.OpenAssets(Platform.Xbox);

        Assert.Empty(session.Diagnostics);
    }

    [Fact]
    public void OpenAssets_WithPlatform_ConflictingWithTheStatedOne_ThrowsInvalidOperationException()
    {
        var archive = LoadRepaired("n100f", Serializer.Create(GameVersion.N100F, Platform.Xbox));

        Assert.Throws<InvalidOperationException>(() => archive.OpenAssets(Platform.GameCube));
    }

    [Fact]
    public void OpenAssets_WithPlatform_LeavesTheSerializerStatingNone()
    {
        var archive = LoadRepaired("n100f", Serializer.Create(GameVersion.N100F));

        using (archive.OpenAssets(Platform.GameCube)) { }

        Assert.Null(archive.Serializer.Profile.Platform);
    }

    [Fact]
    public void OpenAssets_WhileASessionIsOpen_ThrowsInvalidOperationException()
    {
        var archive = LoadRepaired("tssm");

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => archive.OpenAssets());
    }

    [Fact]
    public void OpenAssets_AfterTheOpenSessionCommits_Opens()
    {
        var archive = LoadRepaired("tssm");
        archive.OpenAssets().Commit();

        using var session = archive.OpenAssets();

        Assert.Single(session.Layers.Single().Assets);
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void OpenAssets_ReportsNoDiagnostics(string game)
    {
        var archive = LoadRepaired(game);

        using var session = archive.OpenAssets();

        Assert.Empty(session.Diagnostics);
    }

    [Fact]
    public void OpenAssets_DuplicateLayerListing_ReportsDiagnosticForThatAsset()
    {
        uint assetId = 0;
        var archive = LoadRepaired("n100f", SerializerFor("n100f"), dictionary =>
        {
            assetId = dictionary.AssetTable.Headers.Single().Id;
            var layerHeader = dictionary.LayerTable.Headers.Single();
            layerHeader.AssetIds = [.. layerHeader.AssetIds, assetId];
        });

        using var session = archive.OpenAssets();

        var diagnostic = Assert.Single(session.Diagnostics);
        Assert.Equal(new AssetId(assetId), diagnostic.AssetId);
    }

    /// <summary>
    /// The <paramref name="game"/> fixture with assets of its one asset's type added to its one layer, each
    /// <c>(Size, At)</c> that <paramref name="added"/> gives, from the fixture asset's size and the data's
    /// length, claiming <c>Size</c> bytes from <c>At</c> bytes into the data. The fixture's own asset stays
    /// at the data's start, resized to <paramref name="fixtureSize"/> when given.
    /// </summary>
    private static Archive WithAssetsClaiming(string game, Func<uint, int, (uint Size, uint At)[]> added, uint? fixtureSize = null)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", game, "minimal.hip"));
        var archive = Archive.Load(new MemoryStream(bytes), SerializerFor(game));
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        var fixture = dictionary.AssetTable.Headers.Single();
        var layer = dictionary.LayerTable.Headers.Single();
        if (fixtureSize is { } size) fixture.Size = size;

        var claims = added(fixture.Size, streamData.Data.Length)
            .Select((claim, i) => (Header: new AssetHeader
            {
                Id = fixture.Id + 1 + (uint)i,
                Type = fixture.Type,
                Size = claim.Size,
                Flags = fixture.Flags,
                Debug = new AssetDebug { Name = $"added_{i}" }
            }, claim.At))
            .ToList();
        dictionary.AssetTable.Headers = [fixture, .. claims.Select(claim => claim.Header)];
        layer.AssetIds = [.. layer.AssetIds, .. claims.Select(claim => claim.Header.Id)];
        layer.AssetCount = (uint)layer.AssetIds.Count();

        uint dataStart = (uint)(Save(archive).Length - streamData.Data.Length);
        fixture.Offset = dataStart;
        foreach (var (header, at) in claims) header.Offset = dataStart + at;
        return archive;
    }

    public static TheoryData<string> AssetReads => [nameof(Archive.ReadAssets), nameof(Archive.OpenAssets)];

    private static void ReadAssetsBy(Archive archive, string read)
    {
        if (read == nameof(Archive.ReadAssets)) archive.ReadAssets();
        else archive.OpenAssets().Dispose();
    }

    // Each asset read copies, checksums and parses its own bytes, so 500 assets over one range would cost it 500 times.
    [Theory]
    [MemberData(nameof(AssetReads))]
    public void ReadOrOpenAssets_AssetsClaimingMoreThanTheData_ThrowsWithoutReadingThem(string read)
    {
        uint fixtureSize = 0;
        int dataLength = 0;
        var archive = WithAssetsClaiming("n100f", (size, length) =>
        {
            (fixtureSize, dataLength) = (size, length);
            return [.. Enumerable.Repeat((size, 0u), 500)];
        });

        var ex = Allocations.AssertThrowsWithinBudget<InvalidDataException>(() => ReadAssetsBy(archive, read));

        Assert.Equal($"The assets the layers list claim {501L * fixtureSize} bytes, more than the {dataLength} bytes of asset data.", ex.Message);
    }

    // The session isn't opened, so its blocks stay attached and the archive reads, and refuses, as before.
    [Fact]
    public void OpenAssets_AssetsClaimingMoreThanTheData_LeavesTheArchiveAsItWas()
    {
        var archive = WithAssetsClaiming("n100f", (size, _) => [(size, 0u)]);
        byte[] before = Save(archive);

        Assert.Throws<InvalidDataException>(archive.OpenAssets);

        Assert.Equal(before, Save(archive));
        Assert.Throws<InvalidDataException>(archive.ReadAssets);
    }

    // As textures do in five n100f prototype archives: they overlap, but claim no more than the data between them.
    [Theory]
    [MemberData(nameof(AssetReads))]
    public void ReadOrOpenAssets_AssetsOverlappingWithinTheData_ReadsThem(string read)
    {
        const uint Half = 8;
        var archive = WithAssetsClaiming("n100f", (_, _) => [(Half, Half / 2)], fixtureSize: Half);

        ReadAssetsBy(archive, read);

        Assert.Equal(2, archive.ReadAssets().Layers.Single().Assets.Count);
    }

    // It isn't read, so it costs nothing: it's degraded to empty, as before.
    [Fact]
    public void ReadAssets_AssetDeclaringBytesPastTheData_IsntCounted()
    {
        var archive = WithAssetsClaiming("n100f", (_, length) => [((uint)length * 4, 0u)]);

        var view = archive.ReadAssets();

        var diagnostic = Assert.Single(view.Diagnostics);
        Assert.Contains("declares bytes outside DPAK", diagnostic.Message, StringComparison.Ordinal);
    }

    private const long GapDataStart = 0x800;

    private static AssetPlacement PlacedAt(uint id, long offset, uint size) =>
        new(new AssetId(id), (uint)offset, size, 0, AssetType.MorphTarget);

    // Each asset's Offset + Size wraps past 4 GiB to wrapsTo bytes into the data: summed in 32 bits,
    // every adjacent pair would copy the data from there again, 32 MB out of a 92 KB archive.
    [Theory]
    [InlineData(2, 0)]
    [InlineData(500, 0)]
    [InlineData(500, 24)]
    public void CaptureGaps_AssetsWhoseEndsWrapPast4GiB_CapturesNoGaps(int count, int wrapsTo)
    {
        byte[] data = new byte[64];
        long offset = GapDataStart + data.Length;
        uint size = (uint)(uint.MaxValue + 1L - data.Length + wrapsTo);
        var placements = Enumerable.Range(1, count).Select(id => PlacedAt((uint)id, offset, size)).ToList();

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, Fill);

        Assert.Empty(gaps);
    }

    private const byte Fill = 0x33;

    [Fact]
    public void CaptureGaps_GapBetweenTwoAssets_CapturesItsBytes()
    {
        byte[] data = [.. Enumerable.Range(0, 32).Select(i => (byte)i)];
        var placements = new List<AssetPlacement> { PlacedAt(2, GapDataStart + 20, 12), PlacedAt(1, GapDataStart, 8) };

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, Fill);

        var (pair, bytes) = Assert.Single(gaps);
        Assert.Equal((new AssetId(1), new AssetId(2)), pair);
        Assert.Equal(data[8..20], bytes);
    }

    /// <summary>Two assets with a 12-byte gap between them of <paramref name="gapByte"/>, but at <paramref name="oddAt"/>.</summary>
    private static (List<AssetPlacement> Placements, byte[] Data) TwoAssetsAroundGap(byte gapByte, int oddAt = -1)
    {
        byte[] data = new byte[32];
        data.AsSpan(8, 12).Fill(gapByte);
        if (oddAt >= 0) data[8 + oddAt] = 0x00;
        return ([PlacedAt(1, GapDataStart, 8), PlacedAt(2, GapDataStart + 20, 12)], data);
    }

    // A gap left out is written as fill, so one that is only fill needs no copy.
    [Theory]
    [InlineData(Fill)]
    [InlineData(0xCD)]
    public void CaptureGaps_GapOfOnlyTheFillByte_LeavesItOut(byte fill)
    {
        var (placements, data) = TwoAssetsAroundGap(fill);

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, fill);

        Assert.Empty(gaps);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(11)]
    public void CaptureGaps_FillGapWithOneOtherByte_CapturesItsBytes(int oddAt)
    {
        var (placements, data) = TwoAssetsAroundGap(Fill, oddAt);

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, Fill);

        Assert.Equal(data[8..20], Assert.Single(gaps).Value);
    }

    [Fact]
    public void CaptureGaps_GapOfAnotherArchivesFillByte_CapturesItsBytes()
    {
        var (placements, data) = TwoAssetsAroundGap(Fill);

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, 0xCD);

        Assert.Equal(data[8..20], Assert.Single(gaps).Value);
    }

    // Asset 1 is empty, at asset 2's offset: whichever of the two is listed second is the one the
    // gap after them follows, sorted or not.
    [Theory]
    [InlineData(new uint[] { 1, 2, 3 }, 2u)]
    [InlineData(new uint[] { 2, 1, 3 }, 1u)]
    [InlineData(new uint[] { 3, 1, 2 }, 2u)]
    [InlineData(new uint[] { 3, 2, 1 }, 1u)]
    public void CaptureGaps_AssetsAtTheSameOffset_KeepTheirListedOrder(uint[] listed, uint before)
    {
        byte[] data = [.. Enumerable.Range(0, 32).Select(i => (byte)i)];
        var byId = new Dictionary<uint, AssetPlacement>
        {
            [1] = PlacedAt(1, GapDataStart, 0),
            [2] = PlacedAt(2, GapDataStart, 8),
            [3] = PlacedAt(3, GapDataStart + 20, 12),
        };
        var placements = listed.Select(id => byId[id]).ToList();

        var gaps = AssetSession.CaptureGaps(placements, data, GapDataStart, Fill);

        var (pair, bytes) = Assert.Single(gaps);
        Assert.Equal((new AssetId(before), new AssetId(3)), pair);
        Assert.Equal(before == 1 ? data[0..20] : data[8..20], bytes);
    }

    // Each gap of fill was copied, and the placements were copied to sort them.
    [Fact]
    public void CaptureGaps_ManyFillGapsInOffsetOrder_AllocatesNoMoreThanFew()
    {
        static (List<AssetPlacement>, byte[]) Spaced(int count)
        {
            byte[] data = new byte[count * 16];
            Array.Fill(data, Fill);
            return ([.. Enumerable.Range(0, count).Select(i => PlacedAt((uint)i + 1, GapDataStart + i * 16, 8))], data);
        }
        var (few, fewData) = Spaced(10);
        var (many, manyData) = Spaced(2000);
        long Least(List<AssetPlacement> placements, byte[] data) => Enumerable.Range(0, 3)
            .Min(_ => Allocations.Of(() => AssetSession.CaptureGaps(placements, data, GapDataStart, Fill)));

        long forFew = Least(few, fewData);
        long forMany = Least(many, manyData);

        Assert.True(forMany - forFew < 1024, $"10 assets allocated {forFew} bytes, 2,000 allocated {forMany}.");
    }

    // A 32-byte morph target declaring 65,535 targets of no vertices: read, it would build every one.
    [Fact]
    public void OpenAssets_MorphTargetOfTargetsWithNoVertices_KeepsItsBytesWithADiagnostic()
    {
        byte[] morphBytes = [.. "MPH1"u8, 0xFF, 0xFF, 0x00, 0x00, .. new byte[24]];
        var archive = LoadRepaired("n100f");
        var morph = new GenericAsset(AssetType.MorphTarget) { Name = "morph" };
        morph.SetUnparsedTail(morphBytes);
        morph.CalculateId();
        using (var session = archive.OpenAssets())
            session.Layers[0].Add(morph);
        byte[] saved = Save(archive);
        var reloaded = Archive.Load(new MemoryStream(saved), SerializerFor("n100f"));

        using (var session = reloaded.OpenAssets())
        {
            var diagnostic = Assert.Single(session.Diagnostics);
            Assert.Equal(morph.Id, diagnostic.AssetId);
            Assert.Contains("65535 targets of no vertices", diagnostic.Message, StringComparison.Ordinal);
            var read = session.Layers.SelectMany(layer => layer.Assets).Single(asset => asset.Id == morph.Id);
            Assert.IsNotType<MorphTargetAsset>(read);
            Assert.Equal(morphBytes, read.GetUnparsedTail().ToArray());
        }
        Assert.Equal(saved, Save(reloaded));
    }

    [Fact]
    public void OpenAssets_SubtitlesOfLinesSharingOneString_KeepsItsBytesWithADiagnostic()
    {
        byte[] subtitlesBytes = Tests.Serialization.SubtitlesAssetTests.LinesSharingOneString();
        var archive = LoadRepaired("incredibles");
        var subtitles = new GenericAsset(AssetType.Subtitles) { Name = "subtitles" };
        subtitles.SetUnparsedTail(subtitlesBytes);
        subtitles.CalculateId();
        using (var session = archive.OpenAssets())
            session.Layers[0].Add(subtitles);
        byte[] saved = Save(archive);
        var reloaded = Archive.Load(new MemoryStream(saved), SerializerFor("incredibles"));

        using (var session = reloaded.OpenAssets())
        {
            var diagnostic = Assert.Single(session.Diagnostics);
            Assert.Equal(subtitles.Id, diagnostic.AssetId);
            Assert.Contains("Line 1's text starts at 0", diagnostic.Message, StringComparison.Ordinal);
            var read = session.Layers.SelectMany(layer => layer.Assets).Single(asset => asset.Id == subtitles.Id);
            Assert.IsNotType<SubtitlesAsset>(read);
            Assert.Equal(subtitlesBytes, read.GetUnparsedTail().ToArray());
        }
        Assert.Equal(saved, Save(reloaded));
    }

    /// <summary>
    /// Real archives exist whose stored checksum disagrees with their own asset data. A session that
    /// changed nothing must write that disagreement back untouched rather than correcting it.
    /// </summary>
    [Fact]
    public void Commit_UnchangedAssetWithAWrongStoredChecksum_WritesTheStoredOneBack()
    {
        const uint wrong = 0xDEADBEEF;
        var archive = LoadRepaired("n100f", SerializerFor("n100f"), dictionary =>
            dictionary.AssetTable.Headers.Single().Debug.Checksum = wrong);

        using (archive.OpenAssets()) { }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal(wrong, dictionary.AssetTable.Headers.Single().Debug.Checksum);
    }

    /// <summary>
    /// The physical surface's promise: a value written there survives commit byte-exactly, even one
    /// that disagrees with what the model would derive.
    /// </summary>
    [Fact]
    public void Commit_ChecksumWrittenToThePhysicalSurface_SerializesAsWritten()
    {
        const uint deliberate = 0x0BADC0DE;
        var archive = LoadRepaired("n100f");

        using (var session = archive.OpenAssets())
            session.Layers.Single().Assets.Single().Physical.Checksum = deliberate;

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal(deliberate, dictionary.AssetTable.Headers.Single().Debug.Checksum);
    }

    /// <summary>
    /// With nothing overriding it, the checksum is derived, so editing the asset moves it. The
    /// fixture ships an arbitrary checksum that disagrees with its own data, so this also covers
    /// assigning the derived value to clear an override.
    /// </summary>
    [Fact]
    public void Commit_ChangedAssetWithNoOverride_TracksItsNewData()
    {
        byte[] replacement = [1, 2, 3, 4];
        var archive = LoadRepaired("n100f");

        using (var session = archive.OpenAssets())
        {
            var asset = (PayloadAsset)session.Layers.Single().Assets.Single();
            asset.Physical.Checksum = asset.ComputedChecksum;
            asset.LoadFrom(new MemoryStream(replacement));
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal(Crc32Mpeg2.Compute(replacement), dictionary.AssetTable.Headers.Single().Debug.Checksum);
    }

    /// <summary>
    /// An override is a deliberate disagreement, not a stale value - editing the asset it sits on
    /// doesn't quietly discard it.
    /// </summary>
    [Fact]
    public void Commit_ChangedAssetCarryingAnOverride_KeepsWritingTheOverride()
    {
        const uint wrong = 0xDEADBEEF;
        var archive = LoadRepaired("n100f", SerializerFor("n100f"), dictionary =>
            dictionary.AssetTable.Headers.Single().Debug.Checksum = wrong);

        using (var session = archive.OpenAssets())
            ((PayloadAsset)session.Layers.Single().Assets.Single()).LoadFrom(new MemoryStream([1, 2, 3, 4]));

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal(wrong, dictionary.AssetTable.Headers.Single().Debug.Checksum);
    }

    [Fact]
    public void OpenAssets_ProducesOneLayerWithOneAsset()
    {
        var archive = LoadRepaired("n100f");

        using var session = archive.OpenAssets();

        var layer = Assert.Single(session.Layers);
        Assert.Single(layer.Assets);
    }

    [Fact]
    public void OpenAssets_AssetCarriesHeaderSourcedFields()
    {
        var archive = LoadRepaired("n100f");
        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();
        uint expectedId = header.Id;
        string expectedName = header.Debug.Name;

        using var session = archive.OpenAssets();

        var asset = session.Layers[0].Assets[0];
        Assert.Equal(expectedId, asset.Id.Value);
        Assert.Equal(expectedName, asset.Name);
    }

    [Fact]
    public void OpenAssets_DetachesAssetAndLayerTables()
    {
        var archive = LoadRepaired("n100f");
        var dictionary = archive.Roots.OfType<Dictionary>().Single();

        using var session = archive.OpenAssets();

        Assert.Empty(dictionary.Children);
    }

    [Fact]
    public void OpenAssets_EmptiesStreamData()
    {
        var archive = LoadRepaired("n100f");
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        using var session = archive.OpenAssets();

        Assert.Empty(streamData.Data);
    }

    [Fact]
    public void OpenAssets_LocksCapturedAssetHeaderReference()
    {
        var archive = LoadRepaired("n100f");
        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => { header.Id = 1234; });
    }

    [Fact]
    public void OpenAssets_LocksCapturedAssetDebugReference()
    {
        var archive = LoadRepaired("n100f");
        var debug = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single().Debug;

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => { debug.Name = "renamed"; });
    }

    [Fact]
    public void OpenAssets_LocksCapturedStreamDataReference()
    {
        var archive = LoadRepaired("n100f");
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => { streamData.Data = (byte[])[0x01]; });
    }

    [Fact]
    public void OpenAssets_LocksDictionaryAgainstReplacingAssetTable()
    {
        var archive = LoadRepaired("n100f");
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var replacement = archive.Serializer.CreateBlock<AssetTable>();

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => { dictionary.AssetTable = replacement; });
    }

    [Fact]
    public void OpenAssets_LocksAssetStreamAgainstReplacingData()
    {
        var archive = LoadRepaired("n100f");
        var stream = archive.Roots.OfType<AssetStream>().Single();
        var replacement = archive.Serializer.CreateBlock<StreamData>();

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => { stream.Data = replacement; });
    }

    [Fact]
    public void OpenAssets_LeavesPackageFieldsSettable()
    {
        var archive = LoadRepaired("n100f");
        var package = archive.Roots.OfType<Package>().Single();

        using var session = archive.OpenAssets();
        package.Counts.AssetCount = 99;

        Assert.Equal(99u, package.Counts.AssetCount);
    }

    [Fact]
    public void Commit_ReattachesAssetAndLayerTables()
    {
        var archive = LoadRepaired("n100f");
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var session = archive.OpenAssets();

        session.Commit();

        Assert.Equal(["ATOC", "LTOC"], dictionary.Children.Select(child => child.Tag));
    }

    [Fact]
    public void Commit_LeavesDictionaryAndAssetStreamSettableAgain()
    {
        var archive = LoadRepaired("n100f");
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var stream = archive.Roots.OfType<AssetStream>().Single();
        var session = archive.OpenAssets();

        session.Commit();
        dictionary.LayerTable = archive.Serializer.CreateBlock<LayerTable>();
        stream.Data = archive.Serializer.CreateBlock<StreamData>();

        Assert.NotNull(dictionary.LayerTable);
        Assert.NotNull(stream.Data);
    }

    [Fact]
    public void Commit_AssignsAbsoluteOffsetPointingAtTheAssetsBytes()
    {
        byte[] canonical = Canonical("n100f");
        var archive = Archive.Load(new MemoryStream(canonical), SerializerFor("n100f"));
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();

        Assert.Equal(canonical.Length - streamData.Data.Length, (int)header.Offset);
    }

    [Fact]
    public void OpenAssets_TrailingHIPB_ReadsEachAssetFromItsOffset()
    {
        byte[] expected = SinglePayload(LoadRepaired("n100f"));
        byte[] withHipb = Save(WithTrailingHIPB(LoadRepaired("n100f")));
        var archive = Archive.Load(new MemoryStream(withHipb), SerializerFor("n100f"));

        Assert.Equal(expected, SinglePayload(archive));
    }

    [Fact]
    public void Commit_TrailingHIPB_AssignsOffsetPointingAtTheAssetsBytes()
    {
        byte[] replacement = [0x5A, 0x17, 0xC3, 0x08, 0x91];
        var archive = WithTrailingHIPB(LoadRepaired("n100f"));

        using (var session = archive.OpenAssets())
            ((PayloadAsset)session.Layers.Single().Assets.Single()).LoadFrom(new MemoryStream(replacement));

        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();
        Assert.Equal(replacement, Save(archive).AsSpan((int)header.Offset, replacement.Length).ToArray());
    }

    [Fact]
    public void Commit_PadsStreamDataToA32ByteBoundary()
    {
        byte[] canonical = Canonical("n100f");
        var archive = Archive.Load(new MemoryStream(canonical), SerializerFor("n100f"));
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        Assert.Equal(0, (canonical.Length - streamData.Data.Length) % 32);
    }

    [Fact]
    public void Commit_PadsStreamDataToA2048ByteSectorOnPlayStation2()
    {
        var profile = N100FSerializer.DefaultProfile.OnGameCube() with { Platform = Platform.PlayStation2 };
        var archive = LoadRepaired("n100f", new N100FSerializer(profile));
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        using (archive.OpenAssets()) { }
        byte[] saved = Save(archive);

        Assert.Equal(0, (saved.Length - streamData.Data.Length) % 2048);
    }

    /// <summary>
    /// Builds an empty (no assets, no layers) archive on <see cref="Platform.PlayStation2"/>, whose
    /// 2048-byte data alignment makes an empty <c>DPAK</c>'s fill run far bigger than the 4-byte
    /// <see cref="StreamData.PaddingAmount"/> field would be - the case that exposed a prior bug
    /// which wrote the field whenever the fill alone looked large enough to hold it.
    /// </summary>
    private static Archive EmptyArchive(bool hadPaddingAmountField)
    {
        var profile = N100FSerializer.DefaultProfile.OnGameCube() with { Platform = Platform.PlayStation2 };
        var archive = LoadRepaired("n100f", new N100FSerializer(profile), dictionary =>
        {
            dictionary.AssetTable.Headers = [];
            dictionary.LayerTable.Headers = [];
        });

        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        streamData.PaddingAmount = hadPaddingAmountField ? 0u : null;
        streamData.Padding = [];

        return archive;
    }

    /// <summary>
    /// The convention most real archives use: no assets means no <see cref="StreamData.PaddingAmount"/>
    /// field either, regardless of how much fill <c>DPAK</c> still needs.
    /// </summary>
    [Fact]
    public void Commit_NoAssets_OmitsPaddingAmountWhenTheArchiveHadNone()
    {
        var archive = EmptyArchive(hadPaddingAmountField: false);
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        using (archive.OpenAssets()) { }

        Assert.Null(streamData.PaddingAmount);
        Assert.Equal(0, Save(archive).Length % 2048);
    }

    /// <summary>
    /// A minority of real archives keep <see cref="StreamData.PaddingAmount"/> even with no assets
    /// to align - a session opened against one preserves that instead of assuming the field is
    /// always dropped.
    /// </summary>
    [Fact]
    public void Commit_NoAssets_KeepsPaddingAmountWhenTheArchiveHadOne()
    {
        var archive = EmptyArchive(hadPaddingAmountField: true);
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;

        using (archive.OpenAssets()) { }

        Assert.NotNull(streamData.PaddingAmount);
        Assert.Equal(0, Save(archive).Length % 2048);
    }

    [Fact]
    public void Commit_UpdatesPackageCounts_ForSingleAssetArchive()
    {
        var archive = LoadRepaired("n100f");
        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();
        uint expectedSize = header.Size;
        var counts = archive.Roots.OfType<Package>().Single().Counts;

        using (archive.OpenAssets()) { }

        Assert.Equal(1u, counts.AssetCount);
        Assert.Equal(1u, counts.LayerCount);
        Assert.Equal(expectedSize, counts.MaxAssetSize);
        Assert.Equal(expectedSize, counts.MaxLayerSize);
        Assert.Equal(0u, counts.MaxXFormAssetSize);
    }

    [Fact]
    public void Commit_MaxXFormAssetSize_ReflectsReadTransformFlag()
    {
        var archive = LoadRepaired("n100f");
        var counts = archive.Roots.OfType<Package>().Single().Counts;
        var session = archive.OpenAssets();
        var asset = session.Layers[0].Assets[0];
        asset.Physical.Flags |= AssetFlags.ReadTransform;

        session.Commit();

        Assert.Equal(counts.MaxAssetSize, counts.MaxXFormAssetSize);
    }

    private static AssetFlags CommittedFlags(string game, Asset asset)
    {
        var archive = LoadRepaired(game);
        using (var session = archive.OpenAssets())
            session.CreateLayer(LayerType.Default).Add(asset);

        return archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single(h => h.Id == asset.Id.Value).Flags;
    }

    [Theory]
    [InlineData("n100f", AssetFlags.SourceVirtual | AssetFlags.ReadTransform)]
    [InlineData("bfbb", AssetFlags.SourceVirtual)]
    public void Commit_NewAssetWithNoFlags_WritesItsTypesDefaults(string game, AssetFlags expected)
    {
        Assert.Equal(expected, CommittedFlags(game, new SoundInfoAsset { Name = "new", Id = new AssetId(5) }));
    }

    [Theory]
    [InlineData(AssetFlags.None)]
    [InlineData(AssetFlags.SourceFile | AssetFlags.WriteTransform)]
    public void Commit_NewAssetAssignedFlags_WritesThem(AssetFlags flags)
    {
        var asset = new SurfaceAsset { Name = "new", Id = new AssetId(5) };
        asset.Physical.Flags = flags;

        Assert.Equal(flags, CommittedFlags("bfbb", asset));
    }

    [Theory]
    [InlineData(AssetFlags.None)]
    [InlineData((AssetFlags)0xFFFFFFF0)]
    public void Commit_AssetReadWithOtherFlags_KeepsThem(AssetFlags flags)
    {
        var archive = LoadRepaired("bfbb", SerializerFor("bfbb"), dictionary => dictionary.AssetTable.Headers.Single().Flags = flags);

        using (archive.OpenAssets()) { }

        Assert.Equal(flags, archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single().Flags);
    }

    /// <summary>
    /// Bytes past ASCII in every string an archive's blocks hold survive a load and save, and a session
    /// besides. They go in as raw bytes over the fixture's own, so no encoder decides what is written.
    /// </summary>
    [Fact]
    public void LoadThenSave_StringsWithBytesPastAscii_ProducesIdenticalBytes()
    {
        var archive = WithTrailingHIPB(LoadRepaired("bfbb"));
        var debug = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single().Debug;
        var package = archive.Roots.OfType<Package>().Single();
        string[] markers = ["#NAME#", "#FILE#", "#DATE#", "#REGION#", "#LAYER#"];
        debug.Name = markers[0];
        debug.FileName = markers[1];
        package.Created.CreatedDateString = markers[2];
        package.Platform = archive.Serializer.CreateBlock<PackagePlatform>();
        package.Platform.Region = markers[3];
        archive.Roots.OfType<HIPB>().Single().LayerNames[0] = markers[4];
        using (archive.OpenAssets()) { }

        byte[] bytes = Save(archive);
        foreach (string marker in markers)
        {
            int at = bytes.AsSpan().IndexOf(System.Text.Encoding.ASCII.GetBytes(marker));
            Assert.True(at >= 0, $"{marker} isn't in the archive.");
            bytes[at] = 0x80;
            bytes[at + 1] = 0xE9;
            bytes[at + 2] = 0xFF;
        }

        var loaded = Archive.Load(new MemoryStream(bytes), SerializerFor("bfbb"));
        Assert.Equal(bytes, Save(loaded));
        using (var session = loaded.OpenAssets())
            Assert.Equal("\u0080éÿME#", session.Layers.Single().Assets.Single().Name);
        Assert.Equal(bytes, Save(loaded));
    }

    /// <summary>
    /// Adds a second <c>Layer</c> holding a copy of the fixture's only <c>Asset</c>, so committing
    /// exercises padding between two <c>Layer</c>s rather than just between two <c>Asset</c>s.
    /// </summary>
    private static Archive TwoLayerArchive() => LoadRepaired("n100f", SerializerFor("n100f"), dictionary =>
    {
        var originalHeader = dictionary.AssetTable.Headers.Single();
        var originalLayer = dictionary.LayerTable.Headers.Single();

        var secondHeader = new AssetHeader
        {
            Id = originalHeader.Id + 1,
            Type = originalHeader.Type,
            Size = originalHeader.Size,
            Flags = originalHeader.Flags,
            Debug = new AssetDebug { Name = "second" }
        };
        dictionary.AssetTable.Headers = [.. dictionary.AssetTable.Headers, secondHeader];

        var secondLayer = new LayerHeader
        {
            Type = originalLayer.Type,
            AssetCount = 1,
            AssetIds = [secondHeader.Id],
            Debug = new LayerDebug()
        };
        dictionary.LayerTable.Headers = [.. dictionary.LayerTable.Headers, secondLayer];
    });

    [Fact]
    public void Commit_LastAssetInLayer_PadsTheLayerToPlatformDataAlignment()
    {
        var archive = TwoLayerArchive();

        using (archive.OpenAssets()) { }

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ToList();
        var firstLayerAsset = headers[0];
        var secondLayerAsset = headers[1];
        uint expectedNextOffset = firstLayerAsset.Offset + firstLayerAsset.Size;
        expectedNextOffset += (32 - expectedNextOffset % 32) % 32;

        Assert.Equal(0u, firstLayerAsset.Plus);
        Assert.Equal(expectedNextOffset, secondLayerAsset.Offset);
    }

    /// <summary>
    /// Adds a second <c>Asset</c> of <paramref name="type"/>, with no declared alignment, to the
    /// Incredibles fixture's only <c>Layer</c> on <paramref name="platform"/>, so committing exercises
    /// the gap in front of it rather than the platform data alignment <see cref="TwoLayerArchive"/>
    /// exercises. Incredibles carries every type <see cref="AssetSession.DefaultAlignmentFor"/>
    /// special-cases, so one fixture covers all of them.
    /// </summary>
    private static Archive IncrediblesArchiveWithSecondAsset(AssetType type, Platform platform) =>
        IncrediblesArchiveWithSecondAsset(type, platform, alignment: -1);

    /// <summary>
    /// <see cref="IncrediblesArchiveWithSecondAsset(AssetType, Platform)"/>, with the second asset a copy
    /// of the first's type declaring <paramref name="alignment"/>, on GameCube.
    /// </summary>
    private static Archive IncrediblesArchiveWithSecondAsset(int alignment) =>
        IncrediblesArchiveWithSecondAsset(null, Platform.GameCube, alignment);

    private static Archive IncrediblesArchiveWithSecondAsset(AssetType? type, Platform platform, int alignment) => LoadRepaired(
        "incredibles", new IncrediblesSerializer(IncrediblesSerializer.DefaultProfile.OnGameCube() with { Platform = platform }), dictionary =>
    {
        var originalHeader = dictionary.AssetTable.Headers.Single();
        var originalLayer = dictionary.LayerTable.Headers.Single();

        var secondHeader = new AssetHeader
        {
            Id = originalHeader.Id + 1,
            Type = type ?? originalHeader.Type,
            Size = originalHeader.Size,
            Flags = originalHeader.Flags,
            Debug = new AssetDebug { Name = "second", Alignment = alignment }
        };
        dictionary.AssetTable.Headers = [.. dictionary.AssetTable.Headers, secondHeader];

        originalLayer.AssetCount = 2;
        originalLayer.AssetIds = [.. originalLayer.AssetIds, secondHeader.Id];
    });

    private static void AssertSecondAssetAligned(Archive archive, uint alignment)
    {
        using (archive.OpenAssets()) { }

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ToList();
        uint expectedOffset = headers[0].Offset + headers[0].Size;
        expectedOffset += (alignment - expectedOffset % alignment) % alignment;

        Assert.Equal(expectedOffset, headers[1].Offset);
    }

    /// <summary>
    /// Adds a second, zero-size <c>Asset</c> reading <c>Offset</c> <paramref name="originalOffset"/> to
    /// the Incredibles fixture's only <c>Layer</c>, leaving it there rather than repairing it to the
    /// data start the way <see cref="LoadRepaired(string, Serializer, Action{EvilHop.Blocks.Dictionary}?)"/>
    /// otherwise would - so it stands in for whatever arbitrary value a real zero-size asset's
    /// <c>Offset</c> happens to carry.
    /// </summary>
    private static Archive ArchiveWithZeroSizeSecondAsset(uint originalOffset)
    {
        byte[] bytes = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "TestData", "incredibles", "minimal.hip"));
        var serializer = SerializerFor("incredibles");

        var archive = Archive.Load(new MemoryStream(bytes), serializer);
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        var dictionary = archive.Roots.OfType<Dictionary>().Single();

        var originalHeader = dictionary.AssetTable.Headers.Single();
        var originalLayer = dictionary.LayerTable.Headers.Single();

        var secondHeader = new AssetHeader
        {
            Id = originalHeader.Id + 1,
            Type = originalHeader.Type,
            Size = 0,
            Offset = originalOffset,
            Flags = originalHeader.Flags,
            Debug = new AssetDebug { Name = "second", Alignment = -1 }
        };
        dictionary.AssetTable.Headers = [.. dictionary.AssetTable.Headers, secondHeader];

        originalLayer.AssetCount = 2;
        originalLayer.AssetIds = [.. originalLayer.AssetIds, secondHeader.Id];

        originalHeader.Offset = (uint)(Save(archive).Length - streamData.Data.Length);

        return archive;
    }

    /// <summary>
    /// A zero-size asset points at nothing, so real archives record all sorts of values there - not
    /// just 0 (BFBB) but a real, shared, non-cursor address (TSSM) or a value that depends on platform
    /// for otherwise-identical assets (ROTU) - see <see cref="AssetSession.BuildData"/>'s remarks. An
    /// unedited session replays whichever one it read rather than assigning a fresh position.
    /// </summary>
    [Theory]
    [InlineData(0u)]
    [InlineData(0x76A800u)]
    public void Commit_UnchangedZeroSizeAsset_KeepsItsOriginalOffset(uint originalOffset)
    {
        var archive = ArchiveWithZeroSizeSecondAsset(originalOffset);

        using (archive.OpenAssets()) { }

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ToList();
        Assert.Equal(originalOffset, headers[1].Offset);
    }

    /// <summary>
    /// The counterpart to <see cref="Commit_UnchangedZeroSizeAsset_KeepsItsOriginalOffset"/>: a
    /// zero-size asset with no original to replay - because it was added during the session - gets a
    /// real position like any other asset would.
    /// </summary>
    [Fact]
    public void Commit_NewZeroSizeAsset_GetsARealPosition()
    {
        var archive = LoadRepaired("incredibles", SerializerFor("incredibles"));
        uint originalId = 0;

        using (var session = archive.OpenAssets())
        {
            var original = session.Layers.Single().Assets.Single();
            originalId = original.Id.Value;

            var added = new GenericPayloadAsset(original.Type) { Id = new AssetId(originalId + 1), Name = "second" };
            added.Physical.Type = original.Type;
            added.Physical.Flags = original.Physical.Flags;
            added.Physical.Alignment = -1;
            session.Layers.Single().Add(added);
        }

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ToList();
        var firstHeader = headers.Single(h => h.Id == originalId);
        var secondHeader = headers.Single(h => h.Id == originalId + 1);
        uint expectedOffset = firstHeader.Offset + firstHeader.Size;
        expectedOffset += (16 - expectedOffset % 16) % 16;

        Assert.Equal(expectedOffset, secondHeader.Offset);
    }

    /// <summary>
    /// A zero-size <c>AssetHeader</c> is the archive's own declaration that this entry carries no
    /// data - not a parse failure - so it reads as an <see cref="EmptyAsset"/> rather than being
    /// handed to whatever codec its <see cref="AssetType"/> would otherwise use.
    /// </summary>
    [Fact]
    public void OpenAssets_ZeroSizeAsset_ProducesEmptyAsset()
    {
        var archive = ArchiveWithZeroSizeSecondAsset(originalOffset: 0);
        var expectedType = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.First().Type;

        using var session = archive.OpenAssets();

        var second = session.Layers.Single().Assets.Single(a => a.Name == "second");
        Assert.IsType<EmptyAsset>(second);
        Assert.Equal(expectedType, second.Type);
    }

    /// <summary>
    /// The counterpart to <see cref="OpenAssets_ZeroSizeAsset_ProducesEmptyAsset"/>: since it is
    /// never handed to a codec at all, there is nothing to fail, so it must not appear in
    /// <see cref="AssetSession.Diagnostics"/> either.
    /// </summary>
    [Fact]
    public void OpenAssets_ZeroSizeAsset_ReportsNoDiagnostics()
    {
        var archive = ArchiveWithZeroSizeSecondAsset(originalOffset: 0);

        using var session = archive.OpenAssets();

        Assert.Empty(session.Diagnostics);
    }

    /// <summary>
    /// An unedited <see cref="EmptyAsset"/> must not show up in
    /// <see cref="AssetSession.ChangedAssets"/> either - both it and its checksum are derived from
    /// the same zero-byte slice on every pass, so a round-trip check over the whole corpus never
    /// singles it out as reserialized differently.
    /// </summary>
    [Fact]
    public void Commit_UnchangedZeroSizeAsset_ReportsNothingChanged()
    {
        var archive = ArchiveWithZeroSizeSecondAsset(originalOffset: 0);
        var session = archive.OpenAssets();

        session.Commit();

        Assert.Empty(session.ChangedAssets);
    }

    /// <summary>
    /// Confirmed against every non-positive-alignment gap ahead of one of these three, on every
    /// platform, in the Incredibles corpus: 155 <c>ReactiveAnimation</c>, 52 <c>PickupTypes</c>, and
    /// 208 <c>ThrowableTable</c> gaps, none fitting the flat 16-byte default every other type gets, all
    /// fitting 2048.
    /// </summary>
    [Theory]
    [InlineData(AssetType.ReactiveAnimation)]
    [InlineData(AssetType.PickupTypes)]
    [InlineData(AssetType.ThrowableTable)]
    public void Commit_WideAlignmentType_Aligns2048BytesFromThePreviousAsset(AssetType type) =>
        AssertSecondAssetAligned(IncrediblesArchiveWithSecondAsset(type, Platform.GameCube), 2048);

    /// <summary>
    /// Confirmed against every same-platform gap ahead of one of these four in the Incredibles corpus:
    /// 480 <c>Wireframe</c>, 414 <c>BinkVideo</c>, 1 <c>CutsceneTable</c>, and 1348
    /// <c>StreamingTexture</c> gaps on GameCube all fit 32.
    /// </summary>
    [Theory]
    [InlineData(AssetType.BinkVideo)]
    [InlineData(AssetType.CutsceneTable)]
    [InlineData(AssetType.StreamingTexture)]
    [InlineData(AssetType.Wireframe)]
    public void Commit_StreamingAlignmentType_Aligns32BytesOnGameCube(AssetType type) =>
        AssertSecondAssetAligned(IncrediblesArchiveWithSecondAsset(type, Platform.GameCube), 32);

    /// <summary>
    /// The counterpart to <see cref="Commit_StreamingAlignmentType_Aligns32BytesOnGameCube"/>: off
    /// GameCube, the matching 660/301/290/2135 gaps on PS2 (269/324/240/1272 on Xbox) all reject every
    /// value up to 1024 and need 2048 instead - plausibly for optical-disc sector-aligned streaming
    /// reads, which GameCube discs don't need.
    /// </summary>
    [Theory]
    [InlineData(AssetType.BinkVideo)]
    [InlineData(AssetType.CutsceneTable)]
    [InlineData(AssetType.StreamingTexture)]
    [InlineData(AssetType.Wireframe)]
    public void Commit_StreamingAlignmentType_Aligns2048BytesOffGameCube(AssetType type) =>
        AssertSecondAssetAligned(IncrediblesArchiveWithSecondAsset(type, Platform.Xbox), 2048);

    // Every positive alignment official archives declare, and the largest a session lays out.
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(2048)]
    [InlineData(AssetSession.MaxAlignment)]
    public void Commit_DeclaredAlignmentUpToTheMaximum_AlignsTheAssetToIt(int alignment) =>
        AssertSecondAssetAligned(IncrediblesArchiveWithSecondAsset(alignment), (uint)alignment);

    [Theory]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(2048)]
    public void Commit_DeclaredAlignment_RoundTripsByteForByte(int alignment)
    {
        var archive = IncrediblesArchiveWithSecondAsset(alignment);
        using (archive.OpenAssets()) { }
        byte[] committed = Save(archive);

        var reloaded = Archive.Load(new MemoryStream(committed), SerializerFor("incredibles"));
        using (reloaded.OpenAssets()) { }

        Assert.Equal(committed, Save(reloaded));
    }

    // Non-positive alignments, including the 0xCCCCCCCC BFBB's uninitialized ones read as, take the
    // type's default: 16 for the fixture's texture.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(unchecked((int)0xCCCCCCCC))]
    public void Commit_NonPositiveAlignment_AlignsToTheTypesDefault(int alignment) =>
        AssertSecondAssetAligned(IncrediblesArchiveWithSecondAsset(alignment), 16);

    [Theory]
    [InlineData(AssetSession.MaxAlignment + 1)]
    [InlineData(0x10000000)]
    [InlineData(int.MaxValue)]
    public void Commit_AlignmentAboveTheMaximum_ThrowsWithoutAllocatingThePadding(int alignment)
    {
        var archive = IncrediblesArchiveWithSecondAsset(alignment);
        var session = archive.OpenAssets();

        var ex = Allocations.AssertThrowsWithinBudget<InvalidOperationException>(session.Commit);

        Assert.Contains(alignment.ToString(System.Globalization.CultureInfo.InvariantCulture), ex.Message);
    }

    [Fact]
    public void Commit_AlignmentAboveTheMaximum_LeavesTheSessionOpenToLowerItAndCommit()
    {
        var archive = IncrediblesArchiveWithSecondAsset(int.MaxValue);
        var session = archive.OpenAssets();
        Assert.Throws<InvalidOperationException>(session.Commit);

        Assert.Throws<InvalidOperationException>(() => archive.ReadAssets());

        session.Layers.Single().Assets.Single(a => a.Name == "second").Physical.Alignment = 32;
        session.Commit();

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ToList();
        uint expectedOffset = headers[0].Offset + headers[0].Size;
        expectedOffset += (32 - expectedOffset % 32) % 32;
        Assert.Equal(expectedOffset, headers[1].Offset);
    }

    [Fact]
    public void OpenAssets_AlignmentAboveTheMaximum_ReportsADiagnostic()
    {
        var archive = IncrediblesArchiveWithSecondAsset(int.MaxValue);
        var secondId = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.ElementAt(1).Id;

        var session = archive.OpenAssets();

        var diagnostic = Assert.Single(session.Diagnostics);
        Assert.Equal(new AssetId(secondId), diagnostic.AssetId);
    }

    [Fact]
    public void OpenAssets_AlignmentAtTheMaximum_ReportsNoDiagnostic()
    {
        var archive = IncrediblesArchiveWithSecondAsset(AssetSession.MaxAlignment);

        using var session = archive.OpenAssets();

        Assert.Empty(session.Diagnostics);
    }

    [Fact]
    public void Commit_UpdatesPackageCounts_ForTwoLayerArchive()
    {
        var archive = TwoLayerArchive();
        var counts = archive.Roots.OfType<Package>().Single().Counts;

        using (archive.OpenAssets()) { }

        var firstLayerAsset = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.First();

        Assert.Equal(2u, counts.AssetCount);
        Assert.Equal(2u, counts.LayerCount);
        Assert.Equal(firstLayerAsset.Size, counts.MaxLayerSize);
    }

    [Fact]
    public void Commit_NoEdits_ReportsNothingChanged()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();

        session.Commit();

        Assert.Empty(session.ChangedAssets);
    }

    [Fact]
    public void Commit_PayloadReplacedWithTheBytesItHad_ReportsNothingChanged()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];
        asset.LoadFrom(new MemoryStream(asset.Data.ToArray()));

        session.Commit();

        Assert.Empty(session.ChangedAssets);
    }

    // The reader hashed the payload's bytes already; a commit that leaves them alone reuses that hash,
    // which is why bytes written into the array in place, rather than replaced, go unnoticed.
    [Fact]
    public void OpenAssets_Payload_KeepsTheHashOfTheBytesItWasRead()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];
        uint read = Crc32Mpeg2.Compute(asset.Data.Span);
        MemoryMarshal.AsMemory(asset.Data).Span.Fill(0x5A);

        Assert.Equal(read, asset.DataChecksum);
    }

    [Fact]
    public void OpenAssets_Payload_SharesTheArchivesDataRatherThanCopyingIt()
    {
        var archive = LoadRepaired("n100f");
        byte[] data = archive.Roots.OfType<AssetStream>().Single().Data.Data;

        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];

        Assert.True(MemoryMarshal.TryGetArray(asset.Data, out var segment));
        Assert.Same(data, segment.Array);
    }

    [Fact]
    public void OpenAssets_EachAsset_RecordsTheSizeItWasReadFrom()
    {
        var archive = LoadRepaired("n100f");
        var sizes = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers
            .GroupBy(h => h.Id).ToDictionary(g => new AssetId(g.Key), g => (int)g.First().Size);

        var session = archive.OpenAssets();

        Assert.All(session.Layers.SelectMany(l => l.Assets), asset => Assert.Equal(sizes[asset.Id], asset.LastSize));
    }

    [Fact]
    public void Commit_EditedAsset_RecordsTheSizeItSerializedTo()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];
        asset.Data = (byte[])[0x01, 0x02, 0x03];

        session.Commit();

        Assert.Equal(3, asset.LastSize);
    }

    [Fact]
    public void Commit_LeavesTheDataItsPayloadsShareAsItWas()
    {
        var archive = LoadRepaired("n100f");
        var streamData = archive.Roots.OfType<AssetStream>().Single().Data;
        byte[] data = streamData.Data;
        byte[] before = [.. data];
        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];
        byte[] payload = asset.Data.ToArray();

        session.Commit();

        Assert.NotSame(data, streamData.Data);
        Assert.Equal(before, data);
        Assert.Equal(payload, asset.Data.ToArray());
    }

    /// <summary>
    /// <paramref name="game"/>'s fixture with two odd-sized assets added and committed, so the data has a
    /// gap between assets, and the first gap given a byte other than fill: only replaying the captured gap
    /// reproduces it.
    /// </summary>
    private static byte[] CanonicalWithAnOddGap(string game)
    {
        var archive = LoadRepaired(game);
        using (var session = archive.OpenAssets())
        {
            foreach (var (name, size) in new[] { ("odd gap 1", 5), ("odd gap 2", 7) })
            {
                var asset = new GenericAsset(AssetType.Model) { Name = name };
                asset.SetUnparsedTail([.. Enumerable.Range(1, size).Select(i => (byte)i)]);
                asset.CalculateId();
                session.Layers[0].Add(asset);
            }
        }
        byte[] bytes = Save(archive);
        var headers = Archive.Load(new MemoryStream(bytes), SerializerFor(game))
            .Roots.OfType<Dictionary>().Single().AssetTable.Headers
            .Where(h => h.Size > 0).OrderBy(h => h.Offset).ToList();
        var (before, _) = headers.Zip(headers.Skip(1)).First(pair => pair.First.Offset + pair.First.Size < pair.Second.Offset);
        bytes[before.Offset + before.Size] ^= 0xFF;
        return bytes;
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void Commit_FirstAssetsReplacedInPlaceByIdenticalOnes_ReproducesTheArchive(string game)
    {
        byte[] original = CanonicalWithAnOddGap(game);
        var archive = Archive.Load(new MemoryStream(original), SerializerFor(game));
        var source = Archive.Load(new MemoryStream(original), SerializerFor(game)).OpenAssets();
        var sourceById = source.Layers.SelectMany(l => l.Assets).ToDictionary(a => a.Id);
        var session = archive.OpenAssets();

        // Each layer's first asset, the one Remove then Add would move furthest.
        foreach (var layer in session.Layers.Where(l => l.Assets.Count > 1))
        {
            var existing = layer.Assets[0];
            var replacement = sourceById[existing.Id];
            replacement.Layer!.Remove(replacement);
            layer.Replace(existing, replacement);
        }
        session.Commit();

        Assert.Empty(session.ChangedAssets);
        Assert.Equal(original, Save(archive));
    }

    [Fact]
    public void Commit_EditedAsset_ReportsItChanged()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();
        var asset = (PayloadAsset)session.Layers[0].Assets[0];
        asset.Data = (byte[])[0x01, 0x02, 0x03, 0x04];

        session.Commit();

        Assert.Equal([asset.Id], session.ChangedAssets);
    }

    [Fact]
    public void Commit_EditedAsset_SurvivesAReopen()
    {
        var archive = Archive.Load(new MemoryStream(Canonical("n100f")), SerializerFor("n100f"));
        using (var session = archive.OpenAssets())
            ((PayloadAsset)session.Layers[0].Assets[0]).Data = (byte[])[0xAA, 0xBB, 0xCC, 0xDD];

        var reopened = Archive.Load(new MemoryStream(Save(archive)), SerializerFor("n100f"));
        using var verify = reopened.OpenAssets();

        Assert.Equal<byte>([0xAA, 0xBB, 0xCC, 0xDD], ((PayloadAsset)verify.Layers[0].Assets[0]).Data.ToArray());
    }

    [Fact]
    public void Commit_ResizedAsset_UpdatesItsRecordedSize()
    {
        var archive = Archive.Load(new MemoryStream(Canonical("n100f")), SerializerFor("n100f"));
        using (var session = archive.OpenAssets())
            ((PayloadAsset)session.Layers[0].Assets[0]).Data = new byte[64];

        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();

        Assert.Equal(64u, header.Size);
    }

    [Fact]
    public void Commit_CalledTwice_IsANoOp()
    {
        var archive = LoadRepaired("n100f");
        var session = archive.OpenAssets();

        session.Commit();
        byte[] first = Save(archive);
        session.Commit();

        Assert.Equal(first, Save(archive));
    }

    [Fact]
    public void Dispose_WithoutExplicitCommit_StillCommits()
    {
        var archive = LoadRepaired("n100f");
        var dictionary = archive.Roots.OfType<Dictionary>().Single();

        using (archive.OpenAssets()) { }

        Assert.Equal(["ATOC", "LTOC"], dictionary.Children.Select(child => child.Tag));
    }

    [Fact]
    public void CreateLayer_NoLayerOfThatType_AppendsToTheEnd()
    {
        using var session = LoadRepaired("bfbb").OpenAssets();

        var created = session.CreateLayer(LayerType.Cutscene);

        Assert.Same(created, session.Layers[^1]);
    }

    [Fact]
    public void CreateLayer_LayerOfThatTypeExists_PlacesItAfterTheLastOne()
    {
        using var session = LoadRepaired("bfbb").OpenAssets();
        var first = session.CreateLayer(LayerType.Cutscene);
        var divider = session.CreateLayer(LayerType.SoundTable);

        var second = session.CreateLayer(LayerType.Cutscene);

        Assert.Equal([first, second, divider], session.Layers.TakeLast(3));
    }

    [Fact]
    public void CreateLayer_ThenCommit_WritesItToTheLayerTable()
    {
        var archive = LoadRepaired("bfbb");

        using (var session = archive.OpenAssets())
            session.CreateLayer(LayerType.Cutscene);

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal(LayerType.Cutscene, dictionary.LayerTable.Headers.Last().Type);
    }

    /// <summary>
    /// A session over five empty layers, of types that tell them apart, each named after its type in
    /// the archive's <see cref="HIPB"/>.
    /// </summary>
    private static (AssetSession Session, HIPB Hipb, Layer[] Layers) OpenNamedLayers()
    {
        var archive = WithTrailingHIPB(LoadRepaired("bfbb"));
        var session = archive.OpenAssets();
        session.RemoveLayer(session.Layers.Single());

        var hipb = archive.Roots.OfType<HIPB>().Single();
        LayerType[] types = [LayerType.Default, LayerType.Texture, LayerType.BSP, LayerType.Model, LayerType.Animation];
        for (int i = 0; i < types.Length; i++)
        {
            session.InsertLayer(i, types[i]);
            hipb.LayerNames[i] = types[i].ToString();
        }

        return (session, hipb, [.. session.Layers]);
    }

    private static void AssertEachNameIsOnItsLayer(AssetSession session, HIPB hipb)
    {
        Assert.Equal(
            session.Layers.Select((layer, i) => (i, layer.Type.ToString())),
            hipb.LayerNames.OrderBy(name => name.Key).Select(name => (name.Key, name.Value)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(5)]
    public void InsertLayer_AtIndex_PlacesItThereAndShiftsTheRest(int index)
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        var inserted = session.InsertLayer(index, LayerType.Cutscene);

        Assert.Same(inserted, session.Layers[index]);
        Assert.Equal(LayerType.Cutscene, inserted.Type);
        Assert.Equal([.. layers[..index], inserted, .. layers[index..]], session.Layers);
        Assert.False(hipb.LayerNames.ContainsKey(index));
        hipb.LayerNames[index] = nameof(LayerType.Cutscene);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(int.MaxValue)]
    public void InsertLayer_IndexOutOfRange_ThrowsAndLeavesTheLayers(int index)
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        Assert.Throws<ArgumentOutOfRangeException>(() => session.InsertLayer(index, LayerType.Cutscene));

        Assert.Equal(layers, session.Layers);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Fact]
    public void CreateLayer_BeforeNamedLayers_KeepsEachNameOnItsLayer()
    {
        var (session, hipb, _) = OpenNamedLayers();
        using var __ = session;

        session.CreateLayer(LayerType.Texture);

        Assert.False(hipb.LayerNames.ContainsKey(2));
        hipb.LayerNames[2] = nameof(LayerType.Texture);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void RemoveLayer_OfThisSession_RemovesItAndItsName(int index)
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        Assert.True(session.RemoveLayer(layers[index]));

        Assert.Equal([.. layers[..index], .. layers[(index + 1)..]], session.Layers);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Fact]
    public void RemoveLayer_NotOfThisSession_ReturnsFalseAndLeavesTheLayers()
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        Assert.False(session.RemoveLayer(new Layer { Type = LayerType.Texture }));

        Assert.Equal(layers, session.Layers);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Fact]
    public void RemoveLayer_ThenCommit_DropsItsAssetsButForOneMovedOut()
    {
        var archive = LoadRepaired("bfbb");
        var kept = new SurfaceAsset { Name = "kept", Id = new AssetId(0x00000005) };

        using (var session = archive.OpenAssets())
        {
            var removed = session.Layers.Single();
            removed.Add(kept);
            session.RemoveLayer(removed);
            removed.Remove(kept);
            session.CreateLayer(LayerType.Default).Add(kept);
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal([kept.Id.Value], dictionary.AssetTable.Headers.Select(h => h.Id));
        Assert.Equal([kept.Id.Value], dictionary.LayerTable.Headers.Single().AssetIds);
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(4, 0)]
    [InlineData(1, 3)]
    [InlineData(3, 1)]
    [InlineData(2, 3)]
    [InlineData(2, 2)]
    public void MoveLayer_ToIndex_EndsUpThereWithEachNameOnItsLayer(int from, int to)
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        session.MoveLayer(layers[from], to);

        Assert.Same(layers[from], session.Layers[to]);
        Assert.Equal(layers.Where(layer => layer != layers[from]), session.Layers.Where(layer => layer != layers[from]));
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void MoveLayer_IndexOutOfRange_ThrowsAndLeavesTheLayers(int index)
    {
        var (session, hipb, layers) = OpenNamedLayers();
        using var _ = session;

        Assert.Throws<ArgumentOutOfRangeException>(() => session.MoveLayer(layers[1], index));

        Assert.Equal(layers, session.Layers);
        AssertEachNameIsOnItsLayer(session, hipb);
    }

    [Fact]
    public void MoveLayer_NotOfThisSession_ThrowsArgumentException()
    {
        using var session = LoadRepaired("bfbb").OpenAssets();

        Assert.Throws<ArgumentException>("layer", () => session.MoveLayer(new Layer(), 0));
    }

    [Fact]
    public void MoveLayer_ThenCommit_ReopensInTheNewOrderWithEachAssetsValues()
    {
        var archive = WithTrailingHIPB(LoadRepaired("bfbb"));
        using (var session = archive.OpenAssets())
        {
            session.InsertLayer(0, LayerType.Default)
                .Add(new SurfaceAsset { Name = "first", Id = new AssetId(5), Friction = 0.25f });
            session.InsertLayer(1, LayerType.Default)
                .Add(new SurfaceAsset { Name = "second", Id = new AssetId(6), Friction = 0.75f });
            archive.Roots.OfType<HIPB>().Single().LayerNames[0] = "First";
        }
        var reopened = Archive.Load(new MemoryStream(Save(archive)), SerializerFor("bfbb"));
        using (var session = reopened.OpenAssets()) session.MoveLayer(session.Layers[0], 1);

        var result = Archive.Load(new MemoryStream(Save(reopened)), SerializerFor("bfbb"));
        var view = result.ReadAssets();

        Assert.Empty(view.Diagnostics);
        Assert.Equal(
            [("second", 0.75f), ("first", 0.25f)],
            view.Layers.Take(2).Select(layer => Assert.IsType<SurfaceAsset>(layer.Assets.Single()))
                .Select(surface => (surface.Name, surface.Friction)));
        Assert.Equal([KeyValuePair.Create(1, "First")], result.Roots.OfType<HIPB>().Single().LayerNames);
    }

    /// <summary>A name past the last layer names nothing, and a new layer mustn't pick it up.</summary>
    [Fact]
    public void InsertLayer_WithANamePastTheLastLayer_LeavesTheNewLayerUnnamed()
    {
        var (session, hipb, _) = OpenNamedLayers();
        using var __ = session;
        hipb.LayerNames[5] = "Stale";

        session.InsertLayer(5, LayerType.Cutscene);

        Assert.False(hipb.LayerNames.ContainsKey(5));
        Assert.Equal("Stale", hipb.LayerNames[6]);
    }

    [Fact]
    public void RemoveLayer_AfterCommit_LeavesTheArchivesNames()
    {
        var (session, hipb, layers) = OpenNamedLayers();
        session.Commit();

        session.RemoveLayer(layers[0]);

        Assert.Equal(nameof(LayerType.Default), hipb.LayerNames[0]);
        Assert.Equal(5, hipb.LayerNames.Count);
    }

    /// <summary>
    /// The whole authoring path end to end: an asset built from its own constructor carries the
    /// right <see cref="AssetType"/> without the caller naming one, so it reaches the header it
    /// belongs in and is written by its own codec rather than the fallback.
    /// </summary>
    [Fact]
    public void Commit_AssetBuiltFromItsConstructor_WritesUnderItsOwnType()
    {
        var archive = LoadRepaired("bfbb");

        using (var session = archive.OpenAssets())
        {
            var surface = new SurfaceAsset { Name = "probe_surface", Friction = 0.5f };
            surface.CalculateId();
            session.CreateLayer(LayerType.Default).Add(surface);
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var header = dictionary.AssetTable.Headers.Single(h => h.Debug.Name == "probe_surface");
        Assert.Equal(AssetType.Surface, header.Type);
    }

    [Fact]
    public void Commit_WhenOriginalAtocSorted_InsertsNewAssetsInAscendingUnsignedIdOrder()
    {
        var archive = LoadRepaired("n100f");

        using (var session = archive.OpenAssets())
        {
            var layer = session.Layers[0];
            layer.Add(new SurfaceAsset { Name = "low_id", Id = new AssetId(0x00000005) });
            layer.Add(new SurfaceAsset { Name = "high_id", Id = new AssetId(0xFFFFFFFE) });
            layer.Add(new SurfaceAsset { Name = "mid_id", Id = new AssetId(0x80000000) });
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var ids = dictionary.AssetTable.Headers.Select(h => h.Id).ToList();

        for (int i = 1; i < ids.Count; i++)
            Assert.True(ids[i - 1] <= ids[i], $"ATOC not sorted: {ids[i - 1]:X8} > {ids[i]:X8} at index {i}");

        Assert.Equal(0x00000005u, ids.First());
        Assert.Equal(0xFFFFFFFEu, ids.Last());
    }

    [Fact]
    public void Commit_WhenOriginalAtocUnsorted_AppendsNewAssetsToEnd()
    {
        var archive = LoadRepaired("bfbb", SerializerFor("bfbb"), dict =>
        {
            var existing = dict.AssetTable.Headers.Single();
            var second = new AssetHeader
            {
                Id = 2000,
                Type = existing.Type,
                Size = existing.Size,
                Offset = existing.Offset,
                Plus = existing.Plus,
                Flags = existing.Flags,
                Debug = new AssetDebug { Name = "second" }
            };
            dict.AssetTable.Headers = [second, existing];
            dict.LayerTable.Headers.First().AssetIds = [2000, existing.Id];
            dict.LayerTable.Headers.First().AssetCount = 2;
        });

        using (var session = archive.OpenAssets())
        {
            var layer = session.Layers[0];
            layer.Add(new SurfaceAsset { Name = "new_asset", Id = new AssetId(0x00000001) });
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var headers = dictionary.AssetTable.Headers.ToList();

        Assert.Equal(0x00000001u, headers.Last().Id);
    }

    [Fact]
    public void Commit_WhenOriginalAtocUnsorted_DropsRemovedAssetsAndAppendsNewOnes()
    {
        uint existingId = 0;
        var archive = LoadRepaired("bfbb", SerializerFor("bfbb"), dict =>
        {
            var existing = dict.AssetTable.Headers.Single();
            existingId = existing.Id;
            var second = new AssetHeader
            {
                Id = 2000,
                Type = existing.Type,
                Size = existing.Size,
                Offset = existing.Offset,
                Plus = existing.Plus,
                Flags = existing.Flags,
                Debug = new AssetDebug { Name = "second" }
            };
            var third = new AssetHeader
            {
                Id = 1000,
                Type = existing.Type,
                Size = existing.Size,
                Offset = existing.Offset,
                Plus = existing.Plus,
                Flags = existing.Flags,
                Debug = new AssetDebug { Name = "third" }
            };
            dict.AssetTable.Headers = [second, existing, third];
            dict.LayerTable.Headers.First().AssetIds = [2000, existing.Id, 1000];
            dict.LayerTable.Headers.First().AssetCount = 3;
        });

        using (var session = archive.OpenAssets())
        {
            var layer = session.Layers[0];
            layer.Remove(layer.Assets.Single(asset => asset.Id == new AssetId(2000)));
            layer.Add(new SurfaceAsset { Name = "new_asset", Id = new AssetId(0x00000001) });
        }

        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        Assert.Equal([existingId, 1000u, 0x00000001u], dictionary.AssetTable.Headers.Select(h => h.Id));
    }

    /// <summary>
    /// A new archive holding two Counters that share one ID but not their contents. The archive's
    /// original table is empty, and so sorted.
    /// </summary>
    private static (Archive Archive, AssetSession Session, CounterAsset First, CounterAsset Second) TwoAssetsSharingAnId()
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        var session = archive.OpenAssets();
        var first = new CounterAsset { Name = "shared", InitialValue = 11 };
        var second = new CounterAsset { Name = "shared", InitialValue = 22 };
        first.CalculateId();
        second.CalculateId();
        var layer = session.CreateLayer(LayerType.Default);
        layer.Add(first);
        layer.Add(second);
        return (archive, session, first, second);
    }

    [Fact]
    public void Commit_TwoAssetsSharingAnId_ListsEachInLoadOrder()
    {
        var (archive, session, first, _) = TwoAssetsSharingAnId();

        session.Commit();

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers;
        Assert.Equal([first.Id.Value, first.Id.Value], headers.Select(h => h.Id));
        Assert.Equal(2u, archive.Roots.OfType<Package>().Single().Counts.AssetCount);
    }

    [Fact]
    public void Commit_TwoAssetsSharingAnId_WritesEachOnesOwnBytes()
    {
        var (archive, session, first, second) = TwoAssetsSharingAnId();

        session.Commit();

        var saved = new MemoryStream();
        archive.Save(saved);
        byte[] file = saved.ToArray();
        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers;
        Assert.NotEqual(first.ComputedChecksum, second.ComputedChecksum);
        Assert.Equal(
            [first.ComputedChecksum, second.ComputedChecksum],
            headers.Select(h => Crc32Mpeg2.Compute(file.AsSpan((int)h.Offset, (int)h.Size))));
    }

    [Fact]
    public void Commit_TwoNewAssetsSharingAnId_ReportsTheIdChangedOnce()
    {
        var (_, session, first, _) = TwoAssetsSharingAnId();

        session.Commit();

        Assert.Equal([first.Id], session.ChangedAssets);
    }

    [Fact]
    public void Commit_OriginalAtocListingAnIdTwice_ListsItsOneAssetOnce()
    {
        uint assetId = 0;
        var archive = LoadRepaired("bfbb", SerializerFor("bfbb"), dict =>
        {
            var existing = dict.AssetTable.Headers.Single();
            assetId = existing.Id;
            var again = new AssetHeader
            {
                Id = existing.Id,
                Type = existing.Type,
                Size = existing.Size,
                Offset = existing.Offset,
                Plus = existing.Plus,
                Flags = existing.Flags,
                Debug = new AssetDebug { Name = "again" }
            };
            dict.AssetTable.Headers = [existing, again];
        });

        archive.OpenAssets().Commit();

        var headers = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers;
        Assert.Equal([assetId], headers.Select(h => h.Id));
    }

    private static Archive UnofficialTssm() => Archive.Load(
        new MemoryStream(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "unofficial", "tssm.hip"))),
        GameVersion.TSSM, Platform.GameCube);

    private static byte[] WrittenAlone(Asset asset, FormatProfile profile)
    {
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    /// <summary>
    /// Commits <paramref name="archive"/> after <paramref name="edit"/>, and asserts each asset's bytes in the
    /// data are what its codec writes for it alone, from position 0.
    /// </summary>
    private static void AssertCommitLaysOutWhatCodecsWriteAlone(Archive archive, Action<AssetSession> edit)
    {
        var session = archive.OpenAssets();
        edit(session);
        var assets = session.Layers.SelectMany(layer => layer.Assets).ToList();

        session.Commit();

        var view = archive.ReadAssets();
        var written = view.Layers.SelectMany(layer => layer.Assets).ToDictionary(asset => asset.Id);
        Assert.All(assets, asset =>
            Assert.Equal(WrittenAlone(asset, archive.Serializer.Profile), view.GetBytes(written[asset.Id]).ToArray()));
    }

    // Commit writes every asset through one stream, emptied before each.
    [Fact]
    public void Commit_EveryAsset_LaysOutWhatItsCodecWritesAlone() =>
        AssertCommitLaysOutWhatCodecsWriteAlone(UnofficialTssm(), session =>
        {
            foreach (var asset in session.Layers.SelectMany(layer => layer.Assets).OfType<PayloadAsset>().Take(3))
                asset.LoadFrom(new MemoryStream([0x5A, 0x00, 0xC3]));
        });

    // Its padding aligns the position its codec writes at, so it pads as it would from position 0 only
    // if the stream is emptied, not just written past, before it.
    [Fact]
    public void Commit_NavigationMesh_LaysOutWhatItsCodecWritesAlone() =>
        AssertCommitLaysOutWhatCodecsWriteAlone(LoadRepaired("incredibles"), session =>
        {
            var mesh = Tests.Serialization.NavigationMeshAssetTests.Read(Tests.Serialization.NavigationMeshAssetTests.IncrediblesData());
            mesh.Name = "mesh";
            mesh.CalculateId();
            session.Layers[0].Add(mesh);
        });

    /// <summary>A TSSM GameCube archive of one layer of <paramref name="count"/> textures, each <paramref name="size"/> bytes.</summary>
    private static Archive WithTextures(int count, int size)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.GameCube));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Texture);
            for (int i = 0; i < count; i++)
            {
                byte[] data = new byte[size];
                data.AsSpan().Fill((byte)(i + 1));
                var texture = new GenericPayloadAsset(AssetType.Texture) { Name = $"texture_{i}", Data = data };
                texture.CalculateId();
                layer.Add(texture);
            }
        }
        return Archive.Load(new MemoryStream(Save(archive)), archive.Serializer);
    }

    // Payloads are laid out once, straight into the data: no copy per payload, and no buffer that grows
    // by doubling. A commit used to allocate six times the data.
    [Fact]
    public void Commit_LargePayloads_AllocatesAboutTheDataOnce()
    {
        const int Count = 4, Size = 1 << 20;
        var archive = WithTextures(Count, Size);
        var session = archive.OpenAssets();

        long allocated = Allocations.Of(session.Commit);

        long data = archive.Roots.OfType<AssetStream>().Single().Data.Data.Length;
        Assert.True(data >= Count * Size);
        Assert.True(allocated < data * 5 / 4, $"Committing {data} bytes of data allocated {allocated}.");
    }
}

