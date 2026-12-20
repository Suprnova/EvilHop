using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class TwiddlerDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // TwiddleeId
        .. UInt32(1, Big),                                               // TwiddlerType
        .. UInt32(2, Big),                                               // Axis
        .. Single(0.5f, Big),                                            // InputMin
        .. Single(0.45f, Big),                                           // InputMax
        .. Single(10, Big),                                              // OutputMin
        .. Single(-120, Big),                                            // OutputMax
        .. Single(0.25f, Big),                                           // DefaultValue
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<TwiddlerDynamicAsset>(Read([.. Prefix(DynamicKind.Twiddler, 0, 2), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xD1), asset.TwiddleeId);
        Assert.Equal(1u, asset.Physical.TwiddlerType);
        Assert.Equal(2u, asset.Physical.Axis);
        Assert.Equal(0.5f, asset.Physical.InputMin);
        Assert.Equal(0.45f, asset.Physical.InputMax);
        Assert.Equal(10f, asset.Physical.OutputMin);
        Assert.Equal(-120f, asset.Physical.OutputMax);
        Assert.Equal(0.25f, asset.Physical.DefaultValue);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.Twiddler, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.Twiddler, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
