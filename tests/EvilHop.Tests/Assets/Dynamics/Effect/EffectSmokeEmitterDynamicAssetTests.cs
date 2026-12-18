using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectSmokeEmitterDynamicAssetTests
{
    private static byte[] Body(Endianness order) =>
    [
        .. UInt32(1, order),                                                             // EmitterFlags
        .. UInt32(0xD1, order),                                                          // AttachToId
        .. Single(-160.25f, order), .. Single(2.5f, order), .. Single(44.5f, order),     // Location
        .. Single(0, order), .. Single(1.5f, order), .. Single(0, order),                // Direction
        .. Single(1, order), .. Single(2, order), .. Single(3, order),                   // Scale
        .. UInt32(0xD2, order),                                                          // TextureId
        .. UInt16(2, order), .. UInt16(4, order),                                        // TextureRows, TextureColumns
        .. Single(30, order),                                                            // Rate
        .. Single(2, order), .. Single(4, order),                                        // LifeMin, LifeMax
        .. Single(0.5f, order), .. Single(1.5f, order),                                  // SizeMin, SizeMax
        .. Single(2, order), .. Single(3, order),                                        // VelocityMin, VelocityMax
        .. Single(2.5f, order),                                                          // Growth
        .. Single(0, order), .. Single(1, order), .. Single(0, order),                   // VelocityDirection
        .. Single(0.25f, order),                                                         // VelocityDirectionVary
        .. Single(1.5f, order),                                                          // Wind
        0xFF, 0xFF, 0xFF, 0xC8,                                                          // ColorBirth
        0x00, 0xFF, 0xFF, 0xFF,                                                          // ColorDeath
    ];

    private static byte[] UInt16(ushort value, Endianness order) =>
        order == Endianness.Big ? [(byte)(value >> 8), (byte)value] : [(byte)value, (byte)(value >> 8)];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.Ratatouille, Platform.Xbox },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;

        var asset = Assert.IsType<EffectSmokeEmitterDynamicAsset>(
            Read([.. Prefix(DynamicKind.EffectSmokeEmitter, 0, 1, profile.Endianness), .. Body(profile.Endianness)], profile));

        Assert.Equal(1u, asset.Physical.EmitterFlags);
        Assert.Equal(new AssetId(0xD1), asset.AttachToId);
        Assert.Equal(new Vector3(-160.25f, 2.5f, 44.5f), asset.Physical.Location);
        Assert.Equal(new Vector3(0, 1.5f, 0), asset.Physical.Direction);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Scale);
        Assert.Equal(new AssetId(0xD2), asset.TextureId);
        Assert.Equal(2, asset.Physical.TextureRows);
        Assert.Equal(4, asset.Physical.TextureColumns);
        Assert.Equal(30f, asset.Physical.Rate);
        Assert.Equal(2f, asset.Physical.LifeMin);
        Assert.Equal(4f, asset.Physical.LifeMax);
        Assert.Equal(0.5f, asset.Physical.SizeMin);
        Assert.Equal(1.5f, asset.Physical.SizeMax);
        Assert.Equal(2f, asset.Physical.VelocityMin);
        Assert.Equal(3f, asset.Physical.VelocityMax);
        Assert.Equal(2.5f, asset.Physical.Growth);
        Assert.Equal(new Vector3(0, 1, 0), asset.Physical.VelocityDirection);
        Assert.Equal(0.25f, asset.Physical.VelocityDirectionVary);
        Assert.Equal(1.5f, asset.Physical.Wind);
        Assert.Equal(new Rgba(1f, 1f, 1f, 200 / 255f), asset.Physical.ColorBirth);
        Assert.Equal(new Rgba(0f, 1f, 1f, 1f), asset.Physical.ColorDeath);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectSmokeEmitter, 0, 2), .. Body(Endianness.Big)], GameCubeProfile));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;
        byte[] data = [.. Prefix(DynamicKind.EffectSmokeEmitter, 1, 1, order), .. Body(order), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77, order)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
