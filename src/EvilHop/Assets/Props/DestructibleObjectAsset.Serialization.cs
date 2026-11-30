using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class DestructibleObjectAsset
{
    internal static DestructibleObjectAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new DestructibleObjectAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        reader.ReadSingle(v => asset.AnimationSpeed = v);
        reader.ReadUInt32(v => asset.InitialAnimationState = v);
        reader.ReadUInt32(v => asset.Health = v);
        reader.ReadAssetId(v => asset.SpawnItemId = v);
        reader.ReadUInt32(v => asset.HitFlags = (DamageSource)v);
        reader.ReadByte(v => asset.CollisionType = v);
        reader.ReadByte(v => asset.FxType = (Effect)v);
        reader.SkipPadding(2); // padding, always zero
        reader.ReadSingle(v => asset.BlastRadius = v);
        reader.ReadSingle(v => asset.BlastStrength = v);

        if (profile.Game is GameVersion.BFBB)
        {
            reader.ReadAssetId(v => asset.DestroyShrapnelId = v);
            reader.ReadAssetId(v => asset.HitShrapnelId = v);
            reader.ReadAssetId(v => asset.DestroySfxId = v);

            if (profile.DestructibleObjectHasSwapEffects)
            {
                reader.ReadAssetId(v => asset.HitSfxId = v);
                reader.ReadAssetId(v => asset.HitModelId = v);
                reader.ReadAssetId(v => asset.DestroyModelId = v);
            }
        }

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(DestructibleObjectAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        writer.Write(asset.AnimationSpeed);
        writer.Write(asset.InitialAnimationState);
        writer.Write(asset.Health);
        writer.Write(asset.SpawnItemId);
        writer.Write((uint)asset.HitFlags);
        writer.Write(asset.CollisionType);
        writer.Write((byte)asset.FxType);
        writer.Write((short)0); // padding
        writer.Write(asset.BlastRadius);
        writer.Write(asset.BlastStrength);

        if (profile.Game is GameVersion.BFBB)
        {
            writer.Write(asset.DestroyShrapnelId);
            writer.Write(asset.HitShrapnelId);
            writer.Write(asset.DestroySfxId);

            if (profile.DestructibleObjectHasSwapEffects)
            {
                writer.Write(asset.HitSfxId);
                writer.Write(asset.HitModelId);
                writer.Write(asset.DestroyModelId);
            }
        }

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
