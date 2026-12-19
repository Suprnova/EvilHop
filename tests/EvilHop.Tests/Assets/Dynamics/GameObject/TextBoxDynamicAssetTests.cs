using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class TextBoxDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body(short version) =>
    [
        .. UInt32(0xD1, Big),                                            // TextId
        .. Single(0.1f, Big), .. Single(0.2f, Big),                      // BoundsPosition
        .. Single(0.8f, Big), .. Single(0.4f, Big),                      // BoundsSize
        .. (version >= 4 ? [0x01, 0x01, 0x00, 0x00] : (byte[])[]),       // YAsBottom, AutoCenterOnScreen, padding
        .. UInt32(3, Big),                                               // Font
        .. Single(0.03f, Big), .. Single(0.05f, Big),                    // Size
        .. Single(0.003f, Big), .. Single(0.004f, Big),                  // Space
        0xFF, 0x80, 0x00, 0xFF,                                          // Color
        .. Single(0.01f, Big), .. Single(0.02f, Big), .. Single(0.03f, Big), .. Single(0.04f, Big), // Inset
        .. UInt32(1, Big),                                               // XJustify
        .. (version >= 3 ? UInt32(2, Big) : (byte[])[]),                 // YJustify
        .. UInt32(100, Big),                                             // Expand
        .. Single(0.15f, Big),                                           // MaxHeight
        .. UInt32(3, Big),                                               // Backdrop.Type
        0x00, 0x00, 0x00, 0x80,                                          // Backdrop.Color
        .. UInt32(0xD2, Big),                                            // Backdrop.TextureId
        .. (version >= 3                                                 // Backdrop.BorderU, BorderV, BorderWidth, BorderHeight
            ? [.. Single(0.2f, Big), .. Single(0.3f, Big), .. Single(0.01f, Big), .. Single(0.02f, Big)]
            : (byte[])[]),
        .. (version >= 3                                                 // ShadowColor, ShadowOffset
            ? [0x00, 0x00, 0x00, 0xFF, .. Single(2, Big), .. Single(-2, Big)]
            : (byte[])[]),
    ];

    public static TheoryData<GameVersion, short> Layouts => new()
    {
        { GameVersion.BFBB, 1 },
        { GameVersion.TSSM, 3 },
        { GameVersion.Incredibles, 3 },
        { GameVersion.ROTU, 4 },
        { GameVersion.Ratatouille, 4 },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, short version)
    {
        var asset = Assert.IsType<TextBoxDynamicAsset>(Read([.. Prefix(DynamicKind.TextBox, 0, version), .. Body(version)], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.TextId);
        Assert.Equal(new Vector2(0.1f, 0.2f), asset.Physical.BoundsPosition);
        Assert.Equal(new Vector2(0.8f, 0.4f), asset.Physical.BoundsSize);
        Assert.Equal(version >= 4 ? 1 : 0, asset.Physical.YAsBottom);
        Assert.Equal(version >= 4 ? 1 : 0, asset.Physical.AutoCenterOnScreen);
        Assert.Equal(3u, asset.Physical.Font);
        Assert.Equal(new Vector2(0.03f, 0.05f), asset.Physical.Size);
        Assert.Equal(new Vector2(0.003f, 0.004f), asset.Physical.Space);
        Assert.Equal(new Rgba(1, 0x80 / 255f, 0, 1), asset.Physical.Color);
        Assert.Equal(0.01f, asset.Physical.InsetLeft);
        Assert.Equal(0.02f, asset.Physical.InsetTop);
        Assert.Equal(0.03f, asset.Physical.InsetRight);
        Assert.Equal(0.04f, asset.Physical.InsetBottom);
        Assert.Equal(1u, asset.Physical.XJustify);
        Assert.Equal(version >= 3 ? 2u : 0u, asset.Physical.YJustify);
        Assert.Equal(100u, asset.Physical.Expand);
        Assert.Equal(0.15f, asset.Physical.MaxHeight);
        Assert.Equal(3u, asset.Backdrop.Type);
        Assert.Equal(new Rgba(0, 0, 0, 0x80 / 255f), asset.Backdrop.Color);
        Assert.Equal(new AssetId(0xD2), asset.Backdrop.TextureId);
        Assert.Equal(version >= 3 ? 0.2f : 0, asset.Backdrop.BorderU);
        Assert.Equal(version >= 3 ? 0.3f : 0, asset.Backdrop.BorderV);
        Assert.Equal(version >= 3 ? 0.01f : 0, asset.Backdrop.BorderWidth);
        Assert.Equal(version >= 3 ? 0.02f : 0, asset.Backdrop.BorderHeight);
        Assert.Equal(version >= 3 ? new Rgba(0, 0, 0, 1) : default, asset.Physical.ShadowColor);
        Assert.Equal(version >= 3 ? new Vector2(2, -2) : Vector2.Zero, asset.Physical.ShadowOffset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    // a community-made TSSM archive stores version 1's 84-byte body under version 3
    [Fact]
    public void Read_VersionThreeWithVersionOneBody_ReadsVersionOneLayout()
    {
        var asset = Assert.IsType<TextBoxDynamicAsset>(Read([.. Prefix(DynamicKind.TextBox, 0, 3), .. Body(1)], ProfileFor(GameVersion.TSSM)));

        Assert.Equal(3, asset.Physical.Version);
        Assert.Equal(1, asset.Physical.LayoutVersion);
        Assert.Equal(new AssetId(0xD2), asset.Backdrop.TextureId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void ReadAndWrite_VersionThreeWithVersionOneBodyAndLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.TSSM);
        byte[] data = [.. Prefix(DynamicKind.TextBox, 1, 3), .. Body(1), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Equal(1, ((TextBoxDynamicAsset)asset).Physical.LayoutVersion);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Read_UnknownBodySize_ReadsVersionLayout()
    {
        var asset = Assert.IsType<TextBoxDynamicAsset>(
            Read([.. Prefix(DynamicKind.TextBox, 0, 3), .. Body(3), 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF], ProfileFor(GameVersion.TSSM)));

        Assert.Equal(3, asset.Physical.LayoutVersion);
        Assert.Equal([0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF], asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void LayoutVersion_FollowsVersion()
    {
        var asset = new TextBoxDynamicAsset();
        asset.Physical.Version = 4;

        Assert.Equal(4, asset.Physical.LayoutVersion);
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.TextBox, 0, 3), .. Body(3)], ProfileFor(GameVersion.BFBB)));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.TextBox, 1, version), .. Body(version), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Write_ByVersion_WritesItsLayout()
    {
        var asset = new TextBoxDynamicAsset();
        var profile = ProfileFor(GameVersion.ROTU);

        Assert.Equal(16 + 84, Write(asset, profile).Length);
        asset.Physical.Version = 3;
        Assert.Equal(16 + 116, Write(asset, profile).Length);
        asset.Physical.Version = 4;
        Assert.Equal(16 + 120, Write(asset, profile).Length);
    }
}
