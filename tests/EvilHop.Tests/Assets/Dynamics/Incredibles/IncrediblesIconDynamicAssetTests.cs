using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class IncrediblesIconDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(-119, Big), .. Single(11, Big), .. Single(-125, Big),   // Position
        .. Single(90, Big),                                              // Yaw
        .. Single(-90, Big),                                             // Pitch
        .. Single(0, Big),                                               // Roll
        .. Single(10, Big),                                              // Radius
        .. UInt32(1, Big),                                               // IconFlags
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<IncrediblesIconDynamicAsset>(Read([.. Prefix(DynamicKind.IncrediblesIcon, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new Vector3(-119, 11, -125), asset.Physical.Position);
        Assert.Equal(90f, asset.Physical.Yaw);
        Assert.Equal(-90f, asset.Physical.Pitch);
        Assert.Equal(0f, asset.Physical.Roll);
        Assert.Equal(10f, asset.Physical.Radius);
        Assert.Equal(1u, asset.Physical.IconFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.IncrediblesIcon, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.IncrediblesIcon, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
