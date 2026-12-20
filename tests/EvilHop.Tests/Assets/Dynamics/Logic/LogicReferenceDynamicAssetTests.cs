using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class LogicReferenceDynamicAssetTests
{
    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesInitialId(GameVersion game)
    {
        var asset = Assert.IsType<LogicReferenceDynamicAsset>(
            Read([.. Prefix(DynamicKind.LogicReference, 0, 1), .. UInt32(0xD1, Endianness.Big)], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.InitialId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderBFBB_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(
            Read([.. Prefix(DynamicKind.LogicReference, 0, 1), .. UInt32(0xD1, Endianness.Big)], ProfileFor(GameVersion.BFBB)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.LogicReference, 1, 1), .. UInt32(0xD1, Endianness.Big), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
