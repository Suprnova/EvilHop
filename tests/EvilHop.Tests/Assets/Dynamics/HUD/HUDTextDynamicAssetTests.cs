using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HUDTextDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(500, Big), .. Single(72, Big), .. Single(0, Big),      // Location
        .. Single(190, Big), .. Single(48, Big), .. Single(0, Big),      // Size
        .. UInt32(0xD1, Big),                                            // TextBoxId
        .. UInt32(0xD2, Big),                                            // TextId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.BFBB, GameVersion.TSSM, GameVersion.Incredibles, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<HUDTextDynamicAsset>(Read([.. Prefix(DynamicKind.HUDText, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new Vector3(500, 72, 0), asset.Physical.Location);
        Assert.Equal(new Vector3(190, 48, 0), asset.Physical.Size);
        Assert.Equal(new AssetId(0xD1), asset.TextBoxId);
        Assert.Equal(new AssetId(0xD2), asset.TextId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.HUDText, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.HUDText, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
