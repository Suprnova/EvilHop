using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class ParticleEmitterAsset
{
    internal static ParticleEmitterAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new ParticleEmitterAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadByte(v => asset.Flags = (Behavior)v);
        reader.ReadByte(v => asset.Kind = (ShapeKind)v);

        if (profile.Game is GameVersion.N100F)
        {
            reader.ReadByte(v => asset.InlineProperties.Count = v);
            reader.ReadByte(v => asset.InlineProperties.CountVariation = v);
            reader.ReadSingle(v => asset.InlineProperties.Interval = v);
        }
        else
        {
            reader.SkipPadding(2); // pad, always zero
            reader.ReadAssetId(v => asset.PropId = v);
        }

        using (reader.Field(nameof(asset.Shape))) asset.Shape = ParticleEmitterShape.Read(reader, profile, asset.Kind);
        reader.ReadAssetId(v => asset.AttachToId = v);

        if (profile.Game is GameVersion.N100F)
        {
            reader.ReadAssetId(v => asset.InlineProperties.ParSysId = v);
            reader.ReadVector3(v => asset.Position = v);
            reader.ReadVector3(v => asset.Velocity = v);
            reader.ReadSingle(v => asset.VelocityAngleVariation = v);
            reader.ReadRgba32(v => asset.InlineProperties.ColorBirth = v);
            reader.ReadRgba32(v => asset.InlineProperties.ColorDeath = v);
            reader.ReadSingle(v => asset.InlineProperties.SizeBirth = v);
            reader.ReadSingle(v => asset.InlineProperties.SizeBirthVariation = v);
            reader.ReadSingle(v => asset.InlineProperties.SizeDeath = v);
            reader.ReadSingle(v => asset.InlineProperties.Life = v);
            reader.ReadSingle(v => asset.InlineProperties.LifeVariation = v);
            reader.SkipPadding(2); // pad_emit, always zero
            reader.ReadByte(v => asset.CullMode = v);
            reader.SkipPadding(1); // alignment padding, always zero
            reader.ReadSingle(v => asset.CullDistanceSquared = v);
            reader.ReadByte(v => asset.InlineProperties.MaxEmit = v);
            reader.SkipPadding(3); // trailing alignment padding, always zero
        }
        else
        {
            reader.ReadVector3(v => asset.Position = v);
            reader.ReadVector3(v => asset.Velocity = v);
            reader.ReadSingle(v => asset.VelocityAngleVariation = v);
            reader.ReadUInt32(v => asset.CullMode = v);
            reader.ReadSingle(v => asset.CullDistanceSquared = v);
        }

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(ParticleEmitterAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write((byte)asset.Flags);
        writer.Write((byte)asset.Kind);

        if (profile.Game is GameVersion.N100F)
        {
            writer.Write(asset.InlineProperties.Count);
            writer.Write(asset.InlineProperties.CountVariation);
            writer.Write(asset.InlineProperties.Interval);
        }
        else
        {
            writer.Write((short)0); // pad
            writer.Write(asset.PropId);
        }

        ParticleEmitterShape.Write(asset.Shape, writer, profile);
        writer.Write(asset.AttachToId);

        if (profile.Game is GameVersion.N100F)
        {
            writer.Write(asset.InlineProperties.ParSysId);
            writer.Write(asset.Position);
            writer.Write(asset.Velocity);
            writer.Write(asset.VelocityAngleVariation);
            writer.WriteRgba32(asset.InlineProperties.ColorBirth);
            writer.WriteRgba32(asset.InlineProperties.ColorDeath);
            writer.Write(asset.InlineProperties.SizeBirth);
            writer.Write(asset.InlineProperties.SizeBirthVariation);
            writer.Write(asset.InlineProperties.SizeDeath);
            writer.Write(asset.InlineProperties.Life);
            writer.Write(asset.InlineProperties.LifeVariation);
            writer.Write(new byte[2]); // pad_emit
            writer.Write((byte)asset.CullMode);
            writer.Write((byte)0); // alignment padding
            writer.Write(asset.CullDistanceSquared);
            writer.Write(asset.InlineProperties.MaxEmit);
            writer.Write(new byte[3]); // trailing alignment padding
        }
        else
        {
            writer.Write(asset.Position);
            writer.Write(asset.Velocity);
            writer.Write(asset.VelocityAngleVariation);
            writer.Write(asset.CullMode);
            writer.Write(asset.CullDistanceSquared);
        }

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
