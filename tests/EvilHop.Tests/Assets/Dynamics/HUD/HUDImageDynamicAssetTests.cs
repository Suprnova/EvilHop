using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HUDImageDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(494, Big), .. Single(37, Big), .. Single(0, Big),      // Location
        .. Single(64, Big), .. Single(32, Big), .. Single(0, Big),       // Size
        .. UInt32(0xD1, Big),                                            // TextureId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.Incredibles, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<HUDImageDynamicAsset>(Read([.. Prefix(DynamicKind.HUDImage, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new Vector3(494, 37, 0), asset.Physical.Location);
        Assert.Equal(new Vector3(64, 32, 0), asset.Physical.Size);
        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.HUDImage, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.HUDImage, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
