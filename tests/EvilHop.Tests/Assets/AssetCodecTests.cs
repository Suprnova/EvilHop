using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public class AssetCodecTests
{
    private readonly Archive archive;
    private readonly AssetData data;
    private readonly FormatProfile profile;

    public AssetCodecTests()
    {
        archive = Archive.Load(
            new MemoryStream(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "unofficial", "tssm.hip"))),
            GameVersion.TSSM, Platform.GameCube);
        data = archive.MeasureAssetData();
        profile = archive.Serializer.Profile;
    }

    /// <summary>The archive's headers whose bytes lie inside its asset data.</summary>
    private List<AssetHeader> Headers =>
        [.. archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Where(header => data.TryGetBytes(header, out _))];

    private byte[] BytesOf(AssetHeader header)
    {
        Assert.True(data.TryGetBytes(header, out var bytes));
        return bytes.ToArray();
    }

    [Fact]
    public void Read_EveryAssetOfAnArchive_ReadsAsAViewDoes()
    {
        var view = archive.ReadAssets();

        var headers = Headers;
        foreach (var expected in view.Layers.SelectMany(layer => layer.Assets))
        {
            if (headers.FirstOrDefault(header => header.Id == expected.Id.Value) is not { } header) continue;

            var asset = AssetCodec.Read(BytesOf(header), header, profile, out var diagnostic);

            Assert.Equal(view.Diagnostics.Where(d => d.AssetId == expected.Id).Select(d => d.Message).FirstOrDefault(), diagnostic?.Message);
            Assert.Equal(expected.GetType(), asset.GetType());
            Assert.Equal(expected.Id, asset.Id);
            Assert.Equal(expected.Name, asset.Name);
            Assert.Equal(expected.Support, asset.Support);
        }
    }

    [Fact]
    public void Write_EveryAssetOfAnArchive_WritesTheBytesItWasReadFrom()
    {
        foreach (var header in Headers)
        {
            byte[] bytes = BytesOf(header);
            var asset = AssetCodec.Read(bytes, header, profile, out _);

            Assert.Equal(bytes, AssetCodec.Write(asset, profile));
        }
    }

    [Fact]
    public void Write_Payload_ReturnsACopyOfItsBytes()
    {
        byte[] bytes = [0x01, 0x02, 0x03, 0x04];
        var asset = ReadPayload(bytes);

        byte[] written = AssetCodec.Write(asset, profile);
        Array.Fill(written, (byte)0xCD);

        Assert.Equal(bytes, AssetCodec.Write(asset, profile));
    }

    [Fact]
    public void Write_EmptyPayload_ReturnsNoBytes()
    {
        // A read of no bytes gives an untyped asset, so the payload is built.
        var asset = new GenericPayloadAsset(AssetType.BinkVideo);

        Assert.Empty(AssetCodec.Write(asset, profile));
    }

    [Fact]
    public void Write_LargePayload_AllocatesLittleMoreThanItsBytes()
    {
        const int size = 1024 * 1024;
        var asset = ReadPayload(new byte[size]);

        long allocated = Allocations.LeastOf(() => AssetCodec.Write(asset, profile));

        Assert.True(allocated < size * 3 / 2, $"Allocated {allocated} bytes for a {size}-byte payload.");
    }

    private Asset ReadPayload(byte[] bytes)
    {
        var header = new AssetHeader { Id = 0x1234, Type = AssetType.BinkVideo, Size = (uint)bytes.Length, Debug = new AssetDebug() };
        var asset = AssetCodec.Read(bytes, header, profile, out var diagnostic);
        Assert.Null(diagnostic);
        Assert.Equal(SupportState.Payload, asset.Support);
        return asset;
    }

    [Fact]
    public void Read_BytesThatFailToParse_ReturnsTheUntypedAssetAndADiagnostic()
    {
        var header = new AssetHeader { Id = 0x1234, Type = AssetType.Counter, Size = 3, Debug = new AssetDebug() };
        byte[] bytes = [0x01, 0x02, 0x03];

        var asset = AssetCodec.Read(bytes, header, profile, out var diagnostic);

        Assert.NotNull(diagnostic);
        Assert.Equal(new AssetId(0x1234), diagnostic.Value.AssetId);
        Assert.Contains("failed to parse", diagnostic.Value.Message, StringComparison.Ordinal);
        Assert.Equal(SupportState.Untyped, asset.Support);
        Assert.Equal(bytes, AssetCodec.Write(asset, profile));
    }

    [Fact]
    public void Read_SourceBytesChangedAfterwards_AssetKeepsItsOwnCopy()
    {
        var header = Headers.First(header => header.Size > 0);
        byte[] bytes = BytesOf(header);
        byte[] original = [.. bytes];
        var asset = AssetCodec.Read(bytes, header, profile, out _);

        Array.Fill(bytes, (byte)0xCD);

        Assert.Equal(original, AssetCodec.Write(asset, profile));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void Read_BytesNotTheHeadersSize_ThrowsArgumentException(int difference)
    {
        var header = Headers.First(header => header.Size > 0);
        byte[] bytes = new byte[header.Size + difference];

        Assert.Throws<ArgumentException>(() => AssetCodec.Read(bytes, header, profile, out _));
    }

    [Fact]
    public void Read_ProfileWithoutAPlatform_ThrowsArgumentException()
    {
        var header = Headers.First(header => header.Size > 0);
        var noPlatform = Serializer.Create(GameVersion.TSSM).Profile;

        Assert.Throws<ArgumentException>(() => AssetCodec.Read(BytesOf(header), header, noPlatform, out _));
    }

    [Fact]
    public void Write_ProfileWithoutAPlatform_ThrowsArgumentException()
    {
        var header = Headers.First(header => header.Size > 0);
        var asset = AssetCodec.Read(BytesOf(header), header, profile, out _);
        var noPlatform = Serializer.Create(GameVersion.TSSM).Profile;

        Assert.Throws<ArgumentException>(() => AssetCodec.Write(asset, noPlatform));
    }
}
