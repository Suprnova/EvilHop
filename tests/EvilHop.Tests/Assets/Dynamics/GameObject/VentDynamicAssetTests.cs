using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class VentDynamicAssetTests
{
    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body(GameVersion game) =>
    [
        .. UInt32(0xD1, Endianness.Big),                                                          // VentTypeId
        .. Single(1, Endianness.Big), .. Single(2, Endianness.Big), .. Single(3, Endianness.Big), // Location
        .. Single(4, Endianness.Big), .. Single(5, Endianness.Big), .. Single(6, Endianness.Big), // Direction
        .. Single(-1, Endianness.Big), .. Single(-2, Endianness.Big), .. Single(-3, Endianness.Big), // LowerLeft
        .. Single(7, Endianness.Big), .. Single(8, Endianness.Big), .. Single(9, Endianness.Big), // UpperRight
        .. Single(0.5f, Endianness.Big),                                                          // BoulderInfluence
        .. UInt32(0x00000002, Endianness.Big),                                                    // VentFlags
        .. Single(10, Endianness.Big),                                                            // IdleTime
        .. Single(1.5f, Endianness.Big),                                                          // WarnTime
        .. Single(2.5f, Endianness.Big),                                                          // DamageTime
        .. (game == GameVersion.TSSM ? [] : Int32(1000, Endianness.Big)),                        // DamagePoints
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_ProducesVentDynamicAsset(GameVersion game) =>
        Assert.IsType<VentDynamicAsset>(Read([.. Prefix(DynamicKind.Vent, 0, 1), .. Body(game)], ProfileFor(game)));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.Vent, 0, 2), .. Body(GameVersion.TSSM)], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_PopulatesFields(GameVersion game)
    {
        var asset = (VentDynamicAsset)Read([.. Prefix(DynamicKind.Vent, 0, 1), .. Body(game)], ProfileFor(game));

        Assert.Equal(new AssetId(0xD1), asset.VentTypeId);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Location);
        Assert.Equal(new Vector3(4, 5, 6), asset.Physical.Direction);
        Assert.Equal(new Vector3(-1, -2, -3), asset.Physical.LowerLeft);
        Assert.Equal(new Vector3(7, 8, 9), asset.Physical.UpperRight);
        Assert.Equal(0.5f, asset.Physical.BoulderInfluence);
        Assert.Equal(2u, asset.Physical.VentFlags);
        Assert.Equal(10f, asset.Physical.IdleTime);
        Assert.Equal(1.5f, asset.Physical.WarnTime);
        Assert.Equal(2.5f, asset.Physical.DamageTime);
        Assert.Equal(game == GameVersion.TSSM ? 0 : 1000, asset.Physical.DamagePoints);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.Vent, 1, 1), .. Body(game), 0xCA, 0xFE, 0xBA, 0xBE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE, 0xBA, 0xBE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Write_UnderTSSM_LeavesOutDamagePoints()
    {
        var asset = new VentDynamicAsset();
        asset.Physical.DamagePoints = 1000;

        Assert.Equal(16 + 72, Write(asset, ProfileFor(GameVersion.TSSM)).Length);
        Assert.Equal(16 + 76, Write(asset, ProfileFor(GameVersion.ROTU)).Length);
    }
}
