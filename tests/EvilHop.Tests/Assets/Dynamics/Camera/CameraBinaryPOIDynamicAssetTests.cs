using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CameraBinaryPOIDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt16(2, Big),                                               // BinaryVersion
        .. UInt16(3, Big),                                               // BinaryFlags
        .. UInt32(0xD1, Big),                                            // TargetId
        .. Single(-30, Big),                                             // TargetMarginAngle
        .. Single(15, Big),                                              // TargetRadiusScale
        .. Single(1.5f, Big),                                            // DistanceScale
        .. Single(10, Big),                                              // PhiOffset
        .. Single(-10, Big),                                             // YawOffset
        .. Single(1, Big),                                               // NearWallScale
        .. Single(1.25f, Big),                                           // FarWallScale
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<CameraBinaryPOIDynamicAsset>(Read([.. Prefix(DynamicKind.CameraBinaryPOI, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(2, asset.Physical.BinaryVersion);
        Assert.Equal(3, asset.Physical.BinaryFlags);
        Assert.Equal(new AssetId(0xD1), asset.TargetId);
        Assert.Equal(-30f, asset.Physical.TargetMarginAngle);
        Assert.Equal(15f, asset.Physical.TargetRadiusScale);
        Assert.Equal(1.5f, asset.Physical.DistanceScale);
        Assert.Equal(10f, asset.Physical.PhiOffset);
        Assert.Equal(-10f, asset.Physical.YawOffset);
        Assert.Equal(1f, asset.Physical.NearWallScale);
        Assert.Equal(1.25f, asset.Physical.FarWallScale);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CameraBinaryPOI, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.CameraBinaryPOI, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
