using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;

namespace EvilHop.Tests.Blocks;

public class AssetDataTests
{
    private readonly Archive archive;

    public AssetDataTests()
    {
        archive = Archive.Load(
            new MemoryStream(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "unofficial", "tssm.hip"))),
            GameVersion.TSSM, Platform.GameCube);
    }

    private List<AssetHeader> Headers => [.. archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers];

    [Fact]
    public void MeasureAssetData_LoadedArchive_StartIsWhereTheDataSitsInTheFile()
    {
        using var saved = new MemoryStream();
        archive.Save(saved);

        var data = archive.MeasureAssetData();

        byte[] file = saved.ToArray();
        Assert.Equal(data.Data.ToArray(), file.AsSpan((int)data.Start, data.Data.Length).ToArray());
    }

    [Fact]
    public void TryGetBytes_EveryHeaderOfAnArchive_GivesTheBytesAViewReads()
    {
        var view = archive.ReadAssets();
        var data = archive.MeasureAssetData();

        foreach (var asset in view.Layers.SelectMany(layer => layer.Assets))
        {
            var header = Headers.First(header => header.Id == asset.Id.Value);

            if (data.TryGetBytes(header, out var bytes))
                Assert.Equal(view.GetBytes(asset).ToArray(), bytes.ToArray());
            else
                Assert.Contains(view.Diagnostics, d => d.AssetId == asset.Id && d.Message.Contains("outside DPAK", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void TryGetBytes_HeaderAViewReportsOutsideTheData_ReturnsFalse()
    {
        var view = archive.ReadAssets();
        var data = archive.MeasureAssetData();
        var outside = view.Diagnostics.Where(d => d.Message.Contains("outside DPAK", StringComparison.Ordinal)).ToList();

        // The fixture's first asset starts 4 bytes before its data.
        Assert.NotEmpty(outside);
        foreach (var diagnostic in outside)
            Assert.False(data.TryGetBytes(Headers.First(header => header.Id == diagnostic.AssetId.Value), out _));
    }

    [Theory]
    [InlineData(uint.MaxValue - 16, 8u)]
    [InlineData(0u, 8u)]
    public void TryGetBytes_HeaderOutsideTheData_ReturnsFalse(uint offset, uint size)
    {
        var data = archive.MeasureAssetData();
        var header = new AssetHeader { Offset = offset, Size = size, Debug = new AssetDebug() };

        Assert.False(data.TryGetBytes(header, out var bytes));
        Assert.True(bytes.IsEmpty);
    }

    [Fact]
    public void TryGetBytes_ZeroSize_ReturnsTrueAndNoBytes()
    {
        var data = archive.MeasureAssetData();
        var header = new AssetHeader { Offset = uint.MaxValue, Size = 0, Debug = new AssetDebug() };

        Assert.True(data.TryGetBytes(header, out var bytes));
        Assert.True(bytes.IsEmpty);
    }

    [Fact]
    public void MeasureAssetData_WhileASessionIsOpen_ThrowsInvalidOperationException()
    {
        using var session = archive.OpenAssets();

        Assert.Throws<InvalidOperationException>(archive.MeasureAssetData);
    }
}
