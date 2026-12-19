using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UIModelDynamicAssetTests
{
    private static byte[] Body() =>
    [
        .. UIBody(),
        .. UInt32(0xD1, Endianness.Big), // ModelId
        .. UInt32(0xD2, Endianness.Big), // AnimListId
        .. UInt32(0xD3, Endianness.Big), // SurfaceId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<UIModelDynamicAsset>(Read([.. Prefix(DynamicKind.UIModel, 0, 2), .. Body()], ProfileFor(game)));

        AssertUI(asset);
        Assert.Equal(new AssetId(0xD1), asset.Physical.ModelId);
        Assert.Equal(new AssetId(0xD2), asset.Physical.AnimListId);
        Assert.Equal(new AssetId(0xD3), asset.Physical.SurfaceId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.UIModel, 0, 2), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void Traits_ProjectOntoPhysical()
    {
        var asset = new UIModelDynamicAsset();

        ((IHasModel)asset).ModelId = new AssetId(0xD1);
        ((IHasAnimList)asset).AnimListId = new AssetId(0xD2);

        Assert.Equal(new AssetId(0xD1), asset.Physical.ModelId);
        Assert.Equal(new AssetId(0xD2), asset.Physical.AnimListId);
    }

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.UIModel, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
