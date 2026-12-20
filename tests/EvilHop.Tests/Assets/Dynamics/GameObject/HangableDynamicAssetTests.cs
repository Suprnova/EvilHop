using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HangableDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // ObjectId
        .. Single(0, Big), .. Single(5, Big), .. Single(0, Big),          // Pivot
        .. Single(0, Big), .. Single(-4.5f, Big), .. Single(0, Big),      // HangHandle
        .. Single(30, Big),                                              // OnGravity
        .. Single(100, Big),                                             // OffGravity
        .. Single(1080, Big),                                            // MaxAngularVelocity
        .. Single(15, Big),                                              // MinArcDegrees
        .. UInt32(0xF, Big),                                             // HangFlags
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<HangableDynamicAsset>(Read([.. Prefix(DynamicKind.Hangable, 0, 1), .. Body()], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.ObjectId);
        Assert.Equal(new Vector3(0, 5, 0), asset.Physical.Pivot);
        Assert.Equal(new Vector3(0, -4.5f, 0), asset.Physical.HangHandle);
        Assert.Equal(30f, asset.Physical.OnGravity);
        Assert.Equal(100f, asset.Physical.OffGravity);
        Assert.Equal(1080f, asset.Physical.MaxAngularVelocity);
        Assert.Equal(15f, asset.Physical.MinArcDegrees);
        Assert.Equal(0xFu, asset.Physical.HangFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderTSSM_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.Hangable, 0, 1), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.Hangable, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
