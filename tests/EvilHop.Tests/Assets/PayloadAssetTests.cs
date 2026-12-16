using EvilHop.Assets;
using EvilHop.Common;

namespace EvilHop.Tests.Assets;

public class PayloadAssetTests
{
    private sealed class TestPayloadAsset(AssetType type = AssetType.Model) : PayloadAsset(type);

    /// <summary>A stream that reads like a <see cref="MemoryStream"/> but can't seek, as a network or pipe stream can't.</summary>
    private sealed class ForwardOnlyStream(byte[] bytes) : MemoryStream(bytes)
    {
        public override bool CanSeek => false;
    }

    /// <summary>A stream whose <see cref="Length"/> is <paramref name="claimed"/>, whatever it holds: one that grew or shrank since asked.</summary>
    private sealed class MisreportedLengthStream(byte[] bytes, long claimed) : MemoryStream(bytes)
    {
        public override long Length => claimed;
    }

    private static readonly byte[] Contents = [0x61, 0x0E, 0xF3, 0x27, 0x9B, 0x40, 0xD5];

    [Fact]
    public void LoadFrom_StreamPartWayThrough_ReadsTheRest()
    {
        var asset = new TestPayloadAsset();
        using var stream = new MemoryStream(Contents) { Position = 3 };

        asset.LoadFrom(stream);

        Assert.Equal(Contents[3..], asset.Data.ToArray());
    }

    [Fact]
    public void LoadFrom_StreamThatCantSeek_ReadsItAll()
    {
        var asset = new TestPayloadAsset();
        using var stream = new ForwardOnlyStream(Contents);

        asset.LoadFrom(stream);

        Assert.Equal(Contents, asset.Data.ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)] // shorter than it holds
    [InlineData(20)] // longer than it holds
    public void LoadFrom_StreamMisreportingItsLength_ReadsWhatItHolds(long claimed)
    {
        var asset = new TestPayloadAsset();
        using var stream = new MisreportedLengthStream(Contents, claimed);

        asset.LoadFrom(stream);

        Assert.Equal(Contents, asset.Data.ToArray());
    }

    [Fact]
    public void LoadFrom_EmptyStream_LeavesNoData()
    {
        var asset = new TestPayloadAsset { Data = Contents };

        asset.LoadFrom(new MemoryStream());

        Assert.True(asset.Data.IsEmpty);
    }

    // A stream that knows its length is read straight into an array of that length, not through one that
    // grows by doubling and is then copied out.
    [Fact]
    public void LoadFrom_LargeSeekableStream_AllocatesAboutItsLengthOnce()
    {
        const int Size = 1 << 20;
        var asset = new TestPayloadAsset();
        using var stream = new MemoryStream(new byte[Size]);

        long allocated = Allocations.Of(() => asset.LoadFrom(stream));

        Assert.True(allocated < Size * 5 / 4, $"Loading {Size} bytes allocated {allocated}.");
    }

    [Fact]
    public void SaveToFile_ThenLoadFromFile_RoundTripsData()
    {
        byte[] original = [0xDE, 0xAD, 0xBE, 0xEF];
        var asset = new TestPayloadAsset { Data = original };
        string path = Path.GetTempFileName();

        try
        {
            asset.SaveToFile(path);
            var loaded = new TestPayloadAsset();
            loaded.LoadFromFile(path);

            Assert.Equal(original, loaded.Data.ToArray());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void DataChecksum_IsTheHashOfData()
    {
        byte[] data = [0x10, 0x9C, 0x44];
        var asset = new TestPayloadAsset { Data = data };

        Assert.Equal(Crc32Mpeg2.Compute(data), asset.DataChecksum);
    }

    [Fact]
    public void DataChecksum_AfterLoadFrom_IsTheHashOfTheNewData()
    {
        byte[] replacement = [0x7E, 0x02, 0xB9, 0x61];
        var asset = new TestPayloadAsset { Data = (byte[])[0x10, 0x9C, 0x44] };
        _ = asset.DataChecksum;

        asset.LoadFrom(new MemoryStream(replacement));

        Assert.Equal(Crc32Mpeg2.Compute(replacement), asset.DataChecksum);
    }

    [Fact]
    public void DataChecksum_Remembered_IsForgottenWhenDataIsReplaced()
    {
        byte[] replacement = [0x7E, 0x02, 0xB9, 0x61];
        var asset = new TestPayloadAsset { Data = (byte[])[0x10, 0x9C, 0x44] };
        asset.RememberDataChecksum(0x1234ABCD);

        asset.Data = replacement;

        Assert.Equal(Crc32Mpeg2.Compute(replacement), asset.DataChecksum);
    }

    [Fact]
    public void SaveTo_ThenLoadFrom_StreamRoundTripsData()
    {
        byte[] original = [0xDE, 0xAD, 0xBE, 0xEF];
        var asset = new TestPayloadAsset { Data = original };
        using var stream = new MemoryStream();

        asset.SaveTo(stream);
        stream.Position = 0;
        var loaded = new TestPayloadAsset();
        loaded.LoadFrom(stream);

        Assert.Equal(original, loaded.Data.ToArray());
    }

    [Fact]
    public void SetUnparsedTail_ThrowsNotSupported()
    {
        // A payload's whole body is the embedded file, so accepting these bytes would silently
        // discard them at commit.
        var asset = new TestPayloadAsset();

        Assert.Throws<NotSupportedException>(() => asset.SetUnparsedTail([0x01, 0x02]));
    }
}
