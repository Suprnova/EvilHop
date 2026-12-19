using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;
using static EvilHop.Tests.Serialization.UITestHelpers;

namespace EvilHop.Tests.Serialization;

public class UIBoxDynamicAssetTests
{
    private static byte[] PartBytes(int index) =>
    [
        .. UInt32(0xE0u + (uint)index, Endianness.Big),                     // TextureId
        0xFF, 0xFF, 0xFF, 0x80,                                             // Color
        .. Single(0, Endianness.Big), .. Single(0, Endianness.Big),         // UV1
        .. Single(0.3125f, Endianness.Big), .. Single(0, Endianness.Big),   // UV2
        .. Single(0.3125f, Endianness.Big), .. Single(1, Endianness.Big),   // UV3
        .. Single(0, Endianness.Big), .. Single(1, Endianness.Big),         // UV4
        .. Int32(index * 90, Endianness.Big),                               // Rotation
        (byte)(index == 8 ? 0 : 1), 0x00, 0x00, 0x00,                       // Enabled, padding
    ];

    private static byte[] Body(bool forceAlphaWrite) =>
    [
        .. UIBody(),
        .. Enumerable.Range(0, 9).SelectMany(PartBytes),
        .. Single(4, Endianness.Big), .. Single(5, Endianness.Big),        // BorderWidth, BorderHeight
        .. Single(1, Endianness.Big), .. Single(1, Endianness.Big),        // WidthPerUV, HeightPerUV
        .. Single(0.5f, Endianness.Big), .. Single(0.5f, Endianness.Big),  // CenterWidthPerUV, CenterHeightPerUV
        0x01, 0x01, 0x00, 0x01,                                            // ScaleHSide, ScaleVSide, ScaleCenter, StretchUVsOnMotionScale
        .. (forceAlphaWrite ? (byte[])[0x01, 0x00, 0x00, 0x00] : []),      // ForceAlphaWrite, padding
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<UIBoxDynamicAsset>(Read([.. Prefix(DynamicKind.UIBox, 0, 2), .. Body(true)], ProfileFor(game)));

        AssertUI(asset);
        Assert.Equal(9, asset.Parts.Length);
        var part = asset.Parts[2];
        Assert.Equal(new AssetId(0xE2), part.TextureId);
        Assert.Equal(new Rgba(1, 1, 1, 0x80 / 255f), part.Color);
        Assert.Equal(new Vector2(0, 0), part.UV1);
        Assert.Equal(new Vector2(0.3125f, 0), part.UV2);
        Assert.Equal(new Vector2(0.3125f, 1), part.UV3);
        Assert.Equal(new Vector2(0, 1), part.UV4);
        Assert.Equal(180, part.Rotation);
        Assert.Equal(1, part.Enabled);
        Assert.Equal(0, asset.Parts[8].Enabled);
        Assert.Equal(4f, asset.Physical.BorderWidth);
        Assert.Equal(5f, asset.Physical.BorderHeight);
        Assert.Equal(1f, asset.Physical.WidthPerUV);
        Assert.Equal(1f, asset.Physical.HeightPerUV);
        Assert.Equal(0.5f, asset.Physical.CenterWidthPerUV);
        Assert.Equal(0.5f, asset.Physical.CenterHeightPerUV);
        Assert.Equal(1, asset.Physical.ScaleHSide);
        Assert.Equal(1, asset.Physical.ScaleVSide);
        Assert.Equal(0, asset.Physical.ScaleCenter);
        Assert.Equal(1, asset.Physical.StretchUVsOnMotionScale);
        Assert.Equal(1, asset.Physical.ForceAlphaWrite);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void ReadAndWrite_WithoutForceAlphaWriteQuirk_RoundTripsShorterRegion()
    {
        var profile = ProfileFor(GameVersion.Incredibles) with { UIHasForceAlphaWrite = false };
        byte[] data = [.. Prefix(DynamicKind.UIBox, 1, 2), .. Body(false), .. LinkBytes(3, 4, 0x77)];

        var asset = Assert.IsType<UIBoxDynamicAsset>(Read(data, profile));

        Assert.Empty(asset.GetUnparsedTail().ToArray());
        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.UIBox, 1, 2), .. Body(true), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void New_HasNineParts() => Assert.Equal(9, new UIBoxDynamicAsset().Parts.Length);

    [Fact]
    public void Parts_AssignedWrongLength_Throws() =>
        Assert.Throws<ArgumentException>(() => new UIBoxDynamicAsset { Parts = [new UIBoxDynamicAsset.Part()] });
}
