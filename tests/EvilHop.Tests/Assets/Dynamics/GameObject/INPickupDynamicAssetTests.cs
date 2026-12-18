using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class INPickupDynamicAssetTests
{
    private static byte[] Body(Endianness endianness) =>
    [
        .. UInt32(0x66BFB803, endianness),                                                  // TypeHash
        .. Single(-174.5f, endianness), .. Single(20.25f, endianness), .. Single(31.5f, endianness), // Position
    ];

    public static TheoryData<GameVersion, Platform> Layouts => new()
    {
        { GameVersion.Incredibles, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Read_SupportedLayout_PopulatesFields(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;

        var asset = Assert.IsType<INPickupDynamicAsset>(
            Read([.. Prefix(DynamicKind.INPickup, 0, 1, profile.Endianness), .. Body(profile.Endianness)], profile));

        Assert.Equal(0x66BFB803u, asset.Physical.TypeHash);
        Assert.Equal(new Vector3(-174.5f, 20.25f, 31.5f), asset.Physical.Position);
    }

    [Fact]
    public void Read_UnderTSSM_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.INPickup, 0, 1), .. Body(Endianness.Big)], GameCubeProfile));

    [Theory]
    [MemberData(nameof(Layouts))]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes(GameVersion game, Platform platform)
    {
        var profile = Serializer.Create(game, platform).Profile;
        var order = profile.Endianness;
        byte[] data = [.. Prefix(DynamicKind.INPickup, 1, 1, order), .. Body(order), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77, order)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
