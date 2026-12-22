using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public abstract partial class CameraAsset
{
    /// <exception cref="InvalidDataException">The stored <see cref="Kind"/> byte is not a known <see cref="CameraKind"/>.</exception>
    internal static CameraAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        // store fields for later, until we have a concrete Camera subclass instance after reading
        // kind.
        var baseId = reader.ReadAssetId(PhysicalPrefix + nameof(Physical.BaseId));
        var baseType = reader.ReadBaseType(PhysicalPrefix + nameof(Physical.BaseType));
        var linkCount = reader.ReadByte(PhysicalPrefix + nameof(Physical.LinkCount));
        var baseFlags = reader.ReadInt16<BaseAssetFlags>(PhysicalPrefix + nameof(Physical.BaseFlags));

        var position = reader.ReadVector3(nameof(Position));
        var forward = reader.ReadVector3(nameof(Forward));
        var up = reader.ReadVector3(nameof(Up));
        var left = reader.ReadVector3(nameof(Left));
        Vector3 viewOffset = default;
        short offsetStartFrames = 0, offsetEndFrames = 0;
        if (profile.CameraHasExtendedFields)
        {
            viewOffset = reader.ReadVector3(nameof(ViewOffset));
            offsetStartFrames = reader.ReadInt16(nameof(OffsetStartFrames));
            offsetEndFrames = reader.ReadInt16(nameof(OffsetEndFrames));
        }
        var fov = reader.ReadSingle(nameof(Fov));
        // TODO: the 2001-06-11 prototype's five fields here are zero in every sample; their order is assumed from the retail layout
        var transitionTime = reader.ReadSingle(nameof(TransitionTime));
        var transitionType = reader.ReadInt32<CameraTransitionKind>(nameof(TransitionType));
        var cameraFlags = reader.ReadUInt32(PhysicalPrefix + nameof(Physical.CameraFlags));
        var fadeUp = reader.ReadSingle(nameof(FadeUp));
        var fadeDown = reader.ReadSingle(nameof(FadeDown));

        // the type-specific region comes before the Kind that says how to read it: it's read once Kind is
        long typeStart = reader.BaseStream.Position;
        int typeSize = TypeDataSizeFor(profile);
        // a shorter one is zero-extended so every kind reads its full TypeDataSize
        byte[]? shortTypeData = typeSize < TypeDataSize ? [.. reader.ReadBytes(typeSize), .. new byte[TypeDataSize - typeSize]] : null;
        if (shortTypeData is null) reader.BaseStream.Seek(typeSize, SeekOrigin.Current);

        var validFlags = reader.ReadUInt32(PhysicalPrefix + nameof(Physical.ValidFlags));
        AssetId markerId1 = default, markerId2 = default;
        if (profile.CameraHasExtendedFields)
        {
            markerId1 = reader.ReadAssetId(nameof(MarkerId1));
            markerId2 = reader.ReadAssetId(nameof(MarkerId2));
        }
        var kind = reader.ReadByte<CameraKind>(nameof(Kind));
        reader.SkipPadding(3); // padding, always zero
        long typeEnd = reader.BaseStream.Position;

        CameraAsset asset;
        if (shortTypeData is null)
        {
            reader.BaseStream.Position = typeStart;
            asset = ReadType(kind, reader, profile);
            reader.EndBlock(typeStart, typeSize);
            reader.BaseStream.Position = typeEnd;
        }
        else
        {
            using var typeReader = new EndianReader(new MemoryStream(shortTypeData), profile.Endianness);
            asset = ReadType(kind, typeReader, profile);
        }

        AssetFields.Populate(asset, header, debug);
        asset.Physical.BaseId = baseId;
        asset.Physical.BaseType = baseType;
        asset.Physical.LinkCount = linkCount;
        asset.Physical.BaseFlags = baseFlags;

        asset.Position = position;
        asset.Forward = forward;
        asset.Up = up;
        asset.Left = left;
        asset.ViewOffset = viewOffset;
        asset.OffsetStartFrames = offsetStartFrames;
        asset.OffsetEndFrames = offsetEndFrames;
        asset.Fov = fov;
        asset.TransitionTime = transitionTime;
        asset.TransitionType = transitionType;
        asset.Physical.CameraFlags = cameraFlags;
        asset.FadeUp = fadeUp;
        asset.FadeDown = fadeDown;

        asset.Physical.ValidFlags = validFlags;
        asset.MarkerId1 = markerId1;
        asset.MarkerId2 = markerId2;

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    /// <exception cref="InvalidDataException"><paramref name="kind"/> is not a known <see cref="CameraKind"/>.</exception>
    private static CameraAsset ReadType(CameraKind kind, EndianReader reader, FormatProfile profile) => kind switch
    {
        CameraKind.Follow => FollowCameraAsset.Read(reader, profile),
        CameraKind.FollowWithOffset => FollowWithOffsetCameraAsset.Read(reader, profile),
        CameraKind.Shoulder => ShoulderCameraAsset.Read(reader, profile),
        CameraKind.Static => StaticCameraAsset.Read(reader, profile),
        CameraKind.Path => PathCameraAsset.Read(reader, profile),
        CameraKind.StaticFollow => StaticFollowCameraAsset.Read(reader, profile),
        _ => throw new InvalidDataException($"Unknown Cam Type 0x{(byte)kind:X2}."),
    };

    private static void WriteType(CameraAsset asset, EndianWriter writer, FormatProfile profile)
    {
        switch (asset)
        {
            case FollowCameraAsset c: FollowCameraAsset.Write(c, writer, profile); break;
            case ShoulderCameraAsset c: ShoulderCameraAsset.Write(c, writer, profile); break;
            case StaticCameraAsset c: StaticCameraAsset.Write(c, writer, profile); break;
            case PathCameraAsset c: PathCameraAsset.Write(c, writer, profile); break;
            case StaticFollowCameraAsset c: StaticFollowCameraAsset.Write(c, writer, profile); break;
        }
    }

    /// <exception cref="InvalidOperationException">The kind's fields run past the type-specific region.</exception>
    internal static void Write(CameraAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.Position);
        writer.Write(asset.Forward);
        writer.Write(asset.Up);
        writer.Write(asset.Left);
        if (profile.CameraHasExtendedFields)
        {
            writer.Write(asset.ViewOffset);
            writer.Write(asset.OffsetStartFrames);
            writer.Write(asset.OffsetEndFrames);
        }
        writer.Write(asset.Fov);
        writer.Write(asset.TransitionTime);
        writer.Write((int)asset.TransitionType);
        writer.Write(asset.Physical.CameraFlags);
        writer.Write(asset.FadeUp);
        writer.Write(asset.FadeDown);

        int typeSize = TypeDataSizeFor(profile);
        if (typeSize == TypeDataSize)
        {
            long typeStart = writer.Position;
            WriteType(asset, writer, profile);
            writer.EndBlock(typeStart, typeSize);
        }
        else
        {
            // a shorter one keeps only the first bytes of what every kind writes
            using var typeStream = new MemoryStream();
            using (var typeWriter = new EndianWriter(typeStream, profile.Endianness, leaveOpen: true))
                WriteType(asset, typeWriter, profile);
            typeStream.SetLength(Math.Max(typeStream.Length, typeSize));
            writer.Write(typeStream.GetBuffer().AsSpan(0, typeSize));
        }

        writer.Write(asset.Physical.ValidFlags);
        if (profile.CameraHasExtendedFields)
        {
            writer.Write(asset.MarkerId1);
            writer.Write(asset.MarkerId2);
        }
        writer.Write((byte)asset.Kind);
        writer.WriteZeros(3); // padding

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
