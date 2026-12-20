using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class PourWidgetDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(10, Big),                                              // Volume
        .. UInt32(0xD1, Big),                                            // FillInputId
        .. UInt32(1, Big),                                               // FillInputType
        .. Single(0.5f, Big),                                            // FillInputMin
        .. Single(1, Big),                                               // FillInputMax
        .. Single(2, Big),                                               // FillFlowRate
        .. UInt32(0xD2, Big),                                            // TiltInputId
        .. UInt32(3, Big),                                               // TiltInputType
        .. Single(4, Big),                                               // TiltInputMin
        .. Single(5, Big),                                               // TiltInputMax
        .. Single(6, Big),                                               // FillWeight
        .. Single(7, Big),                                               // SpillWeight
        .. Single(-1, Big),                                              // FoamWeight
        .. UInt32(0xD3, Big),                                            // ScoreCounterId
        .. UInt32(0xD4, Big),                                            // FlowOutputId
        .. UInt32(0xD5, Big),                                            // FillOutputId
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<PourWidgetDynamicAsset>(Read([.. Prefix(DynamicKind.PourWidget, 0, 2), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(10f, asset.Physical.Volume);
        Assert.Equal(new AssetId(0xD1), asset.FillInputId);
        Assert.Equal(1u, asset.Physical.FillInputType);
        Assert.Equal(0.5f, asset.Physical.FillInputMin);
        Assert.Equal(1f, asset.Physical.FillInputMax);
        Assert.Equal(2f, asset.Physical.FillFlowRate);
        Assert.Equal(new AssetId(0xD2), asset.Physical.TiltInputId);
        Assert.Equal(3u, asset.Physical.TiltInputType);
        Assert.Equal(4f, asset.Physical.TiltInputMin);
        Assert.Equal(5f, asset.Physical.TiltInputMax);
        Assert.Equal(6f, asset.Physical.FillWeight);
        Assert.Equal(7f, asset.Physical.SpillWeight);
        Assert.Equal(-1f, asset.Physical.FoamWeight);
        Assert.Equal(new AssetId(0xD3), asset.ScoreCounterId);
        Assert.Equal(new AssetId(0xD4), asset.Physical.FlowOutputId);
        Assert.Equal(new AssetId(0xD5), asset.Physical.FillOutputId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.PourWidget, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.PourWidget, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
