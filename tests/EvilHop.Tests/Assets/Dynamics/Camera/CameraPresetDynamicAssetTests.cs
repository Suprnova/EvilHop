using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class CameraPresetDynamicAssetTests
{
    private static FormatProfile Profile => IncrediblesSerializer.DefaultProfile.OnGameCube();

    private static byte[] Body() =>
    [
        .. UInt32(0x00000007, Endianness.Big), // PresetFlags
        .. UInt32(0xD1, Endianness.Big),       // CheckpointId
        .. Single(55.25f, Endianness.Big), .. Single(-2.75f, Endianness.Big), .. Single(60.5f, Endianness.Big), // Location
        .. Single(2.5f, Endianness.Big),       // Yaw
        .. Single(0.375f, Endianness.Big),     // Pitch
        .. Single(-0.125f, Endianness.Big),    // Roll
    ];

    [Fact]
    public void Read_SupportedLayout_ProducesCameraPresetDynamicAsset() =>
        Assert.IsType<CameraPresetDynamicAsset>(Read([.. Prefix(DynamicKind.CameraPreset, 0, 1), .. Body()], Profile));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(DynamicKind.CameraPreset, 0, 2), .. Body()], Profile));

    [Fact]
    public void Read_PopulatesFields()
    {
        var asset = (CameraPresetDynamicAsset)Read([.. Prefix(DynamicKind.CameraPreset, 0, 1), .. Body()], Profile);

        Assert.Equal(7u, asset.Physical.PresetFlags);
        Assert.Equal(new AssetId(0xD1), asset.CheckpointId);
        Assert.Equal(new Vector3(55.25f, -2.75f, 60.5f), asset.Physical.Location);
        Assert.Equal(2.5f, asset.Physical.Yaw);
        Assert.Equal(0.375f, asset.Physical.Pitch);
        Assert.Equal(-0.125f, asset.Physical.Roll);
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        byte[] data = [.. Prefix(DynamicKind.CameraPreset, 1, 1), .. Body(), 0xCA, 0xFE, .. LinkBytes(3, 4, 0x77)];

        var asset = Read(data, Profile);

        Assert.Single(asset.Links);
        Assert.Equal(data, Write(asset, Profile));
    }
}
