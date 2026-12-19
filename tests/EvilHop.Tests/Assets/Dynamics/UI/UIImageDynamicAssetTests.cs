using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UIImageDynamicAssetTests
{
    private static byte[] Body(bool forceAlphaWrite) =>
    [
        .. UIBody(),
        .. UInt32(0xD1, Endianness.Big),                                     // TextureId
        .. Single(0, Endianness.Big), .. Single(0.25f, Endianness.Big),      // UV1
        .. Single(1, Endianness.Big), .. Single(0.25f, Endianness.Big),      // UV2
        .. Single(1, Endianness.Big), .. Single(1, Endianness.Big),          // UV3
        .. Single(0, Endianness.Big), .. Single(1, Endianness.Big),          // UV4
        .. Single(90, Endianness.Big),                                       // Rotation
        0x00, 0x05,                                                          // ImageFlags
        0x01, 0x00,                                                          // AddressModeU, AddressModeV
        0xFF, 0xFF, 0xFF, 0xFF,                                              // Color1
        0xFF, 0x00, 0x00, 0xFF,                                              // Color2
        0x00, 0xFF, 0x00, 0xFF,                                              // Color3
        0x00, 0x00, 0xFF, 0x00,                                              // Color4
        .. (forceAlphaWrite ? (byte[])[0x01, 0x00, 0x00, 0x00] : []),        // ForceAlphaWrite, padding
    ];

    public static TheoryData<GameVersion, bool> Layouts => new()
    {
        { GameVersion.TSSM, false },
        { GameVersion.Incredibles, true },
        { GameVersion.ROTU, true },
        { GameVersion.Ratatouille, true },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, bool forceAlphaWrite)
    {
        var asset = Assert.IsType<UIImageDynamicAsset>(Read([.. Prefix(DynamicKind.UIImage, 0, 1), .. Body(forceAlphaWrite)], ProfileFor(game)));

        AssertUI(asset);
        Assert.Equal(new AssetId(0xD1), asset.TextureId);
        Assert.Equal(new Vector2(0, 0.25f), asset.Physical.UV1);
        Assert.Equal(new Vector2(1, 0.25f), asset.Physical.UV2);
        Assert.Equal(new Vector2(1, 1), asset.Physical.UV3);
        Assert.Equal(new Vector2(0, 1), asset.Physical.UV4);
        Assert.Equal(90f, asset.Physical.Rotation);
        Assert.Equal(5, asset.Physical.ImageFlags);
        Assert.Equal(1, asset.Physical.AddressModeU);
        Assert.Equal(0, asset.Physical.AddressModeV);
        Assert.Equal(new Rgba(1, 1, 1, 1), asset.Physical.Color1);
        Assert.Equal(new Rgba(1, 0, 0, 1), asset.Physical.Color2);
        Assert.Equal(new Rgba(0, 1, 0, 1), asset.Physical.Color3);
        Assert.Equal(new Rgba(0, 0, 1, 0), asset.Physical.Color4);
        Assert.Equal(forceAlphaWrite ? 1 : 0, asset.Physical.ForceAlphaWrite);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_WithoutForceAlphaWriteQuirk_StopsAfterColors()
    {
        var profile = ProfileFor(GameVersion.Incredibles) with { UIHasForceAlphaWrite = false };

        var asset = Assert.IsType<UIImageDynamicAsset>(Read([.. Prefix(DynamicKind.UIImage, 0, 1), .. Body(false)], profile));

        Assert.Empty(asset.GetUnparsedTail().ToArray());
        Assert.Equal(0, asset.Physical.ForceAlphaWrite);
    }

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, bool forceAlphaWrite)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.UIImage, 1, 1), .. Body(forceAlphaWrite), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Write_UnderTSSM_LeavesOutForceAlphaWrite()
    {
        var asset = new UIImageDynamicAsset();
        asset.Physical.ForceAlphaWrite = 1;

        Assert.Equal(16 + 124, Write(asset, ProfileFor(GameVersion.TSSM)).Length);
        Assert.Equal(16 + 128, Write(asset, ProfileFor(GameVersion.Incredibles)).Length);
    }
}
