using EvilHop.Assets;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBFrogFishDynamicAssetTests
{
    private static byte[] Body(Endianness endianness = Endianness.Little) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0x12345678, endianness), // Unknown1
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesEnemySBFrogFishDynamicAsset() =>
        Assert.IsType<EnemySBFrogFishDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBFrogFish, 0, 2, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(
            Read([.. Prefix(DynamicKind.EnemySBFrogFish, 0, 1, Endianness.Little), .. Body()], XboxProfile));

    [Fact]
    public void Read_Xbox_PopulatesEntityAndTail()
    {
        var asset = (EnemySBFrogFishDynamicAsset)Read(
            [.. Prefix(DynamicKind.EnemySBFrogFish, 0, 2, Endianness.Little), .. Body()],
            XboxProfile);

        AssertPopulatedEntity(asset);
        Assert.Equal(0x12345678u, asset.Physical.Unknown1);
    }

    [Fact]
    public void ReadAndWrite_Xbox_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.EnemySBFrogFish, 0, 2, Endianness.Little), .. Body()];

        Assert.Equal(data, Write(Read(data, XboxProfile), XboxProfile));
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBFrogFish, 1, 2, Endianness.Little),
            .. Body(),
            0xBB, 0xCC,
            .. LinkBytes(1, 2, 0x88, Endianness.Little),
        ];

        var asset = (EnemySBFrogFishDynamicAsset)Read(data, XboxProfile);

        Assert.Single(asset.Links);
        Assert.Equal([0xBB, 0xCC], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, XboxProfile));
    }
}
