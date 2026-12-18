using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectRumbleSphericalEmitterDynamicAssetTests
{
    private static byte[] Body(Endianness order, byte padding = 0) =>
    [
        .. UInt32(0xD1, order),                                                        // EffectId
        .. Single(15, order),                                                          // Radius
        .. Single(32.5f, order), .. Single(-26.5f, order), .. Single(221.75f, order),  // Position
        0x00, 0x01, 0x01, padding,                                                     // OnlyRumbleOnY, FallOff, OnlyOnFloor
    ];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.Xbox },
        { GameVersion.ROTU, Platform.PlayStation2 },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;

        var asset = Assert.IsType<EffectRumbleSphericalEmitterDynamicAsset>(
            Read([.. Prefix(DynamicKind.EffectRumbleSphericalEmitter, 0, 1, profile.Endianness), .. Body(profile.Endianness)], profile));

        Assert.Equal(new AssetId(0xD1), asset.EffectId);
        Assert.Equal(15f, asset.Physical.Radius);
        Assert.Equal(new Vector3(32.5f, -26.5f, 221.75f), asset.Physical.Position);
        Assert.Equal(0, asset.Physical.OnlyRumbleOnY);
        Assert.Equal(1, asset.Physical.FallOff);
        Assert.Equal(1, asset.Physical.OnlyOnFloor);
    }

    [Fact]
    public void Read_UnderRatatouille_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read(
            [.. Prefix(DynamicKind.EffectRumbleSphericalEmitter, 0, 1), .. Body(Endianness.Big)], RatatouilleSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;
        byte[] data = [.. Prefix(DynamicKind.EffectRumbleSphericalEmitter, 1, 1, order), .. Body(order), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77, order)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [InlineData(0x01)]
    [InlineData(0xFF)]
    public void ReadAndWrite_NonZeroPadding_WritesZeroPadding(byte padding)
    {
        var profile = TSSMSerializer.DefaultProfile.OnGameCube();
        var asset = Read([.. Prefix(DynamicKind.EffectRumbleSphericalEmitter, 0, 1), .. Body(Endianness.Big, padding)], profile);

        Assert.Equal([.. Prefix(DynamicKind.EffectRumbleSphericalEmitter, 0, 1), .. Body(Endianness.Big)], Write(asset, profile));
    }
}
