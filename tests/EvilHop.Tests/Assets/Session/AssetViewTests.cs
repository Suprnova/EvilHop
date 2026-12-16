using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public class AssetViewTests
{
    public static TheoryData<Platform> AllPlatforms => [Platform.GameCube, Platform.Xbox, Platform.PlayStation2];

    private const int CountersLayer = 0;
    private const int EmptyAssetLayer = 1;
    private const int EmptyLayer = 2;
    private const byte GapMarker = 0xAB;

    /// <summary>
    /// A TSSM archive laid out by the serializer: two Counters in one layer, with the gap between
    /// them overwritten by <see cref="GapMarker"/> so it isn't flat fill, a layer holding only a
    /// zero-size asset, and an empty layer.
    /// </summary>
    private static byte[] Fixture(Platform platform)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, platform));
        using (var session = archive.OpenAssets())
        {
            var counters = session.CreateLayer(LayerType.Default);
            counters.Add(new CounterAsset { Id = new AssetId(1), Name = "first", InitialValue = 3 });
            counters.Add(new CounterAsset { Id = new AssetId(2), Name = "second", InitialValue = 5 });
            session.CreateLayer(LayerType.Texture).Add(new EmptyAsset(AssetType.Texture) { Id = new AssetId(3) });
            session.CreateLayer(LayerType.Model);
        }

        byte[] bytes = Save(archive);
        var (first, second) = (Header(bytes, platform, 1), Header(bytes, platform, 2));
        bytes.AsSpan((int)(first.Offset + first.Size), (int)(second.Offset - first.Offset - first.Size)).Fill(GapMarker);
        return bytes;
    }

    private static Archive Load(byte[] bytes, Platform platform) =>
        Archive.Load(new MemoryStream(bytes), GameVersion.TSSM, platform);

    private static AssetHeader Header(byte[] bytes, Platform platform, uint id) =>
        Load(bytes, platform).Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single(h => h.Id == id);

    private static byte[] Save(Archive archive)
    {
        using var stream = new MemoryStream();
        archive.Save(stream);
        return stream.ToArray();
    }

    private static Asset AssetOf(AssetView view, uint id) =>
        view.Layers.SelectMany(layer => layer.Assets).Single(asset => asset.Id.Value == id);

    private static object Summary(IReadOnlyList<Layer> layers, IReadOnlyList<AssetDiagnostic> diagnostics) => new
    {
        Layers = string.Join(";", layers.Select(layer =>
            $"{layer.Type}:{string.Join(",", layer.Assets.Select(a => $"{a.GetType().Name}/{a.Type}/{a.Id}/{a.Name}"))}")),
        Diagnostics = string.Join(";", diagnostics)
    };

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void ReadAssets_ParsesWhatASessionDoes(Platform platform)
    {
        byte[] bytes = Fixture(platform);
        var expected = Load(bytes, platform).OpenAssets();

        var view = Load(bytes, platform).ReadAssets();

        Assert.Equal(Summary(expected.Layers, expected.Diagnostics), Summary(view.Layers, view.Diagnostics));
    }

    [Fact]
    public void ReadAssets_AssetOutsideTheData_DegradesAndReportsAsASessionDoes()
    {
        static Archive Broken()
        {
            var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);
            archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single(h => h.Id == 2).Offset = 0xFFFFFF00;
            return archive;
        }
        var expected = Broken().OpenAssets();

        var view = Broken().ReadAssets();

        Assert.NotEmpty(view.Diagnostics);
        Assert.Equal(Summary(expected.Layers, expected.Diagnostics), Summary(view.Layers, view.Diagnostics));
        Assert.True(view.GetBytes(AssetOf(view, 2)).IsEmpty);
    }

    [Fact]
    public void ReadAssets_LeavesTheBlocksAttachedAndUnlocked()
    {
        byte[] bytes = Fixture(Platform.Xbox);
        var archive = Load(bytes, Platform.Xbox);
        var roots = archive.Roots.ToList();
        var dictionary = archive.Roots.OfType<Dictionary>().Single();
        var table = dictionary.AssetTable;
        var header = table.Headers.First();

        archive.ReadAssets();

        Assert.Equal(roots, archive.Roots);
        Assert.Same(table, dictionary.AssetTable);
        header.Id = header.Id;
        Assert.Equal(bytes, Save(archive));
    }

    [Fact]
    public void ReadAssets_SerializerStatingNoPlatform_ThrowsInvalidOperationException()
    {
        var archive = Archive.Load(new MemoryStream(Fixture(Platform.Xbox)), GameVersion.TSSM);

        Assert.Throws<InvalidOperationException>(() => archive.ReadAssets());
    }

    [Fact]
    public void ReadAssets_WithPlatform_OnSerializerStatingNone_ReadsWithThatPlatform()
    {
        var archive = Archive.Load(new MemoryStream(Fixture(Platform.Xbox)), GameVersion.TSSM);

        var view = archive.ReadAssets(Platform.Xbox);

        Assert.Equal(Platform.Xbox, view.Profile.Platform);
        Assert.Equal(3, ((CounterAsset)AssetOf(view, 1)).InitialValue);
    }

    [Fact]
    public void ReadAssets_WithPlatform_ConflictingWithTheStatedOne_ThrowsInvalidOperationException()
    {
        var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);

        Assert.Throws<InvalidOperationException>(() => archive.ReadAssets(Platform.GameCube));
    }

    [Fact]
    public void ReadAssets_WhileASessionIsOpen_ThrowsInvalidOperationException()
    {
        var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);

        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(() => archive.ReadAssets());
    }

    [Fact]
    public void ReadAssets_AfterTheOpenSessionCommits_Reads()
    {
        var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);
        archive.OpenAssets().Commit();

        var view = archive.ReadAssets();

        Assert.Equal(3, ((CounterAsset)AssetOf(view, 1)).InitialValue);
    }

    [Fact]
    public void ReadAssets_ThenASessionChangesAnAsset_KeepsWhatWasRead()
    {
        var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);
        var view = archive.ReadAssets();
        byte[] before = view.GetBytes(AssetOf(view, 1)).ToArray();

        using (var session = archive.OpenAssets())
            session.Layers[CountersLayer].Assets.OfType<CounterAsset>().First().InitialValue = 9;

        Assert.Equal(3, ((CounterAsset)AssetOf(view, 1)).InitialValue);
        Assert.Equal(before, view.GetBytes(AssetOf(view, 1)).ToArray());
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void GetBytes_IsEachAssetAsAuthored(Platform platform)
    {
        byte[] bytes = Fixture(platform);
        var view = Load(bytes, platform).ReadAssets();

        foreach (uint id in new uint[] { 1, 2 })
        {
            var header = Header(bytes, platform, id);
            Assert.Equal(bytes.AsSpan((int)header.Offset, (int)header.Size), view.GetBytes(AssetOf(view, id)).Span);
        }
    }

    [Fact]
    public void GetBytes_ZeroSizeAsset_IsEmpty()
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();

        Assert.True(view.GetBytes(AssetOf(view, 3)).IsEmpty);
    }

    [Fact]
    public void GetBytes_AfterTheAssetsIdChanges_StillAnswers()
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();
        var asset = AssetOf(view, 1);
        int expected = view.GetBytes(asset).Length;

        asset.Id = new AssetId(2);

        Assert.Equal(expected, view.GetBytes(asset).Length);
    }

    [Fact]
    public void GetBytes_AssetOfAnotherView_ThrowsArgumentException()
    {
        byte[] bytes = Fixture(Platform.Xbox);
        var view = Load(bytes, Platform.Xbox).ReadAssets();
        var other = Load(bytes, Platform.Xbox).ReadAssets();

        Assert.Throws<ArgumentException>(() => view.GetBytes(AssetOf(other, 1)));
    }

    [Fact]
    public void GetBytes_AssetNeverRead_ThrowsArgumentException()
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();

        Assert.Throws<ArgumentException>(() => view.GetBytes(new CounterAsset()));
    }

    [Fact]
    public void LayerOf_GivesEachAssetsLayerAsRead()
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();
        var moved = AssetOf(view, 3);
        view.Layers[EmptyAssetLayer].Remove(moved);
        view.Layers[EmptyLayer].Add(moved);

        Assert.Equal(CountersLayer, view.LayerOf(AssetOf(view, 1)));
        Assert.Equal(CountersLayer, view.LayerOf(AssetOf(view, 2)));
        Assert.Equal(EmptyAssetLayer, view.LayerOf(moved));
    }

    /// <summary>The Xbox fixture, loaded, with asset <paramref name="id"/>'s stored checksum set to <paramref name="stored"/>.</summary>
    private static Archive WithStoredChecksum(uint id, uint stored)
    {
        var archive = Load(Fixture(Platform.Xbox), Platform.Xbox);
        archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single(h => h.Id == id).Debug.Checksum = stored;
        return archive;
    }

    [Theory]
    [InlineData(1u)]
    [InlineData(3u)] // zero-size
    public void ReadAssets_Asset_ReportsTheChecksumOfItsBytes(uint id)
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();
        var asset = AssetOf(view, id);

        Assert.Equal(Crc32Mpeg2.Compute(view.GetBytes(asset).Span), asset.Physical.Checksum);
        Assert.Equal(Crc32Mpeg2.Compute(view.GetBytes(asset).Span), asset.ComputedChecksum);
    }

    [Theory]
    [InlineData(0xDEADBEEFu)]
    [InlineData(0x00000000u)]
    public void ReadAssets_AssetWithAWrongStoredChecksum_ReportsTheStoredOne(uint wrong)
    {
        var view = WithStoredChecksum(1, wrong).ReadAssets();

        Assert.Equal(wrong, AssetOf(view, 1).Physical.Checksum);
    }

    [Fact]
    public void ReadAssets_AssetWithAWrongStoredChecksum_AssigningItsBytesHashDropsTheOverride()
    {
        var view = WithStoredChecksum(1, 0xDEADBEEF).ReadAssets();
        var asset = AssetOf(view, 1);
        uint hash = Crc32Mpeg2.Compute(view.GetBytes(asset).Span);

        asset.Physical.Checksum = hash;

        Assert.Equal(hash, asset.Physical.Checksum);
        Assert.Equal(hash, asset.ComputedChecksum);
    }

    [Fact]
    public void ReadAssets_AssetWithAWrongStoredChecksum_KeepsItInASessionItIsMovedTo()
    {
        const uint wrong = 0xDEADBEEF;
        var view = WithStoredChecksum(1, wrong).ReadAssets();
        var asset = AssetOf(view, 1);
        view.Layers[CountersLayer].Remove(asset);
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));

        using (var session = archive.OpenAssets())
            session.CreateLayer(LayerType.Default).Add(asset);

        Assert.Equal(wrong, archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single().Debug.Checksum);
    }

    [Fact]
    public void ReadAssets_AssetMovedIntoASessionAndEdited_TracksItsNewData()
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();
        var asset = (CounterAsset)AssetOf(view, 1);
        view.Layers[CountersLayer].Remove(asset);
        asset.InitialValue = 9;
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        using (var session = archive.OpenAssets())
            session.CreateLayer(LayerType.Default).Add(asset);
        var header = archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single();
        byte[] bytes = Save(archive);

        Assert.Equal(Crc32Mpeg2.Compute(bytes.AsSpan((int)header.Offset, (int)header.Size)), header.Debug.Checksum);
    }

    /// <summary>A TSSM GameCube archive of one texture of <paramref name="size"/> bytes, each 0x5A.</summary>
    private static Archive WithTexture(int size)
    {
        byte[] data = new byte[size];
        data.AsSpan().Fill(0x5A);
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.GameCube));
        using (var session = archive.OpenAssets())
            session.CreateLayer(LayerType.Texture).Add(new GenericPayloadAsset(AssetType.Texture) { Id = new AssetId(7), Data = data });
        return Load(Save(archive), Platform.GameCube);
    }

    private static PayloadAsset PayloadOf(IReadOnlyList<Layer> layers) => (PayloadAsset)layers.Single().Assets.Single();

    // The view keeps its own copy of the data for as long as it lives, so its payloads share that rather
    // than each copying their part.
    [Fact]
    public void ReadAssets_Payload_SharesTheViewsBytes()
    {
        var view = WithTexture(64).ReadAssets();
        var payload = PayloadOf(view.Layers);

        Assert.True(payload.Data.Equals(view.GetBytes(payload)));
    }

    [Fact]
    public void ReadAssets_ThenTheArchivesDataIsOverwritten_KeepsThePayloadAsRead()
    {
        var archive = WithTexture(64);
        var payload = PayloadOf(archive.ReadAssets().Layers);

        archive.Roots.OfType<AssetStream>().Single().Data.Data.AsSpan().Fill(0xC3);

        Assert.All(payload.Data.ToArray(), b => Assert.Equal(0x5A, b));
    }

    // A session's payloads own their bytes instead: the archive's data goes once it's open, and a payload
    // dropped from the session frees its own.
    [Fact]
    public void OpenAssets_Payload_OwnsItsBytes()
    {
        using var session = WithTexture(64).OpenAssets();
        var payload = PayloadOf(session.Layers);

        Assert.True(System.Runtime.InteropServices.MemoryMarshal.TryGetArray(payload.Data, out var segment));
        Assert.Equal(64, segment.Array!.Length);
    }

    [Fact]
    public void Describe_Payload_AllocatesNoCopyOfIt()
    {
        const int Size = 1 << 20;
        var view = WithTexture(Size).ReadAssets();
        var payload = PayloadOf(view.Layers);

        long allocated = Allocations.Of(() => view.Describe(payload));

        Assert.True(allocated < Size / 16, $"Describing a payload of {Size} bytes allocated {allocated}.");
    }

    [Fact]
    public void LayerOf_AssetOfAnotherView_ThrowsArgumentException()
    {
        byte[] bytes = Fixture(Platform.Xbox);
        var view = Load(bytes, Platform.Xbox).ReadAssets();
        var other = Load(bytes, Platform.Xbox).ReadAssets();

        Assert.Throws<ArgumentException>(() => view.LayerOf(AssetOf(other, 1)));
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void GetLayerImage_SpansTheFirstAssetsStartToTheLastOnesEndWithTheGapBetween(Platform platform)
    {
        byte[] bytes = Fixture(platform);
        var (first, second) = (Header(bytes, platform, 1), Header(bytes, platform, 2));
        var view = Load(bytes, platform).ReadAssets();

        var image = view.GetLayerImage(CountersLayer);

        Assert.Equal(bytes.AsSpan((int)first.Offset, (int)(second.Offset + second.Size - first.Offset)), image.Span);
        Assert.Equal(GapMarker, image.Span[(int)first.Size]);
    }

    [Theory]
    [InlineData(EmptyAssetLayer)]
    [InlineData(EmptyLayer)]
    public void GetLayerImage_LayerWithoutBytes_IsEmpty(int layer)
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();

        Assert.True(view.GetLayerImage(layer).IsEmpty);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void GetLayerImage_IndexOutsideLayers_ThrowsArgumentOutOfRangeException(int layer)
    {
        var view = Load(Fixture(Platform.Xbox), Platform.Xbox).ReadAssets();

        Assert.Throws<ArgumentOutOfRangeException>(() => view.GetLayerImage(layer));
    }

    /// <summary>
    /// A Counter's initial value follows its 8-byte base prefix, in the platform's byte order: read
    /// in the wrong order, 3 is 768.
    /// </summary>
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void OpenReader_ReadsInThePlatformsByteOrder(Platform platform)
    {
        var view = Load(Fixture(platform), platform).ReadAssets();
        using var reader = view.OpenReader(AssetOf(view, 1));

        reader.BaseStream.Position = 8;

        Assert.Equal(3, reader.ReadInt16());
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void OpenLayerReader_ReadsTheImageInThePlatformsByteOrder(Platform platform)
    {
        byte[] bytes = Fixture(platform);
        var (first, second) = (Header(bytes, platform, 1), Header(bytes, platform, 2));
        var view = Load(bytes, platform).ReadAssets();
        using var reader = view.OpenLayerReader(CountersLayer);

        reader.BaseStream.Position = second.Offset - first.Offset + 8;

        Assert.Equal(5, reader.ReadInt16());
    }
}
