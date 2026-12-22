using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class BoulderAsset
{
    internal static BoulderAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new BoulderAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        reader.ReadSingle(asset, static (o, v) => o.Gravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Mass = v);
        reader.ReadSingle(asset, static (o, v) => o.Bounce = v);
        reader.ReadSingle(asset, static (o, v) => o.Friction = v);
        if (profile.Game is GameVersion.BFBB) reader.ReadSingle(asset, static (o, v) => o.StaticFriction = v);
        reader.ReadSingle(asset, static (o, v) => o.MaxVelocity = v);
        reader.ReadSingle(asset, static (o, v) => o.MaxAngularVelocity = v);
        reader.ReadSingle(asset, static (o, v) => o.Stickiness = v);
        reader.ReadSingle(asset, static (o, v) => o.BounceDamping = v);
        reader.ReadUInt32(asset, static (BoulderAsset o, Behavior v) => o.Flags = v);
        reader.ReadSingle(asset, static (o, v) => o.KillTimer = v);
        reader.ReadUInt32(asset, static (o, v) => o.Hitpoints = v);
        reader.ReadAssetId(asset, static (o, v) => o.BounceSoundId = v);
        if (profile.Game is GameVersion.BFBB) reader.ReadSingle(asset, static (o, v) => o.Volume = v);
        reader.ReadSingle(asset, static (o, v) => o.MinSoundVelocity = v);
        if (profile.BoulderHasSoundFalloff) reader.ReadSingle(asset, static (o, v) => o.MaxSoundVelocity = v);

        if (profile.Game is GameVersion.BFBB)
        {
            if (profile.BoulderHasSoundFalloff)
            {
                reader.ReadSingle(asset, static (o, v) => o.InnerRadius = v);
                reader.ReadSingle(asset, static (o, v) => o.OuterRadius = v);
            }
        }
        else
        {
            reader.ReadSingle(asset, static (o, v) => o.SoundRadius = v);
            reader.SkipPadding(3); // padding, always zero
            reader.ReadByte(asset, static (o, v) => o.BoneIndex = v);
            if (profile.Game is GameVersion.ROTU) reader.ReadSingle(asset, static (o, v) => o.InitialNonCollideTime = v);
        }

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(BoulderAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        writer.Write(asset.Gravity);
        writer.Write(asset.Mass);
        writer.Write(asset.Bounce);
        writer.Write(asset.Friction);
        if (profile.Game is GameVersion.BFBB) writer.Write(asset.StaticFriction);
        writer.Write(asset.MaxVelocity);
        writer.Write(asset.MaxAngularVelocity);
        writer.Write(asset.Stickiness);
        writer.Write(asset.BounceDamping);
        writer.Write((uint)asset.Flags);
        writer.Write(asset.KillTimer);
        writer.Write(asset.Hitpoints);
        writer.Write(asset.BounceSoundId);
        if (profile.Game is GameVersion.BFBB) writer.Write(asset.Volume);
        writer.Write(asset.MinSoundVelocity);
        if (profile.BoulderHasSoundFalloff) writer.Write(asset.MaxSoundVelocity);

        if (profile.Game is GameVersion.BFBB)
        {
            if (profile.BoulderHasSoundFalloff)
            {
                writer.Write(asset.InnerRadius);
                writer.Write(asset.OuterRadius);
            }
        }
        else
        {
            writer.Write(asset.SoundRadius);
            writer.Write((byte)0); // pad0
            writer.Write((byte)0); // pad1
            writer.Write((byte)0); // pad2
            writer.Write(asset.BoneIndex);
            if (profile.Game is GameVersion.ROTU) writer.Write(asset.InitialNonCollideTime);
        }

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
