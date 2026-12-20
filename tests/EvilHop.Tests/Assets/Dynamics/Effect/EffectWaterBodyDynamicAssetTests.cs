using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectWaterBodyDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(3, Big),                                               // WaterFlags
        .. UInt32(0xC909F279, Big),                                      // MotionType
        .. UInt32(0xD1, Big),                                            // BodyId
        .. UInt32(0xD2, Big),                                            // RefractionFacadeId
        .. UInt32(0xD3, Big),                                            // ReflectionFacadeId
        .. UInt32(4, Big),                                               // LightDirection
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectWaterBodyDynamicAsset>(Read([.. Prefix(DynamicKind.EffectWaterBody, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(3u, asset.Physical.WaterFlags);
        Assert.Equal(0xC909F279u, asset.Physical.MotionType);
        Assert.Equal(new AssetId(0xD1), asset.BodyId);
        Assert.Equal(new AssetId(0xD2), asset.RefractionFacadeId);
        Assert.Equal(new AssetId(0xD3), asset.ReflectionFacadeId);
        Assert.Equal(4u, asset.Physical.LightDirection);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectWaterBody, 0, 1), .. Body()], ProfileFor(GameVersion.BFBB)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectWaterBody, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
