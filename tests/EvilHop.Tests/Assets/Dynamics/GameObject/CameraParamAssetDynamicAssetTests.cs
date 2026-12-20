using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CameraParamAssetDynamicAssetTests
{
    private const Endianness Big = Endianness.Big;

    private static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] Body() =>
    [
        .. Single(-191, Big), .. Single(14, Big), .. Single(-130, Big),  // Position
        .. Single(0.5f, Big),                                            // BlendTime
        .. Single(2, Big),                                               // FovFilterPeriod
        .. Single(0.75f, Big),                                           // StartFov
        .. Single(0.25f, Big),                                           // EndFov
    ];

    [Fact]
    public void Read_UnderIncredibles_PopulatesFields()
    {
        var asset = Assert.IsType<CameraParamAssetDynamicAsset>(
            Read([.. Prefix(DynamicKind.CameraParamAsset, 0, 1), .. Body()], ProfileFor(GameVersion.Incredibles)));

        Assert.Equal(new Vector3(-191, 14, -130), asset.Physical.Position);
        Assert.Equal(0.5f, asset.Physical.BlendTime);
        Assert.Equal(2f, asset.Physical.FovFilterPeriod);
        Assert.Equal(0.75f, asset.Physical.StartFov);
        Assert.Equal(0.25f, asset.Physical.EndFov);
        Assert.Empty(asset.GetUnparsedTail().ToArray());
    }

    [Fact]
    public void Read_UnderROTU_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CameraParamAsset, 0, 1), .. Body()], ProfileFor(GameVersion.ROTU)));

    [Fact]
    public void ReadAndWrite_WithLinks_RoundTripsBytes()
    {
        var profile = ProfileFor(GameVersion.Incredibles);
        byte[] data = [.. Prefix(DynamicKind.CameraParamAsset, 1, 1), .. Body(), .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, profile));
    }
}
