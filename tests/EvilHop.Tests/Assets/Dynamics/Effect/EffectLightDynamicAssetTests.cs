using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLightDynamicAssetTests
{
    private static byte[] Body(Endianness order, uint lightType = 3) =>
    [
        .. UInt32(lightType, order),                                                  // LightType
        .. UInt32(0xD1, order),                                                       // LightEffectId
        .. Single(1.3f, order),                                                       // LightEffectSpeed
        .. UInt32(0x1F, order),                                                       // LightFlags
        .. Single(1, order), .. Single(0.5f, order), .. Single(0.25f, order), .. Single(1, order), // LightColor
        .. Single(57.5f, order), .. Single(-5.5f, order), .. Single(18.25f, order),   // Center
        .. Single(40, order),                                                         // Radius
        .. UInt32(0xD2, order),                                                       // AttachId
        .. UInt32(0xD3, order),                                                       // LightCardId
        .. Single(2, order),                                                          // LightCardScale
    ];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.ROTU, Platform.PlayStation2 },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;

        var asset = Assert.IsType<EffectLightDynamicAsset>(
            Read([.. Prefix(DynamicKind.EffectLight, 0, 2, profile.Endianness), .. Body(profile.Endianness)], profile));

        Assert.Equal(EffectLightDynamicAsset.LightKind.Point, asset.Physical.LightType);
        Assert.Equal(new AssetId(0xD1), asset.LightEffectId);
        Assert.Equal(1.3f, asset.Physical.LightEffectSpeed);
        Assert.Equal(0x1Fu, asset.Physical.LightFlags);
        Assert.Equal(new Rgba(1, 0.5f, 0.25f, 1), asset.Physical.LightColor);
        Assert.Equal(new Vector3(57.5f, -5.5f, 18.25f), asset.Physical.Center);
        Assert.Equal(40f, asset.Physical.Radius);
        Assert.Equal(new AssetId(0xD2), asset.AttachId);
        Assert.Equal(new AssetId(0xD3), asset.LightCardId);
        Assert.Equal(2f, asset.Physical.LightCardScale);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderIncredibles_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read(
            [.. Prefix(DynamicKind.EffectLight, 0, 2), .. Body(Endianness.Big)], IncrediblesSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [InlineData(0u)]
    [InlineData(0xFFu)]
    public void ReadAndWrite_AnyLightType_RoundTripsBytes(uint lightType)
    {
        var profile = ROTUSerializer.DefaultProfile.OnGameCube();
        byte[] data = [.. Prefix(DynamicKind.EffectLight, 1, 2), .. Body(Endianness.Big, lightType), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
