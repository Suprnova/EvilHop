using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public class AssetReaderTests
{
    /// <summary>A TSSM GameCube archive of <paramref name="count"/> timers in one layer.</summary>
    private static Archive WithTimers(int count)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.GameCube));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            for (int i = 0; i < count; i++)
            {
                var timer = new TimerAsset { Name = $"timer_{i}" };
                timer.CalculateId();
                layer.Add(timer);
            }
        }
        return archive;
    }

    private static long SavedLength(Archive archive)
    {
        using var stream = new MemoryStream();
        archive.Save(stream);
        return stream.ToArray().Length;
    }

    private static AssetStream StreamOf(Archive archive) => archive.Roots.OfType<AssetStream>().Single();

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void MeasureThrough_AssetStreamLast_IsTheSavedLength(int assets)
    {
        var archive = WithTimers(assets);

        Assert.Equal(SavedLength(archive), AssetReader.MeasureThrough(archive, StreamOf(archive)));
    }

    [Fact]
    public void MeasureThrough_HIPBAfterTheAssetStream_StopsBeforeIt()
    {
        var archive = WithTimers(3);
        var withHipb = new Archive(archive.Serializer, [.. archive.Roots, archive.Serializer.CreateBlock<HIPB>()]);

        Assert.Equal(SavedLength(archive), AssetReader.MeasureThrough(withHipb, StreamOf(withHipb)));
    }
}
