using EvilHop.Assets;
using EvilHop.Common;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UITextUserStringDynamicAssetTests
{
    private static byte[] Body() => [.. UITextDynamicAssetTests.TextBody(), 0x20, 0x10, 0x00, 0x00];

    public static TheoryData<GameVersion> Games => [GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<UITextUserStringDynamicAsset>(
            Read([.. Prefix(DynamicKind.UITextUserString, 0, 1), .. Body()], ProfileFor(game)));

        UITextDynamicAssetTests.AssertText(asset);
        Assert.Equal(0x20, asset.HardMaxChars);
        Assert.Equal(0x10, asset.SoftMaxChars);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderTSSM_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.UITextUserString, 0, 1), .. Body()], ProfileFor(GameVersion.TSSM)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.ROTU);
        byte[] data = [.. Prefix(DynamicKind.UITextUserString, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
