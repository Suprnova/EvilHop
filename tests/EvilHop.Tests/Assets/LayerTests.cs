using EvilHop.Assets;
using EvilHop.Common;

namespace EvilHop.Tests.Assets;

public class LayerTests
{
    private sealed class TestAsset(AssetType type = AssetType.Counter) : Asset(type);

    [Fact]
    public void DebugValue_NewLayer_IsTheOneReleasedArchivesHave() => Assert.Equal(0xFFFFFFFFu, new Layer().DebugValue);

    [Fact]
    public void Add_Asset_SetsLayer()
    {
        var layer = new Layer();
        var asset = new TestAsset();

        layer.Add(asset);

        Assert.Same(layer, asset.Layer);
    }

    [Fact]
    public void Add_Asset_AppearsInCollection()
    {
        var layer = new Layer();
        var asset = new TestAsset();

        layer.Add(asset);

        Assert.Contains(asset, layer.Assets);
    }

    [Fact]
    public void Add_AssetAlreadyInALayer_ThrowsInvalidOperationException()
    {
        var layer = new Layer();
        var otherLayer = new Layer();
        var asset = new TestAsset();
        layer.Add(asset);

        Assert.Throws<InvalidOperationException>(() => otherLayer.Add(asset));
    }

    [Fact]
    public void Remove_Asset_ClearsLayer()
    {
        var layer = new Layer();
        var asset = new TestAsset();
        layer.Add(asset);

        layer.Remove(asset);

        Assert.Null(asset.Layer);
    }

    [Fact]
    public void Remove_Asset_RemovesFromCollection()
    {
        var layer = new Layer();
        var asset = new TestAsset();
        layer.Add(asset);

        layer.Remove(asset);

        Assert.DoesNotContain(asset, layer.Assets);
    }

    [Fact]
    public void Remove_AssetNotInLayer_ReturnsFalse()
    {
        var layer = new Layer();
        var asset = new TestAsset();

        Assert.False(layer.Remove(asset));
    }

    [Fact]
    public void Remove_AssetOfAnotherLayer_ReturnsFalseAndLeavesItThere()
    {
        var layer = new Layer();
        layer.Add(new TestAsset());
        var other = new Layer();
        var asset = new TestAsset();
        other.Add(asset);

        Assert.False(layer.Remove(asset));
        Assert.Same(other, asset.Layer);
        Assert.Same(asset, Assert.Single(other.Assets));
        Assert.Single(layer.Assets);
    }

    [Theory]
    [InlineData(0)] // first
    [InlineData(2)] // middle
    [InlineData(4)] // last
    public void Remove_AssetAtAnyPosition_KeepsTheRestInOrder(int position)
    {
        var layer = new Layer();
        var assets = Enumerable.Range(0, 5).Select(_ => new TestAsset()).ToList();
        foreach (var asset in assets) layer.Add(asset);

        Assert.True(layer.Remove(assets[position]));

        assets.RemoveAt(position);
        Assert.Equal(assets.Count, layer.Assets.Count);
        for (int i = 0; i < assets.Count; i++) Assert.Same(assets[i], layer.Assets[i]);
    }

    [Fact]
    public void Remove_EveryAssetFromTheBack_EmptiesTheLayer()
    {
        var layer = new Layer();
        var assets = Enumerable.Range(0, 4).Select(_ => new TestAsset()).ToList();
        foreach (var asset in assets) layer.Add(asset);

        for (int i = assets.Count - 1; i >= 0; i--) Assert.True(layer.Remove(assets[i]));

        Assert.Empty(layer.Assets);
        Assert.All(assets, asset => Assert.Null(asset.Layer));
    }

    [Fact]
    public void Remove_AssetAlreadyRemoved_ReturnsFalse()
    {
        var layer = new Layer();
        var asset = new TestAsset();
        layer.Add(asset);
        layer.Remove(asset);

        Assert.False(layer.Remove(asset));
    }
}
