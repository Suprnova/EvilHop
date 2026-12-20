using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class NPCNPCCustomAVDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0xD1, Big),                                            // AnimationId
        .. Single(0.5f, Big),                                            // AnimationDelay
        .. UInt32(0xD2, Big),                                            // SoundGroupId
        .. Single(1.5f, Big),                                            // SoundDelay
        0x01, 0x00, 0x00, 0x00,                                          // WaitOnSound, padding
        .. Single(15, Big),                                              // LoopTime
        .. UInt32(0xD3, Big),                                            // FaceTargetId
        .. Single(0.3f, Big),                                            // AnimationBlendTime
        .. Single(0.7f, Big),                                            // SpeedMin
        .. Single(1.2f, Big),                                            // SpeedMax
        0x01, 0x00, 0x00, 0x00,                                          // RandomStartTime, padding
    ];

    [Fact]
    public void Read_UnderROTU_PopulatesFields()
    {
        var asset = Assert.IsType<NPCNPCCustomAVDynamicAsset>(Read([.. Prefix(DynamicKind.NPCNPCCustomAV, 0, 4), .. Body()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(0xD1u, asset.Physical.AnimationId);
        Assert.Equal(0.5f, asset.Physical.AnimationDelay);
        Assert.Equal(new AssetId(0xD2), asset.Physical.SoundGroupId);
        Assert.Equal(1.5f, asset.Physical.SoundDelay);
        Assert.Equal(1, asset.Physical.WaitOnSound);
        Assert.Equal(15f, asset.Physical.LoopTime);
        Assert.Equal(new AssetId(0xD3), asset.Physical.FaceTargetId);
        Assert.Equal(0.3f, asset.Physical.AnimationBlendTime);
        Assert.Equal(0.7f, asset.Physical.SpeedMin);
        Assert.Equal(1.2f, asset.Physical.SpeedMax);
        Assert.Equal(1, asset.Physical.RandomStartTime);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.NPCNPCCustomAV, 0, 4), .. Body()], ProfileFor(GameVersion.Incredibles)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.NPCNPCCustomAV, 1, 4), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
