using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class ContextObjectTightropeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // CurveId
        .. UInt32(0xD2, Big),                                            // ObjectId
        0x01, 0x02, 0x00, 0x00,                                          // FallBelow, TightropeFlags, padding
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<ContextObjectTightropeDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectTightrope, 0, 3), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xD1), asset.CurveId);
        Assert.Equal(new AssetId(0xD2), asset.Physical.ObjectId);
        Assert.Equal(1, asset.Physical.FallBelow);
        Assert.Equal(2, asset.Physical.TightropeFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectTightrope, 0, 3), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.ContextObjectTightrope, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
