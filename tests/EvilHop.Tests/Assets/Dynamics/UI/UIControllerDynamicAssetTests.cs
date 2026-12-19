using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UIControllerDynamicAssetTests
{
    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<UIControllerDynamicAsset>(
            Read([.. Prefix(DynamicKind.UIController, 0, 0), .. UIBody()], ProfileFor(game)));

        AssertUI(asset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_Xbox_ReadsLittleEndian()
    {
        var asset = Assert.IsType<UIControllerDynamicAsset>(
            Read([.. Prefix(DynamicKind.UIController, 0, 0, Endianness.Little), .. UIBody(Endianness.Little)], XboxProfile));

        AssertUI(asset);
    }

    [Fact]
    public void Read_UnderBFBB_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.UIController, 0, 0), .. UIBody()], ProfileFor(GameVersion.BFBB)));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.UIController, 0, 1), .. UIBody()], ProfileFor(GameVersion.TSSM)));

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.UIController, 1, 0), .. UIBody(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, profile));
    }
}
