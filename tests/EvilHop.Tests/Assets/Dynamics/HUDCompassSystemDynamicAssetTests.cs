using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HUDCompassSystemDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(0.1f, Big),                                            // Radius
        .. Single(0.85f, Big),                                           // CenterY
        .. Single(0.15f, Big),                                           // CenterX
        .. UInt32(0xD1, Big),                                            // TextureId
        .. Single(150, Big),                                             // MaxDistance
        .. Single(0.01f, Big),                                           // MinBeadSize
        .. Single(0.1f, Big),                                            // MaxBeadSize
        .. UInt32(255, Big),                                             // SystemOpacity
        .. UInt32(128, Big),                                             // BeadOpacity
    ];

    [Fact]
    public void Read_UnderRatatouille_PopulatesFields()
    {
        var asset = Assert.IsType<HUDCompassSystemDynamicAsset>(Read([.. Prefix(DynamicKind.HUDCompassSystem, 0, 3), .. Body()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(0.1f, asset.Physical.Radius);
        Assert.Equal(0.85f, asset.Physical.CenterY);
        Assert.Equal(0.15f, asset.Physical.CenterX);
        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Equal(150f, asset.Physical.MaxDistance);
        Assert.Equal(0.01f, asset.Physical.MinBeadSize);
        Assert.Equal(0.1f, asset.Physical.MaxBeadSize);
        Assert.Equal(255u, asset.Physical.SystemOpacity);
        Assert.Equal(128u, asset.Physical.BeadOpacity);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.HUDCompassSystem, 0, 3), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Ratatouille);
        byte[] data = [.. Prefix(DynamicKind.HUDCompassSystem, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
