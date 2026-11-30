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

        reader.ReadSingle(v => asset.Gravity = v);
        reader.ReadSingle(v => asset.Mass = v);
        reader.ReadSingle(v => asset.Bounce = v);
        reader.ReadSingle(v => asset.Friction = v);
        if (profile.Game is GameVersion.BFBB) reader.ReadSingle(v => asset.StaticFriction = v);
        reader.ReadSingle(v => asset.MaxVelocity = v);
        reader.ReadSingle(v => asset.MaxAngularVelocity = v);
        reader.ReadSingle(v => asset.Stickiness = v);
        reader.ReadSingle(v => asset.BounceDamping = v);
        reader.ReadUInt32(v => asset.Flags = (Behavior)v);
        reader.ReadSingle(v => asset.KillTimer = v);
        reader.ReadUInt32(v => asset.Hitpoints = v);
        reader.ReadAssetId(v => asset.BounceSoundId = v);
        if (profile.Game is GameVersion.BFBB) reader.ReadSingle(v => asset.Volume = v);
        reader.ReadSingle(v => asset.MinSoundVelocity = v);
        if (profile.BoulderHasSoundFalloff) reader.ReadSingle(v => asset.MaxSoundVelocity = v);

        if (profile.Game is GameVersion.BFBB)
        {
            if (profile.BoulderHasSoundFalloff)
            {
                reader.ReadSingle(v => asset.InnerRadius = v);
                reader.ReadSingle(v => asset.OuterRadius = v);
            }
        }
        else
        {
            reader.ReadSingle(v => asset.SoundRadius = v);
            reader.SkipPadding(3); // padding, always zero
            reader.ReadByte(v => asset.BoneIndex = v);
            if (profile.Game is GameVersion.ROTU) reader.ReadSingle(v => asset.InitialNonCollideTime = v);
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
