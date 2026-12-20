using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class VentTypeDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // IdleEmitterId
        .. UInt32(0xD2, Big),                                            // IdleSoundId
        .. UInt32(0xD3, Big),                                            // WarnEmitterId
        .. UInt32(0xD4, Big),                                            // WarnSoundId
        .. UInt32(0xD5, Big),                                            // DamageEmitterId
        .. UInt32(0xD6, Big),                                            // DamageSoundId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<VentTypeDynamicAsset>(Read([.. Prefix(DynamicKind.VentType, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.IdleEmitterId);
        Assert.Equal(new AssetId(0xD2), asset.IdleSoundId);
        Assert.Equal(new AssetId(0xD3), asset.WarnEmitterId);
        Assert.Equal(new AssetId(0xD4), asset.WarnSoundId);
        Assert.Equal(new AssetId(0xD5), asset.DamageEmitterId);
        Assert.Equal(new AssetId(0xD6), asset.DamageSoundId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.VentType, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.VentType, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
