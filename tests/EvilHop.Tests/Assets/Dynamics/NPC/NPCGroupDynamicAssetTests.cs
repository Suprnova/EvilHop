using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class NPCGroupDynamicAssetTests
{
    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    [Fact]
    public void Read_UnderIncredibles_PopulatesMaxAttackers()
    {
        var asset = Assert.IsType<NPCGroupDynamicAsset>(
            Read([.. Prefix(DynamicKind.NPCGroup, 0, 1), .. Int32(3, Endianness.Big)], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(3, asset.Physical.MaxAttackers);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.NPCGroup, 0, 1), .. Int32(3, Endianness.Big)], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.NPCGroup, 1, 1), .. Int32(3, Endianness.Big), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
