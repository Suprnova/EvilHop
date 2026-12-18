using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EffectLightningDynamicAssetTests
{
    private static byte[] Body(Endianness order) =>
    [
        .. Single(-131.75f, order), .. Single(11.5f, order), .. Single(-45.5f, order), // StartPosition
        .. Single(-138.25f, order), .. Single(10.5f, order), .. Single(-41.75f, order), // EndPosition
        0xFF, 0xC8, 0xC8, 0xFF,                    // Color
        .. Single(1.5f, order),                    // Thickness
        .. Single(0.25f, order),                   // BranchSpeed
        .. UInt32(0xD1, order),                    // MainTextureId
        .. UInt32(0xD2, order),                    // BranchTextureId
        .. Int32(10, order),                       // Damage
        .. Single(10f, order),                     // KnockBackSpeed
        .. UInt32(0xD3, order),                    // SoundId
        .. UInt32(0xD4, order),                    // SoundHit1Id
        .. UInt32(0xD5, order),                    // SoundHit2Id
        .. UInt32(0xD6, order),                    // FollowStartId
        .. UInt32(0xD7, order),                    // FollowEndId
        .. UInt32(1, order),                       // CollisionEnabled
    ];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.Xbox },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;

        var asset = Assert.IsType<EffectLightningDynamicAsset>(
            Read([.. Prefix(DynamicKind.EffectLightning, 0, 2, profile.Endianness), .. Body(profile.Endianness)], profile));

        Assert.Equal(new Vector3(-131.75f, 11.5f, -45.5f), asset.Physical.StartPosition);
        Assert.Equal(new Vector3(-138.25f, 10.5f, -41.75f), asset.Physical.EndPosition);
        Assert.Equal(new Rgba(1f, 200 / 255f, 200 / 255f, 1f), asset.Physical.Color);
        Assert.Equal(1.5f, asset.Physical.Thickness);
        Assert.Equal(0.25f, asset.Physical.BranchSpeed);
        Assert.Equal(new AssetId(0xD1), asset.MainTextureId);
        Assert.Equal(new AssetId(0xD2), asset.BranchTextureId);
        Assert.Equal(10, asset.Physical.Damage);
        Assert.Equal(10f, asset.Physical.KnockBackSpeed);
        Assert.Equal(new AssetId(0xD3), asset.SoundId);
        Assert.Equal(new AssetId(0xD4), asset.SoundHit1Id);
        Assert.Equal(new AssetId(0xD5), asset.SoundHit2Id);
        Assert.Equal(new AssetId(0xD6), asset.FollowStartId);
        Assert.Equal(new AssetId(0xD7), asset.FollowEndId);
        Assert.Equal(1u, asset.Physical.CollisionEnabled);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.EffectLightning, 0, 1), .. Body(Endianness.Big)], GameCubeProfile));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;
        byte[] data = [.. Prefix(DynamicKind.EffectLightning, 1, 2, order), .. Body(order), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77, order)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
