using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class HUDMeterFontDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] VersionTwoBody() =>
    [
        .. Single(260, Big), .. Single(52, Big), .. Single(0, Big),      // Location
        .. Single(24, Big), .. Single(28, Big), .. Single(0, Big),       // Size
        .. Single(1, Big),                                               // StartValue
        .. Single(0, Big),                                               // MinValue
        .. Single(10, Big),                                              // MaxValue
        .. Single(0.5f, Big),                                            // IncrementTime
        .. Single(0.1f, Big),                                            // DecrementTime
        .. UInt32(0xD1, Big),                                            // StartIncrementSoundId
        .. UInt32(0xD2, Big),                                            // IncrementSoundId
        .. UInt32(0xD3, Big),                                            // StartDecrementSoundId
        .. UInt32(0xD4, Big),                                            // DecrementSoundId
        .. UInt32(2, Big),                                               // Font.FontId
        .. Int32(1, Big),                                                // Font.Justify
        .. Single(16, Big),                                              // Font.Width
        .. Single(18, Big),                                              // Font.Height
        .. Single(-2, Big),                                              // Font.Space
        .. Single(1.5f, Big),                                            // Font.DropX
        .. Single(2.5f, Big),                                            // Font.DropY
        0xFF, 0x00, 0xE6, 0xFF,                                          // Font.Color
        0x00, 0x46, 0x55, 0xC8,                                          // Font.DropColor
    ];

    private static byte[] VersionThreeBody() =>
    [
        .. VersionTwoBody(),
        0x01, 0x00, 0x00, 0x00,                                          // CounterMode, padding
    ];

    [Fact]
    public void Read_VersionThree_PopulatesFields()
    {
        var asset = Assert.IsType<HUDMeterFontDynamicAsset>(
            Read([.. Prefix(DynamicKind.HUDMeterFont, 0, 3), .. VersionThreeBody()], ProfileFor(GameVersion.BFBB)));

        Assert.Equal(new Vector3(260, 52, 0), asset.Physical.Location);
        Assert.Equal(new Vector3(24, 28, 0), asset.Physical.Size);
        Assert.Equal(1f, asset.Physical.StartValue);
        Assert.Equal(0f, asset.Physical.MinValue);
        Assert.Equal(10f, asset.Physical.MaxValue);
        Assert.Equal(0.5f, asset.Physical.IncrementTime);
        Assert.Equal(0.1f, asset.Physical.DecrementTime);
        Assert.Equal(new AssetId(0xD1), asset.StartIncrementSoundId);
        Assert.Equal(new AssetId(0xD2), asset.IncrementSoundId);
        Assert.Equal(new AssetId(0xD3), asset.StartDecrementSoundId);
        Assert.Equal(new AssetId(0xD4), asset.DecrementSoundId);
        Assert.Equal(2u, asset.Font.FontId);
        Assert.Equal(1, asset.Font.Justify);
        Assert.Equal(16f, asset.Font.Width);
        Assert.Equal(18f, asset.Font.Height);
        Assert.Equal(-2f, asset.Font.Space);
        Assert.Equal(1.5f, asset.Font.DropX);
        Assert.Equal(2.5f, asset.Font.DropY);
        Assert.Equal(1, asset.Physical.CounterMode);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_VersionTwo_HasNoCounterMode()
    {
        var asset = Assert.IsType<HUDMeterFontDynamicAsset>(
            Read([.. Prefix(DynamicKind.HUDMeterFont, 0, 2), .. VersionTwoBody()], ProfileFor(GameVersion.TSSM)));

        Assert.Equal(2.5f, asset.Font.DropY);
        Assert.Equal(0, asset.Physical.CounterMode);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.HUDMeterFont, 0, 2), .. VersionTwoBody()], ProfileFor(GameVersion.Incredibles)));

    [Theory]
    [InlineData(GameVersion.BFBB, 3)]
    [InlineData(GameVersion.TSSM, 2)]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.HUDMeterFont, 1, version), .. (version == 3 ? VersionThreeBody() : VersionTwoBody()), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
