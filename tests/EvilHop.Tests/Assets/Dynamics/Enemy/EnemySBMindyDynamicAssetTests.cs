using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBMindyDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Little) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness),  // TaskBoxId
        .. Single(10.5f, endianness), // ClamOpenDistance
        .. Single(15.5f, endianness), // ClamCloseDistance
        .. UInt32(0xD2, endianness),  // TextBoxId
        .. Int32(2, endianness),      // PrimaryCharacter
        .. UInt32(0xD3, endianness),  // SecondaryTaskBoxId
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBMindyDynamicAsset() =>
        Assert.IsType<EnemySBMindyDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBMindy, 0, 3, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBMindy, 0, 2, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_Xbox_PopulatesEntityAndTail()
    {
        var asset = (EnemySBMindyDynamicAsset)Read(
            [.. Prefix(DynamicKind.EnemySBMindy, 0, 3, Endianness.Little), .. Body()],
            XboxProfile);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.TaskBoxId);
        Assert.Equal(10.5f, asset.Physical.ClamOpenDistance);
        Assert.Equal(15.5f, asset.Physical.ClamCloseDistance);
        Assert.Equal(new AssetId(0xD2), asset.TextBoxId);
        Assert.Equal(2, asset.Physical.PrimaryCharacter);
        Assert.Equal(new AssetId(0xD3), asset.SecondaryTaskBoxId);
    }

    [Fact]
    public void ReadAndWrite_Xbox_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBMindy, 0, 3, Endianness.Little), .. Body()];

        Assert.Equal(data, Write(Read(data, XboxProfile), XboxProfile));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBMindy, 1, 3, Endianness.Little),
            .. Body(),
            0x11, 0x22,
            .. LinkBytes(1, 2, 0x44, Endianness.Little),
        ];

        var asset = (EnemySBMindyDynamicAsset)Read(data, XboxProfile);

        Assert.Single(asset.Links);
        Assert.Equal([0x11, 0x22], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, XboxProfile));
    }
}
