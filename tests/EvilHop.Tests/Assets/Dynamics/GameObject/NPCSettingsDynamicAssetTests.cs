using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class NPCSettingsDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(2, Big),                                               // BasisType
        0x01,                                                            // AllowDetect
        0x02,                                                            // AllowPatrol
        0x03,                                                            // AllowWander
        0x04,                                                            // ReduceCollide
        0x05,                                                            // UseNavSplines
        0x00, 0x00, 0x00,                                                // padding
        0x06,                                                            // AllowChase
        0x07,                                                            // AllowAttack
        0x08,                                                            // AssumeLineOfSight
        0x09,                                                            // AssumeFieldOfView
        .. UInt32(1, Big),                                               // DuploWaveMode
        .. Single(2.5f, Big),                                            // DuploSpawnDelay
        .. Int32(-1, Big),                                               // DuploSpawnLifeMax
    ];

    [Fact]
    public void Read_UnderBFBB_PopulatesFields()
    {
        var asset = Assert.IsType<NPCSettingsDynamicAsset>(Read([.. Prefix(DynamicKind.NPCSettings, 0, 2), .. Body()], ProfileFor(GameVersion.BFBB)));

        Assert.Equal(2u, asset.Physical.BasisType);
        Assert.Equal(1, asset.Physical.AllowDetect);
        Assert.Equal(2, asset.Physical.AllowPatrol);
        Assert.Equal(3, asset.Physical.AllowWander);
        Assert.Equal(4, asset.Physical.ReduceCollide);
        Assert.Equal(5, asset.Physical.UseNavSplines);
        Assert.Equal(6, asset.Physical.AllowChase);
        Assert.Equal(7, asset.Physical.AllowAttack);
        Assert.Equal(8, asset.Physical.AssumeLineOfSight);
        Assert.Equal(9, asset.Physical.AssumeFieldOfView);
        Assert.Equal(1u, asset.Physical.DuploWaveMode);
        Assert.Equal(2.5f, asset.Physical.DuploSpawnDelay);
        Assert.Equal(-1, asset.Physical.DuploSpawnLifeMax);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderTSSM_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.NPCSettings, 0, 2), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.BFBB);
        byte[] data = [.. Prefix(DynamicKind.NPCSettings, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
