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

    /// <summary>
    /// The least <paramref name="action"/> allocates over three calls. A cost for each asset shows in every
    /// call; once, the runtime's own work while the suite runs in parallel showed in one.
    /// </summary>
    private static long Least(Action action) =>
        Enumerable.Range(0, 3).Min(_ => Allocations.Of(action));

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

    // Measuring, as each read, open and commit does, costs the same allocation whatever the archive holds.
    // Each archive is measured once first: its first measure allocates a little, once.
    [Fact]
    public void MeasureThrough_ManyAssets_AllocatesNoMoreThanFew()
    {
        var few = WithTimers(10);
        var many = WithTimers(2000);
        AssetReader.MeasureThrough(few, StreamOf(few));
        AssetReader.MeasureThrough(many, StreamOf(many));

        long forFew = Least(() => AssetReader.MeasureThrough(few, StreamOf(few)));
        long forMany = Least(() => AssetReader.MeasureThrough(many, StreamOf(many)));

        Assert.True(forMany - forFew < 1024, $"10 assets allocated {forFew} bytes, 2,000 allocated {forMany}.");
    }

    [Fact]
    public void Save_ManyAssets_AllocatesNoMoreThanFew()
    {
        var few = WithTimers(10);
        var many = WithTimers(2000);
        byte[] buffer = new byte[SavedLength(many)];
        few.Save(new MemoryStream(buffer));
        many.Save(new MemoryStream(buffer));

        long forFew = Least(() => few.Save(new MemoryStream(buffer)));
        long forMany = Least(() => many.Save(new MemoryStream(buffer)));

        Assert.True(forMany - forFew < 1024, $"10 assets allocated {forFew} bytes, 2,000 allocated {forMany}.");
    }
}
