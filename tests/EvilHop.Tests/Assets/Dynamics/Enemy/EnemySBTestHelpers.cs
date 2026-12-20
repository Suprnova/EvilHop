using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Numerics;

namespace EvilHop.Tests.Serialization;

internal static class EnemySBTestHelpers
{
    internal static FormatProfile GameCubeProfile => TSSMSerializer.DefaultProfile.OnGameCube();
    internal static FormatProfile XboxProfile => TSSMSerializer.DefaultProfile.OnGameCube() with { Platform = Platform.Xbox };

    internal static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new TSSMSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Id = 0x1234;
        header.Type = AssetType.Dynamic;
        header.Debug = debug;

        return (header, debug);
    }

    internal static DynamicAsset Read(byte[] data, FormatProfile? profile = null)
    {
        profile ??= GameCubeProfile;
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), profile.Endianness);
        return (DynamicAsset)AssetCodecs.Read(reader, header, debug, profile);
    }

    internal static byte[] Write(DynamicAsset asset, FormatProfile? profile = null)
    {
        profile ??= GameCubeProfile;
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    internal static byte[] Prefix(
        DynamicKind kind,
        byte linkCount,
        short version,
        Endianness endianness = Endianness.Big,
        uint baseId = 0x1234,
        short baseFlags = 0x1D) =>
    [
        .. UInt32(baseId, endianness),
        0x00,                   // BaseType
        linkCount,
        .. Int16(baseFlags, endianness),
        .. UInt32((uint)kind, endianness),
        .. Int16(version, endianness),
        0x00, 0x00,             // Handle
    ];

    internal static byte[] EntityBody(
        Endianness endianness = Endianness.Big,
        uint entityBaseId = 0x1234,
        byte entityBaseType = 0x1E,
        byte entityLinkCount = 0,
        short entityBaseFlags = 0x1D) =>
    [
        .. UInt32(entityBaseId, endianness),
        entityBaseType,
        entityLinkCount,
        .. Int16(entityBaseFlags, endianness),
        0x05,                   // EntityFlags
        0x02,                   // Subtype
        0x01,                   // PFlags
        0x08,                   // CollisionFlags
        .. UInt32(0xA1, endianness),        // SurfaceId
        .. Single(1.0f, endianness), .. Single(2.0f, endianness), .. Single(3.0f, endianness), // Angle
        .. Single(4.0f, endianness), .. Single(5.0f, endianness), .. Single(6.0f, endianness), // Position
        .. Single(1.5f, endianness), .. Single(2.5f, endianness), .. Single(3.5f, endianness), // Scale
        .. Single(0.25f, endianness), .. Single(0.5f, endianness), .. Single(0.75f, endianness), .. Single(1.0f, endianness), // ColorMultiplier
        .. Single(255.0f, endianness),      // SeeThroughSpeed
        .. UInt32(0xB1, endianness),        // ModelId
        .. UInt32(0xC1, endianness),        // AnimListId
    ];

    internal static byte[] LinkBytes(
        short sourceEvent,
        short destinationEvent,
        uint destinationAssetId,
        Endianness endianness = Endianness.Big) =>
    [
        .. Int16(sourceEvent, endianness),
        .. Int16(destinationEvent, endianness),
        .. UInt32(destinationAssetId, endianness),
        .. new byte[24],
    ];

    internal static void AssertPopulatedEntity(IEntity asset)
    {
        Assert.Equal((EntityFlags)0x05, asset.EntityFlags);
        Assert.Equal(2, asset.Physical.Subtype);
        Assert.Equal(1, asset.Physical.PFlags);
        Assert.Equal((CollisionFlags)0x08, asset.Physical.CollisionFlags);
        Assert.Equal(new AssetId(0xA1), asset.Physical.SurfaceId);
        Assert.Equal(new Vector3(1.0f, 2.0f, 3.0f), asset.Angle);
        Assert.Equal(new Vector3(4.0f, 5.0f, 6.0f), asset.Position);
        Assert.Equal(new Vector3(1.5f, 2.5f, 3.5f), asset.Scale);
        Assert.Equal(new Rgba(0.25f, 0.5f, 0.75f, 1.0f), asset.ColorMultiplier);
        Assert.Equal(255.0f, asset.Physical.SeeThroughSpeed);
        Assert.Equal(new AssetId(0xB1), asset.Physical.ModelId);
        Assert.Equal(new AssetId(0xC1), asset.Physical.AnimListId);
    }

    internal static byte[] Int16(short value, Endianness endianness)
    {
        var bytes = new byte[2];
        if (endianness == Endianness.Big)
            BinaryPrimitives.WriteInt16BigEndian(bytes, value);
        else
            BinaryPrimitives.WriteInt16LittleEndian(bytes, value);
        return bytes;
    }

    internal static byte[] UInt16(ushort value, Endianness endianness)
    {
        var bytes = new byte[2];
        if (endianness == Endianness.Big)
            BinaryPrimitives.WriteUInt16BigEndian(bytes, value);
        else
            BinaryPrimitives.WriteUInt16LittleEndian(bytes, value);
        return bytes;
    }

    internal static byte[] Int32(int value, Endianness endianness)
    {
        var bytes = new byte[4];
        if (endianness == Endianness.Big)
            BinaryPrimitives.WriteInt32BigEndian(bytes, value);
        else
            BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        return bytes;
    }

    internal static byte[] UInt32(uint value, Endianness endianness)
    {
        var bytes = new byte[4];
        if (endianness == Endianness.Big)
            BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        else
            BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        return bytes;
    }

    internal static byte[] Single(float value, Endianness endianness)
    {
        var bytes = new byte[4];
        if (endianness == Endianness.Big)
            BinaryPrimitives.WriteSingleBigEndian(bytes, value);
        else
            BinaryPrimitives.WriteSingleLittleEndian(bytes, value);
        return bytes;
    }
}
