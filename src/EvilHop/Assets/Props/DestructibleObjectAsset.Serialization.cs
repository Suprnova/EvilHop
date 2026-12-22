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

        reader.ReadSingle(asset, static (o, v) => o.AnimationSpeed = v);
        reader.ReadUInt32(asset, static (o, v) => o.InitialAnimationState = v);
        reader.ReadUInt32(asset, static (o, v) => o.Health = v);
        reader.ReadAssetId(asset, static (o, v) => o.SpawnItemId = v);
        reader.ReadUInt32(asset, static (DestructibleObjectAsset o, DamageSource v) => o.HitFlags = v);
        reader.ReadByte(asset, static (o, v) => o.CollisionType = v);
        reader.ReadByte(asset, static (DestructibleObjectAsset o, Effect v) => o.FxType = v);
        reader.SkipPadding(2); // padding, always zero
        reader.ReadSingle(asset, static (o, v) => o.BlastRadius = v);
        reader.ReadSingle(asset, static (o, v) => o.BlastStrength = v);

        if (profile.Game is GameVersion.BFBB)
        {
            reader.ReadAssetId(asset, static (o, v) => o.DestroyShrapnelId = v);
            reader.ReadAssetId(asset, static (o, v) => o.HitShrapnelId = v);
            reader.ReadAssetId(asset, static (o, v) => o.DestroySfxId = v);

            if (profile.DestructibleObjectHasSwapEffects)
            {
                reader.ReadAssetId(asset, static (o, v) => o.HitSfxId = v);
                reader.ReadAssetId(asset, static (o, v) => o.HitModelId = v);
                reader.ReadAssetId(asset, static (o, v) => o.DestroyModelId = v);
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
