using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class AudioConversationDynamicAssetTests
{
    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    [Fact]
    public void Read_UnderROTU_PopulatesSoundGroupId()
    {
        var asset = Assert.IsType<AudioConversationDynamicAsset>(
            Read([.. Prefix(DynamicKind.AudioConversation, 0, 1), .. UInt32(0xD1, Endianness.Big)], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(new AssetId(0xD1), asset.SoundGroupId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(
            Read([.. Prefix(DynamicKind.AudioConversation, 0, 1), .. UInt32(0xD1, Endianness.Big)], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.AudioConversation, 1, 1), .. UInt32(0xD1, Endianness.Big), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
