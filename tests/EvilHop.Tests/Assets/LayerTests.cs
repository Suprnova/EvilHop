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

    private static (Layer Layer, List<TestAsset> Assets) LayerOfFive()
    {
        var layer = new Layer();
        var assets = Enumerable.Range(0, 5).Select(_ => new TestAsset()).ToList();
        foreach (var asset in assets) layer.Add(asset);
        return (layer, assets);
    }

    [Theory]
    [InlineData(0)] // first
    [InlineData(2)] // middle
    [InlineData(4)] // last
    public void Replace_AssetAtAnyPosition_PutsTheReplacementInItsPlace(int position)
    {
        var (layer, assets) = LayerOfFive();
        var replacement = new TestAsset();

        layer.Replace(assets[position], replacement);

        assets[position] = replacement;
        Assert.Equal(assets.Count, layer.Assets.Count);
        for (int i = 0; i < assets.Count; i++) Assert.Same(assets[i], layer.Assets[i]);
    }

    [Theory]
    [InlineData(0, 1)] // the asset after the removed one
    [InlineData(0, 4)] // the last, now past the end of the shorter layer
    [InlineData(2, 1)] // before the removed one
    [InlineData(2, 3)]
    [InlineData(4, 0)]
    public void Replace_AfterAnAssetWasRemoved_PutsTheReplacementInItsPlace(int removed, int replaced)
    {
        var (layer, assets) = LayerOfFive();
        var replacement = new TestAsset();
        layer.Remove(assets[removed]);

        layer.Replace(assets[replaced], replacement);

        assets[replaced] = replacement;
        assets.RemoveAt(removed);
        Assert.Equal(assets, layer.Assets);
    }

    [Fact]
    public void Replace_EveryAssetAfterRemovalsAndAdditions_KeepsTheOrder()
    {
        var (layer, assets) = LayerOfFive();
        foreach (int position in (int[])[3, 0])
        {
            layer.Remove(assets[position]);
            assets.RemoveAt(position);
        }
        var added = new TestAsset();
        layer.Add(added);
        assets.Add(added);

        for (int i = 0; i < assets.Count; i++)
        {
            var replacement = new TestAsset();
            layer.Replace(assets[i], replacement);
            assets[i] = replacement;
        }

        Assert.Equal(assets, layer.Assets);
        Assert.All(assets, asset => Assert.Same(layer, asset.Layer));
    }

    [Fact]
    public void Replace_AReplacementAfterAnEarlierAssetWasRemoved_PutsTheNewOneInItsPlace()
    {
        var (layer, assets) = LayerOfFive();
        var first = new TestAsset();
        var second = new TestAsset();
        layer.Replace(assets[3], first);
        layer.Remove(assets[1]);

        layer.Replace(first, second);

        Assert.Equal([assets[0], assets[2], second, assets[4]], layer.Assets);
    }

    [Fact]
    public void Replace_AssetMovedFromAnotherLayer_PutsTheReplacementInItsPlace()
    {
        var (layer, assets) = LayerOfFive();
        var other = new Layer();
        var neighbour = new TestAsset();
        var replacement = new TestAsset();
        layer.Replace(assets[4], new TestAsset());
        other.Add(assets[4]);
        other.Add(neighbour);

        other.Replace(assets[4], replacement);

        Assert.Equal([replacement, neighbour], other.Assets);
    }

    [Fact]
    public void Replace_Asset_MovesTheLayerFromExistingToReplacement()
    {
        var (layer, assets) = LayerOfFive();
        var replacement = new TestAsset();

        layer.Replace(assets[1], replacement);

        Assert.Null(assets[1].Layer);
        Assert.Same(layer, replacement.Layer);
    }

    [Fact]
    public void Replace_ExistingThenAddedElsewhere_Succeeds()
    {
        var (layer, assets) = LayerOfFive();
        var other = new Layer();
        layer.Replace(assets[3], new TestAsset());

        other.Add(assets[3]);

        Assert.Same(other, assets[3].Layer);
    }

    [Fact]
    public void Replace_AssetWithItself_ChangesNothing()
    {
        var (layer, assets) = LayerOfFive();

        layer.Replace(assets[2], assets[2]);

        Assert.Same(layer, assets[2].Layer);
        Assert.Equal(assets, layer.Assets);
    }

    [Fact]
    public void Replace_ExistingNotInThisLayer_ThrowsArgumentExceptionAndChangesNothing()
    {
        var (layer, assets) = LayerOfFive();
        var other = new Layer();
        var foreign = new TestAsset();
        other.Add(foreign);
        var replacement = new TestAsset();

        Assert.Throws<ArgumentException>(() => layer.Replace(foreign, replacement));

        Assert.Equal(assets, layer.Assets);
        Assert.Same(other, foreign.Layer);
        Assert.Null(replacement.Layer);
    }

    [Fact]
    public void Replace_ReplacementAlreadyInALayer_ThrowsInvalidOperationExceptionAndChangesNothing()
    {
        var (layer, assets) = LayerOfFive();
        var other = new Layer();
        var replacement = new TestAsset();
        other.Add(replacement);

        Assert.Throws<InvalidOperationException>(() => layer.Replace(assets[0], replacement));

        Assert.Equal(assets, layer.Assets);
        Assert.Same(layer, assets[0].Layer);
        Assert.Same(other, replacement.Layer);
    }

    [Fact]
    public void Replace_ReplacementFromTheSameLayer_ThrowsInvalidOperationExceptionAndChangesNothing()
    {
        var (layer, assets) = LayerOfFive();

        Assert.Throws<InvalidOperationException>(() => layer.Replace(assets[0], assets[4]));

        Assert.Equal(assets, layer.Assets);
    }

    [Fact]
    public void Replace_NullExisting_ThrowsArgumentNullException() =>
        Assert.Throws<ArgumentNullException>(() => LayerOfFive().Layer.Replace(null!, new TestAsset()));

    [Fact]
    public void Replace_NullReplacement_ThrowsArgumentNullException()
    {
        var (layer, assets) = LayerOfFive();

        Assert.Throws<ArgumentNullException>(() => layer.Replace(assets[0], null!));
    }
}
