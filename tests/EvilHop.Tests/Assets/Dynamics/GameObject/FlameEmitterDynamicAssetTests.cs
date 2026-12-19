using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class FlameEmitterDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body(bool revised, bool sound) =>
    [
        .. UInt32(2, Big),                                               // EmitterFlags
        .. Single(1, Big), .. Single(2, Big), .. Single(3, Big),          // Location
        .. Single(0, Big), .. Single(1, Big), .. Single(0, Big),          // Direction
        .. Single(2, Big), .. Single(3.5f, Big), .. Single(1, Big),       // Scale
        .. Single(0.1f, Big),                                            // HeatRandom
        .. Single(15, Big),                                              // Damage
        .. (revised ? Single(0.33f, Big) : (byte[])[]),                  // DamageBoxHeightRatio
        .. Single(10, Big),                                              // Knockback
        .. (sound ? UInt32(0xD1, Big) : (byte[])[]),                     // SoundId
        .. (revised ? UInt32(0xD2, Big) : (byte[])[]),                   // DriverId
    ];

    public static TheoryData<GameVersion, short, bool> Layouts => new()
    {
        { GameVersion.TSSM, 4, false },
        { GameVersion.Incredibles, 4, true },
        { GameVersion.ROTU, 5, true },
        { GameVersion.Ratatouille, 5, true },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, short version, bool sound)
    {
        bool revised = version == 5;
        var asset = Assert.IsType<FlameEmitterDynamicAsset>(
            Read([.. Prefix(DynamicKind.FlameEmitter, 0, version), .. Body(revised, sound)], ProfileFor(game)));

        Assert.Equal(2u, asset.Physical.EmitterFlags);
        Assert.Equal(new Vector3(1, 2, 3), asset.Physical.Location);
        Assert.Equal(new Vector3(0, 1, 0), asset.Physical.Direction);
        Assert.Equal(new Vector3(2, 3.5f, 1), asset.Physical.Scale);
        Assert.Equal(0.1f, asset.Physical.HeatRandom);
        Assert.Equal(15f, asset.Physical.Damage);
        Assert.Equal(revised ? 0.33f : 0, asset.Physical.DamageBoxHeightRatio);
        Assert.Equal(10f, asset.Physical.Knockback);
        Assert.Equal(sound ? new AssetId(0xD1) : AssetId.None, asset.SoundId);
        Assert.Equal(revised ? new AssetId(0xD2) : AssetId.None, asset.DriverId);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_WithoutSoundQuirk_StopsAfterKnockback()
    {
        var profile = ProfileFor(GameVersion.Incredibles) with { FlameEmitterHasSound = false };

        var asset = Assert.IsType<FlameEmitterDynamicAsset>(Read([.. Prefix(DynamicKind.FlameEmitter, 0, 4), .. Body(false, false)], profile));

        Assert.Empty(asset.GetUnparsedTail().ToArray());
        Assert.Equal(AssetId.None, asset.SoundId);
    }

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.FlameEmitter, 0, 5), .. Body(true, true)], ProfileFor(GameVersion.TSSM)));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinks_RoundTripsBytes(GameVersion game, short version, bool sound)
    {
        var profile = ProfileFor(game);
        byte[] data = [.. Prefix(DynamicKind.FlameEmitter, 1, version), .. Body(version == 5, sound), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
