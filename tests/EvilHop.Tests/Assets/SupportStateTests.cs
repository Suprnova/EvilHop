using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public class SupportStateTests
{
    private static readonly Dictionary<string, Func<Asset>> Instances = new()
    {
        [nameof(CounterAsset)] = () => new CounterAsset(),
        [nameof(TalkBoxDynamicAsset)] = () => new TalkBoxDynamicAsset(),
        [nameof(GenericPayloadAsset)] = () => new GenericPayloadAsset(AssetType.Texture),
        [nameof(GenericAsset)] = () => new GenericAsset(AssetType.Counter),
        [nameof(GenericBaseAsset)] = () => new GenericBaseAsset(AssetType.Counter),
        [nameof(GenericEntityAsset)] = () => new GenericEntityAsset(AssetType.SimpleObject),
        [nameof(GenericDynamicAsset)] = () => new GenericDynamicAsset(DynamicKind.TalkBox),
        [nameof(EmptyAsset)] = () => new EmptyAsset(AssetType.Counter),
    };

    public static TheoryData<string, SupportState> InstancesByClass => new()
    {
        { nameof(CounterAsset), SupportState.Typed },
        { nameof(TalkBoxDynamicAsset), SupportState.Typed },
        { nameof(GenericPayloadAsset), SupportState.Payload },
        { nameof(GenericAsset), SupportState.Untyped },
        { nameof(GenericBaseAsset), SupportState.Untyped },
        { nameof(GenericEntityAsset), SupportState.Untyped },
        { nameof(GenericDynamicAsset), SupportState.Untyped },
        { nameof(EmptyAsset), SupportState.Untyped }
    };

    private static byte[] Saved(Action<Layer> fill)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        using (var session = archive.OpenAssets())
            fill(session.CreateLayer(LayerType.Default));

        using var stream = new MemoryStream();
        archive.Save(stream);
        return stream.ToArray();
    }

    private static Archive Load(byte[] bytes) => Archive.Load(new MemoryStream(bytes), GameVersion.TSSM, Platform.Xbox);

    [Theory]
    [MemberData(nameof(InstancesByClass))]
    public void Support_IsTheClasssState(string assetClass, SupportState expected) =>
        Assert.Equal(expected, Instances[assetClass]().Support);

    [Fact]
    public void Support_TypedAssetReadBack_IsTyped()
    {
        var view = Load(Saved(layer => layer.Add(new CounterAsset { Id = new AssetId(1) }))).ReadAssets();

        Assert.Equal(SupportState.Typed, view.Layers[0].Assets.Single().Support);
    }

    [Fact]
    public void Support_AssetWhoseParseFailed_IsUntyped()
    {
        var archive = Load(Saved(layer => layer.Add(new CounterAsset { Id = new AssetId(1) })));
        archive.Roots.OfType<Dictionary>().Single().AssetTable.Headers.Single().Size = 4;

        var view = archive.ReadAssets();

        Assert.Single(view.Diagnostics);
        Assert.Equal(SupportState.Untyped, view.Layers[0].Assets.Single().Support);
    }

    [Fact]
    public void Support_TypedTypeReadUnderAGameItsCodecDoesntCover_IsUntyped()
    {
        var view = Load(Saved(layer => layer.Add(new PickupTypesAsset { Id = new AssetId(1) }))).ReadAssets();

        Assert.Equal(SupportState.Untyped, view.Layers[0].Assets.Single().Support);
        Assert.Empty(view.Diagnostics);
    }
}
