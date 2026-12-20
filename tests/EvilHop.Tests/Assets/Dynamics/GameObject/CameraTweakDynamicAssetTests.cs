using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CameraTweakDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] VersionOneBody() =>
    [
        .. Int32(5, Big),                                                // Priority
        .. Single(0.5f, Big),                                            // Time
        .. Single(-10, Big),                                             // PitchAdjust
        .. Single(1.25f, Big),                                           // DistanceAdjust
    ];

    private static byte[] VersionTwoBody() =>
    [
        .. VersionOneBody(),
        .. Single(2.5f, Big),                                            // PivotHeightAdjust
        .. Single(-30, Big),                                             // FovAdjust
    ];

    public static TheoryData<GameVersion> VersionOneGames => [GameVersion.BFBB, GameVersion.TSSM, GameVersion.Incredibles];

    [Theory]
    [MemberData(nameof(VersionOneGames))]
    public void Read_VersionOne_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<CameraTweakDynamicAsset>(Read([.. Prefix(DynamicKind.CameraTweak, 0, 1), .. VersionOneBody()], ProfileFor(game)));

        Assert.Equal(5, asset.Physical.Priority);
        Assert.Equal(0.5f, asset.Physical.Time);
        Assert.Equal(-10f, asset.Physical.PitchAdjust);
        Assert.Equal(1.25f, asset.Physical.DistanceAdjust);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_VersionTwo_PopulatesExtendedFields()
    {
        var asset = Assert.IsType<CameraTweakDynamicAsset>(
            Read([.. Prefix(DynamicKind.CameraTweak, 0, 2), .. VersionTwoBody()], ProfileFor(GameVersion.Ratatouille)));

        Assert.Equal(1.25f, asset.Physical.DistanceAdjust);
        Assert.Equal(2.5f, asset.Physical.PivotHeightAdjust);
        Assert.Equal(-30f, asset.Physical.FovAdjust);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CameraTweak, 0, 1), .. VersionOneBody()], ProfileFor(GameVersion.ROTU)));

    [Theory]
    [InlineData(GameVersion.TSSM, 1)]
    [InlineData(GameVersion.Ratatouille, 2)]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.CameraTweak, 1, version), .. (version == 1 ? VersionOneBody() : VersionTwoBody()), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
