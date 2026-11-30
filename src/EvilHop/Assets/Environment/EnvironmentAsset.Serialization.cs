using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

public sealed partial class EnvironmentAsset
{
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "WithEndianness returns a thin, non-owning wrapper over this reader's own stream.")]
    internal static EnvironmentAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new EnvironmentAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadAssetId(v => asset.BspId = v);
        reader.ReadAssetId(v => asset.StartCameraId = v);

        if (profile.EnvironmentHasExtendedFields)
        {
            reader.ReadUInt32(v => asset.Climate = (Weather)v);
            reader.ReadSingle(v => asset.ClimateStrengthMin = v);
            reader.ReadSingle(v => asset.ClimateStrengthMax = v);
            reader.ReadAssetId(v => asset.BspLightKitId = v);
            reader.ReadAssetId(v => asset.ObjectLightKitId = v);
            reader.ReadUInt32(v => asset.Physical.EnvironmentFlags = v);
            reader.ReadAssetId(v => asset.BspCollisionId = v);
            reader.ReadAssetId(v => asset.BspFxId = v);
            reader.ReadAssetId(v => asset.BspCameraId = v);
            reader.ReadAssetId(v => asset.BspMapperId = v);
            reader.ReadAssetId(v => asset.BspMapperCollisionId = v);
            reader.ReadAssetId(v => asset.BspMapperFxId = v);
        }

        if (profile.Game is not GameVersion.N100F)
            reader.WithEndianness(Endianness.Little).ReadSingle(v => asset.Physical.LoldHeight = v);

        if (profile.Game is GameVersion.TSSM or GameVersion.Incredibles or GameVersion.ROTU or GameVersion.Ratatouille)
        {
            reader.ReadVector3(v => asset.MinBounds = v);
            reader.ReadVector3(v => asset.MaxBounds = v);
        }

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(EnvironmentAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.BspId);
        writer.Write(asset.StartCameraId);

        if (profile.EnvironmentHasExtendedFields)
        {
            writer.Write((uint)asset.Climate);
            writer.Write(asset.ClimateStrengthMin);
            writer.Write(asset.ClimateStrengthMax);
            writer.Write(asset.BspLightKitId);
            writer.Write(asset.ObjectLightKitId);
            writer.Write(asset.Physical.EnvironmentFlags);
            writer.Write(asset.BspCollisionId);
            writer.Write(asset.BspFxId);
            writer.Write(asset.BspCameraId);
            writer.Write(asset.BspMapperId);
            writer.Write(asset.BspMapperCollisionId);
            writer.Write(asset.BspMapperFxId);
        }

        if (profile.Game is not GameVersion.N100F)
        {
            Span<byte> loldHeight = stackalloc byte[4];
            BinaryPrimitives.WriteSingleLittleEndian(loldHeight, asset.Physical.LoldHeight);
            writer.Write(loldHeight);
        }

        if (profile.Game is GameVersion.TSSM or GameVersion.Incredibles or GameVersion.ROTU or GameVersion.Ratatouille)
        {
            writer.Write(asset.MinBounds);
            writer.Write(asset.MaxBounds);
        }

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
