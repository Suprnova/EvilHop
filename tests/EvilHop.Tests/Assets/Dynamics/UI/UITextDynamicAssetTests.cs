using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UITextDynamicAssetTests
{
    internal static byte[] TextBody() =>
    [
        .. UIBody(),
        .. UInt32(0xD1, Endianness.Big),                  // TextId
        0x01,                                             // Font
        0x12, 0x14,                                       // FontSizeW, FontSizeH
        0x02, 0x03,                                       // FontSpacingX, FontSpacingY
        0x04, 0x05, 0x06, 0x07,                           // TextBoxInsetTop, Left, Right, Bottom
        0x01, 0xBD,                                       // JustifyX, JustifyY
        0x03,                                             // TextFlags
        0x00, 0x00, 0x00, 0xFF,                           // ShadowColor
        .. Single(2, Endianness.Big), .. Single(-2, Endianness.Big), // ShadowOffset
        .. Single(1, Endianness.Big), .. Single(1.5f, Endianness.Big), // TextScale
    ];

    internal static void AssertText(UITextDynamicAsset asset)
    {
        AssertUI(asset);
        Assert.Equal(new AssetId(0xD1), asset.TextId);
        Assert.Equal(0x01, asset.Physical.Font);
        Assert.Equal(0x12, asset.Physical.FontSizeW);
        Assert.Equal(0x14, asset.Physical.FontSizeH);
        Assert.Equal(0x02, asset.Physical.FontSpacingX);
        Assert.Equal(0x03, asset.Physical.FontSpacingY);
        Assert.Equal(0x04, asset.Physical.TextBoxInsetTop);
        Assert.Equal(0x05, asset.Physical.TextBoxInsetLeft);
        Assert.Equal(0x06, asset.Physical.TextBoxInsetRight);
        Assert.Equal(0x07, asset.Physical.TextBoxInsetBottom);
        Assert.Equal(0x01, asset.Physical.JustifyX);
        Assert.Equal(0xBD, asset.Physical.JustifyY);
        Assert.Equal(0x03, asset.Physical.TextFlags);
        Assert.Equal(new Rgba(0, 0, 0, 1), asset.Physical.ShadowColor);
        Assert.Equal(new Vector2(2, -2), asset.Physical.ShadowOffset);
        Assert.Equal(new Vector2(1, 1.5f), asset.Physical.TextScale);
    }

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<UITextDynamicAsset>(Read([.. Prefix(DynamicKind.UIText, 0, 2), .. TextBody()], ProfileFor(game)));

        AssertText(asset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.UIText, 0, 1), .. TextBody()], ProfileFor(GameVersion.TSSM)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.UIText, 2, 2), .. TextBody(), .. LinkBytes(3, 4, 0x77), .. LinkBytes(5, 6, 0x78)];

        var asset = Read(data, profile);

        Assert.Equal(2, asset.Links.Count);
        Assert.Equal(data, Write(asset, profile));
    }
}
