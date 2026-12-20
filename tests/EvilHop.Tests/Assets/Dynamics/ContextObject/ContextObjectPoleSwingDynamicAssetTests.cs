using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class ContextObjectPoleSwingDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // PoleId
        .. Single(3, Big),                                               // Length
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<ContextObjectPoleSwingDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectPoleSwing, 0, 1), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(new AssetId(0xD1), asset.PoleId);
        Assert.Equal(3f, asset.Physical.Length);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.ContextObjectPoleSwing, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.ContextObjectPoleSwing, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
