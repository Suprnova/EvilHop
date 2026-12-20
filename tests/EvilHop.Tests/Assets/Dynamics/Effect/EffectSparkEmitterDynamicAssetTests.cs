using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectSparkEmitterDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(50, Big),                                              // UpdateDistance
        .. UInt32(0xD1, Big),                                            // TextureId
        .. UInt32(2, Big),                                               // EmitterFlags
        .. UInt32(0xD2, Big),                                            // AttachToId
        .. Single(1, Big), .. Single(2, Big), .. Single(3, Big),          // Position
        .. Int32(30, Big),                                               // SparkCount
        .. Single(0.1f, Big),                                            // Period
        .. Single(0.05f, Big),                                           // PeriodRand
        .. Single(0.5f, Big),                                            // LifetimeMin
        .. Single(0.25f, Big),                                           // LifetimeRand
        .. Single(90, Big),                                              // Yaw
        .. Single(45, Big),                                              // Pitch
        .. Single(60, Big),                                              // DirectionVary
        .. Single(5, Big),                                               // VelocityMin
        .. Single(2, Big),                                               // VelocityRand
        .. Single(20, Big),                                              // Gravity
        .. Single(0.1f, Big),                                            // SizeMin
        .. Single(0.05f, Big),                                           // SizeRand
        .. UInt32(0xD3, Big),                                            // Glint.TextureId
        .. Single(0.3f, Big), .. Single(0.15f, Big), .. Single(0.5f, Big), // Glint.LengthMin, LengthRand, LengthMax
        .. Single(1, Big), .. Single(0.7f, Big), .. Single(0.1f, Big), .. Single(1, Big), // Light.Color
        .. Single(5, Big), .. Single(0.1f, Big), .. Single(0.2f, Big), .. Single(0.5f, Big), // Light.Radius, Up, Max, Down
        .. UInt32(0xD4, Big),                                            // SoundId
    ];

    public static TheoryData<GameVersion> Games => [GameVersion.ROTU, GameVersion.Ratatouille];

    [Theory]
    [MemberData(nameof(Games))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game)
    {
        var asset = Assert.IsType<EffectSparkEmitterDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSparkEmitter, 0, 6), .. Body()], ProfileFor(game)));

        Assert.Equal(50f, asset.Physical.UpdateDistance);
        Assert.Equal(new AssetId(0xD1), asset.Physical.TextureId);
        Assert.Equal(2u, asset.Physical.EmitterFlags);
        Assert.Equal(new AssetId(0xD2), asset.AttachToId);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Position);
        Assert.Equal(30, asset.Physical.SparkCount);
        Assert.Equal(0.1f, asset.Physical.Period);
        Assert.Equal(0.05f, asset.Physical.PeriodRand);
        Assert.Equal(0.5f, asset.Physical.LifetimeMin);
        Assert.Equal(0.25f, asset.Physical.LifetimeRand);
        Assert.Equal(90f, asset.Physical.Yaw);
        Assert.Equal(45f, asset.Physical.Pitch);
        Assert.Equal(60f, asset.Physical.DirectionVary);
        Assert.Equal(5f, asset.Physical.VelocityMin);
        Assert.Equal(2f, asset.Physical.VelocityRand);
        Assert.Equal(20f, asset.Physical.Gravity);
        Assert.Equal(0.1f, asset.Physical.SizeMin);
        Assert.Equal(0.05f, asset.Physical.SizeRand);
        Assert.Equal(new AssetId(0xD3), asset.Glint.TextureId);
        Assert.Equal(0.3f, asset.Glint.LengthMin);
        Assert.Equal(0.15f, asset.Glint.LengthRand);
        Assert.Equal(0.5f, asset.Glint.LengthMax);
        Assert.Equal(new Rgba(1, 0.7f, 0.1f, 1), asset.Light.Color);
        Assert.Equal(5f, asset.Light.Radius);
        Assert.Equal(0.1f, asset.Light.Up);
        Assert.Equal(0.2f, asset.Light.Max);
        Assert.Equal(0.5f, asset.Light.Down);
        Assert.Equal(new AssetId(0xD4), asset.SoundId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSparkEmitter, 0, 5), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Theory]
    [MemberData(nameof(Games))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.EffectSparkEmitter, 1, 6), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
