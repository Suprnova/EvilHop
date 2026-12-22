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

        reader.ReadByte(asset, static (ParticleEmitterAsset o, Behavior v) => o.Flags = v);
        reader.ReadByte(asset, static (ParticleEmitterAsset o, ShapeKind v) => o.Kind = v);

        if (profile.Game is GameVersion.N100F)
        {
            reader.ReadByte(asset, static (o, v) => o.InlineProperties.Count = v);
            reader.ReadByte(asset, static (o, v) => o.InlineProperties.CountVariation = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.Interval = v);
        }
        else
        {
            reader.SkipPadding(2); // pad, always zero
            reader.ReadAssetId(asset, static (o, v) => o.PropId = v);
        }

        using (reader.Field(nameof(asset.Shape))) asset.Shape = ParticleEmitterShape.Read(reader, profile, asset.Kind);
        reader.ReadAssetId(asset, static (o, v) => o.AttachToId = v);

        if (profile.Game is GameVersion.N100F)
        {
            reader.ReadAssetId(asset, static (o, v) => o.InlineProperties.ParSysId = v);
            reader.ReadVector3(asset, static (o, v) => o.Position = v);
            reader.ReadVector3(asset, static (o, v) => o.Velocity = v);
            reader.ReadSingle(asset, static (o, v) => o.VelocityAngleVariation = v);
            reader.ReadRgba32(asset, static (o, v) => o.InlineProperties.ColorBirth = v);
            reader.ReadRgba32(asset, static (o, v) => o.InlineProperties.ColorDeath = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.SizeBirth = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.SizeBirthVariation = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.SizeDeath = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.Life = v);
            reader.ReadSingle(asset, static (o, v) => o.InlineProperties.LifeVariation = v);
            reader.SkipPadding(2); // pad_emit, always zero
            reader.ReadByte(asset, static (o, v) => o.CullMode = v);
            reader.SkipPadding(1); // alignment padding, always zero
            reader.ReadSingle(asset, static (o, v) => o.CullDistanceSquared = v);
            reader.ReadByte(asset, static (o, v) => o.InlineProperties.MaxEmit = v);
            reader.SkipPadding(3); // trailing alignment padding, always zero
        }
        else
        {
            reader.ReadVector3(asset, static (o, v) => o.Position = v);
            reader.ReadVector3(asset, static (o, v) => o.Velocity = v);
            reader.ReadSingle(asset, static (o, v) => o.VelocityAngleVariation = v);
            reader.ReadUInt32(asset, static (o, v) => o.CullMode = v);
            reader.ReadSingle(asset, static (o, v) => o.CullDistanceSquared = v);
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
            writer.WriteZeros(2); // pad_emit
            writer.Write((byte)asset.CullMode);
            writer.Write((byte)0); // alignment padding
            writer.Write(asset.CullDistanceSquared);
            writer.Write(asset.InlineProperties.MaxEmit);
            writer.WriteZeros(3); // trailing alignment padding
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
