using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class AnalogDeflectionDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(1, Big),                                               // Stick
        .. UInt32(1, Big),                                               // Axis
        .. UInt32(0xD1, Big),                                            // OutputIds[0]
        .. UInt32(0xD2, Big),                                            // OutputIds[1]
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<AnalogDeflectionDynamicAsset>(Read([.. Prefix(DynamicKind.AnalogDeflection, 0, 1), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(1u, asset.Physical.Stick);
        Assert.Equal(1u, asset.Physical.Axis);
        Assert.Equal([new AssetId(0xD1), new AssetId(0xD2)], asset.OutputIds);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.AnalogDeflection, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.AnalogDeflection, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
