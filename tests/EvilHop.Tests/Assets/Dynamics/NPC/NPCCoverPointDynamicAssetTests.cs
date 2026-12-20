using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class NPCCoverPointDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(-281, Big), .. Single(29, Big), .. Single(305, Big),   // Location
        .. Single(357, Big),                                             // DirectionYaw
        .. Single(-90, Big),                                             // DirectionPitch
        .. Single(5, Big),                                               // DirectionRoll
        .. UInt32(0xD1, Big),                                            // ObjectId
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<NPCCoverPointDynamicAsset>(Read([.. Prefix(DynamicKind.NPCCoverPoint, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(new Vector3(-281, 29, 305), asset.Physical.Location);
        Assert.Equal(357f, asset.Physical.DirectionYaw);
        Assert.Equal(-90f, asset.Physical.DirectionPitch);
        Assert.Equal(5f, asset.Physical.DirectionRoll);
        Assert.Equal(new AssetId(0xD1), asset.ObjectId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.NPCCoverPoint, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.NPCCoverPoint, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
