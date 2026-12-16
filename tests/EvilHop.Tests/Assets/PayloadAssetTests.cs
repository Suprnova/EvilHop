using EvilHop.Assets;
using EvilHop.Common;

namespace EvilHop.Tests.Assets;

public class PayloadAssetTests
{
    private sealed class TestPayloadAsset(AssetType type = AssetType.Model) : PayloadAsset(type);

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

            Assert.Equal(original, loaded.Data);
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
        var asset = new TestPayloadAsset { Data = [0x10, 0x9C, 0x44] };
        _ = asset.DataChecksum;

        asset.LoadFrom(new MemoryStream(replacement));

        Assert.Equal(Crc32Mpeg2.Compute(replacement), asset.DataChecksum);
    }

    [Fact]
    public void DataChecksum_Remembered_IsForgottenWhenDataIsReplaced()
    {
        byte[] replacement = [0x7E, 0x02, 0xB9, 0x61];
        var asset = new TestPayloadAsset { Data = [0x10, 0x9C, 0x44] };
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

        Assert.Equal(original, loaded.Data);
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
