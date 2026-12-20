using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class RubbleGeneratorDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] VersionFiveBody(uint modelOffset = 60) =>
    [
        .. UInt32(1, Big),                                               // GeneratorFlags
        .. UInt32(0xD1, Big),                                            // SpawnFromId
        .. UInt32(0xD2, Big),                                            // SpawnToId
        .. UInt32(2, Big),                                               // ModelCount
        .. UInt32(modelOffset, Big),                                     // ModelOffset
        .. Single(0.4f, Big),                                            // SpawnRate
        .. UInt32(10, Big),                                              // SpawnLimit
        .. Single(8, Big),                                               // MinVelocity
        .. Single(13, Big),                                              // MaxVelocity
        .. UInt32(1, Big),                                               // MinRotationCount
        .. UInt32(3, Big),                                               // MaxRotationCount
        .. UInt32(1, Big),                                               // LandEffectType
        .. UInt32(1, Big),                                               // RepeatType
        .. UInt32(0xD3, Big),                                            // LaunchSoundGroupId
        .. UInt32(0xD4, Big),                                            // LandSoundGroupId
        .. UInt32(0xE1, Big),                                            // Models[0]
        .. UInt32(0xE2, Big),                                            // Models[1]
    ];

    private static byte[] VersionEightBody() =>
    [
        .. UInt32(0x28, Big),                                            // GeneratorFlags
        .. UInt32(0xD1, Big),                                            // SpawnFromId
        .. UInt32(0xD2, Big),                                            // SpawnToId
        .. UInt32(1, Big),                                               // ModelCount
        .. UInt32(68, Big),                                              // ModelOffset
        .. Single(0.25f, Big),                                           // SpawnRate
        .. UInt32(5, Big),                                               // SpawnLimit
        .. Single(20, Big),                                              // MinLaunchAngle
        .. Single(45, Big),                                              // MaxLaunchAngle
        .. Single(0.25f, Big),                                           // MinBouncesDistanceRatio
        .. Single(0.75f, Big),                                           // MaxBouncesDistanceRatio
        .. Single(2, Big),                                               // MinRotations
        .. Single(5, Big),                                               // MaxRotations
        .. UInt32(1, Big),                                               // LandEffectType
        .. UInt32(0, Big),                                               // RepeatType
        .. UInt32(0xD3, Big),                                            // LaunchSoundGroupId
        .. UInt32(0xD4, Big),                                            // LandSoundGroupId
        .. UInt32(0xE1, Big),                                            // Models[0]
    ];

    [Fact]
    public void Read_VersionFive_PopulatesFields()
    {
        var asset = Assert.IsType<RubbleGeneratorDynamicAsset>(
            Read([.. Prefix(DynamicKind.RubbleGenerator, 0, 5), .. VersionFiveBody()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(1u, asset.Physical.GeneratorFlags);
        Assert.Equal(new AssetId(0xD1), asset.SpawnFromId);
        Assert.Equal(new AssetId(0xD2), asset.SpawnToId);
        Assert.Equal(0.4f, asset.Physical.SpawnRate);
        Assert.Equal(10u, asset.Physical.SpawnLimit);
        Assert.Equal(8f, asset.Physical.MinVelocity);
        Assert.Equal(13f, asset.Physical.MaxVelocity);
        Assert.Equal(1u, asset.Physical.MinRotationCount);
        Assert.Equal(3u, asset.Physical.MaxRotationCount);
        Assert.Equal(1u, asset.Physical.LandEffectType);
        Assert.Equal(1u, asset.Physical.RepeatType);
        Assert.Equal(new AssetId(0xD3), asset.LaunchSoundGroupId);
        Assert.Equal(new AssetId(0xD4), asset.LandSoundGroupId);
        Assert.Equal([new AssetId(0xE1), new AssetId(0xE2)], asset.Models);
        Assert.Equal(2u, asset.Physical.ModelCount);
        Assert.Equal(60u, asset.Physical.ModelOffset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_VersionEight_PopulatesFields()
    {
        var asset = Assert.IsType<RubbleGeneratorDynamicAsset>(
            Read([.. Prefix(DynamicKind.RubbleGenerator, 0, 8), .. VersionEightBody()], ProfileFor(GameVersion.ROTU)));

        Assert.Equal(0x28u, asset.Physical.GeneratorFlags);
        Assert.Equal(20f, asset.Physical.MinLaunchAngle);
        Assert.Equal(45f, asset.Physical.MaxLaunchAngle);
        Assert.Equal(0.25f, asset.Physical.MinBouncesDistanceRatio);
        Assert.Equal(0.75f, asset.Physical.MaxBouncesDistanceRatio);
        Assert.Equal(2f, asset.Physical.MinRotations);
        Assert.Equal(5f, asset.Physical.MaxRotations);
        Assert.Equal(new AssetId(0xD4), asset.LandSoundGroupId);
        Assert.Equal([new AssetId(0xE1)], asset.Models);
        Assert.Equal(68u, asset.Physical.ModelOffset);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_ModelsElsewhere_LeavesThemInTail()
    {
        var asset = Assert.IsType<RubbleGeneratorDynamicAsset>(
            Read([.. Prefix(DynamicKind.RubbleGenerator, 0, 5), .. VersionFiveBody(modelOffset: 64)], ProfileFor(GameVersion.Incredibles)));

        Assert.Empty(asset.Models);
        Assert.Equal(2u, asset.Physical.ModelCount);
        Assert.Equal(64u, asset.Physical.ModelOffset);
        Assert.Equal(8, asset.GetUnparsedTail().Length);
    }

    [Fact]
    public void ModelCount_FollowsModels()
    {
        var asset = new RubbleGeneratorDynamicAsset();
        asset.Models.Add(new AssetId(0xE1));

        Assert.Equal(1u, asset.Physical.ModelCount);
        Assert.Equal(60u, asset.Physical.ModelOffset);
    }

    [Fact]
    public void Read_UnderTSSM_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.RubbleGenerator, 0, 5), .. VersionFiveBody()], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [InlineData(GameVersion.Incredibles, 5, 60u)]
    [InlineData(GameVersion.Incredibles, 5, 64u)]
    [InlineData(GameVersion.ROTU, 8, 68u)]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version, uint modelOffset)
    {
        var profile = ProfileFor(game);
        byte[] body = version == 5 ? VersionFiveBody(modelOffset) : VersionEightBody();
        byte[] data = [.. Prefix(DynamicKind.RubbleGenerator, 1, version), .. body, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
