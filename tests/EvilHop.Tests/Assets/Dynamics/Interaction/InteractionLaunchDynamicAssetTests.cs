using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class InteractionLaunchDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0x0ACEA99D, Big),                                      // LaunchType
        .. UInt32(0xD1, Big),                                            // LaunchObjectId
        .. UInt32(0xD2, Big),                                            // TargetId
        .. Single(25, Big),                                              // Gravity
        .. Single(7, Big),                                               // Height
        .. UInt32(2, Big),                                               // LeavesBone
        .. UInt32(1, Big),                                               // LaunchFlags
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<InteractionLaunchDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLaunch, 0, 2), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(0x0ACEA99Du, asset.Physical.LaunchType);
        Assert.Equal(new AssetId(0xD1), asset.LaunchObjectId);
        Assert.Equal(new AssetId(0xD2), asset.TargetId);
        Assert.Equal(25f, asset.Physical.Gravity);
        Assert.Equal(7f, asset.Physical.Height);
        Assert.Equal(2u, asset.Physical.LeavesBone);
        Assert.Equal(1u, asset.Physical.LaunchFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.InteractionLaunch, 0, 2), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.InteractionLaunch, 1, 2), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
