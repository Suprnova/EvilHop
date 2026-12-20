using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class LogicFunctionGeneratorDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(1, Big),                                               // StartCycleWidth
        .. Single(0.1f, Big),                                            // MiddleCycleWidth
        .. Single(0.02f, Big),                                           // EndCycleWidth
        .. Single(0.5f, Big),                                            // StartPulseWidth
        .. Single(0.25f, Big),                                           // MiddlePulseWidth
        .. Single(0.01f, Big),                                           // EndPulseWidth
        .. Single(8, Big),                                               // MiddleTime
        .. Single(36, Big),                                              // EndTime
        0x01,                                                            // MiddleEnabled
        0x01,                                                            // EndEnabled
        0x00, 0x00,                                                      // padding
    ];

    [Fact]
    public void Read_SupportedLayout_PopulatesFields()
    {
        var asset = Assert.IsType<LogicFunctionGeneratorDynamicAsset>(Read([.. Prefix(DynamicKind.LogicFunctionGenerator, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(1f, asset.Physical.StartCycleWidth);
        Assert.Equal(0.1f, asset.Physical.MiddleCycleWidth);
        Assert.Equal(0.02f, asset.Physical.EndCycleWidth);
        Assert.Equal(0.5f, asset.Physical.StartPulseWidth);
        Assert.Equal(0.25f, asset.Physical.MiddlePulseWidth);
        Assert.Equal(0.01f, asset.Physical.EndPulseWidth);
        Assert.Equal(8f, asset.Physical.MiddleTime);
        Assert.Equal(36f, asset.Physical.EndTime);
        Assert.Equal(1, asset.Physical.MiddleEnabled);
        Assert.Equal(1, asset.Physical.EndEnabled);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderUnsupportedGame_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.LogicFunctionGenerator, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.LogicFunctionGenerator, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
