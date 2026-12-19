using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class BoulderGeneratorDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body(bool bfbb) =>
    [
        .. UInt32(0xD1, Big),                                            // ObjectId
        .. Single(1, Big), .. Single(2, Big), .. Single(3, Big),          // Offset
        .. Single(0.5f, Big),                                            // OffsetRand
        .. Single(0, Big), .. Single(-2, Big), .. Single(5, Big),         // InitialVelocity
        .. Single(45, Big),                                              // VelocityAngleRand
        .. Single(0.2f, Big),                                            // VelocityMagnitudeRand
        .. Single(0, Big), .. Single(90, Big), .. Single(0, Big),         // InitialAxis or Rotation
        .. (bfbb ? Single(3, Big) : UInt32(1, Big)),                     // AngularVelocity or GeneratorFlags
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.BFBB, GameVersion.TSSM, GameVersion.Incredibles, GameVersion.ROTU];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        bool bfbb = game == GameVersion.BFBB;
        var asset = Assert.IsType<BoulderGeneratorDynamicAsset>(
            Read([.. Prefix(DynamicKind.BoulderGenerator, 0, 1), .. Body(bfbb)], ProfileFor(game)));

        Assert.Equal(new AssetId(0xD1), asset.ObjectId);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Offset);
        Assert.Equal(0.5f, asset.Physical.OffsetRand);
        Assert.Equal(new Vector3(0, -2, 5), asset.Physical.InitialVelocity);
        Assert.Equal(45f, asset.Physical.VelocityAngleRand);
        Assert.Equal(0.2f, asset.Physical.VelocityMagnitudeRand);
        Assert.Equal(bfbb ? new Vector3(0, 90, 0) : Vector3.Zero, asset.Physical.InitialAxis);
        Assert.Equal(bfbb ? 3f : 0, asset.Physical.AngularVelocity);
        Assert.Equal(bfbb ? Vector3.Zero : new Vector3(0, 90, 0), asset.Physical.Rotation);
        Assert.Equal(bfbb ? 0u : 1u, asset.Physical.GeneratorFlags);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderRatatouille_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.BoulderGenerator, 0, 1), .. Body(false)], ProfileFor(GameVersion.Ratatouille)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.BoulderGenerator, 1, 1), .. Body(game == GameVersion.BFBB), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
