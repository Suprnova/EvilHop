using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HUDMeterUnitDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(260, Big), .. Single(52, Big), .. Single(0, Big),      // Location
        .. Single(24, Big), .. Single(28, Big), .. Single(0, Big),       // Size
        .. Single(3, Big),                                               // StartValue
        .. Single(0, Big),                                               // MinValue
        .. Single(3, Big),                                               // MaxValue
        .. Single(0.5f, Big),                                            // IncrementTime
        .. Single(0.25f, Big),                                           // DecrementTime
        .. UInt32(0, Big),                                               // StartIncrementSoundId
        .. UInt32(0xD1, Big),                                            // IncrementSoundId
        .. UInt32(0, Big),                                               // StartDecrementSoundId
        .. UInt32(0xD2, Big),                                            // DecrementSoundId
        .. UInt32(0xD3, Big),                                            // Model0Id
        .. Single(55, Big), .. Single(70, Big), .. Single(0, Big),       // Model0Location
        .. Single(500, Big), .. Single(128, Big), .. Single(0, Big),     // Model0Size
        .. UInt32(0xD4, Big),                                            // Model1Id
        .. Single(56, Big), .. Single(71, Big), .. Single(1, Big),       // Model1Location
        .. Single(501, Big), .. Single(129, Big), .. Single(1, Big),     // Model1Size
        .. Single(38, Big), .. Single(0, Big), .. Single(0, Big),        // Offset
        .. UInt32(1, Big),                                               // FillForward
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.BFBB, GameVersion.TSSM];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<HUDMeterUnitDynamicAsset>(Read([.. Prefix(DynamicKind.HUDMeterUnit, 0, 3), .. Body()], ProfileFor(game)));

        Assert.Equal(new Vector3(260, 52, 0), asset.Physical.Location);
        Assert.Equal(3f, asset.Physical.MaxValue);
        Assert.Equal(new AssetId(0xD1), asset.IncrementSoundId);
        Assert.Equal(new AssetId(0xD2), asset.DecrementSoundId);
        Assert.Equal(new AssetId(0xD3), asset.Physical.Model0Id);
        Assert.Equal(new Vector3(55, 70, 0), asset.Physical.Model0Location);
        Assert.Equal(new Vector3(500, 128, 0), asset.Physical.Model0Size);
        Assert.Equal(new AssetId(0xD4), asset.Physical.Model1Id);
        Assert.Equal(new Vector3(56, 71, 1), asset.Physical.Model1Location);
        Assert.Equal(new Vector3(501, 129, 1), asset.Physical.Model1Size);
        Assert.Equal(new Vector3(38, 0, 0), asset.Physical.Offset);
        Assert.Equal(1u, asset.Physical.FillForward);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.HUDMeterUnit, 0, 3), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.HUDMeterUnit, 1, 3), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
