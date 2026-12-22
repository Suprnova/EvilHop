using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public sealed partial class SurfaceAsset
{
    internal static SurfaceAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new SurfaceAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadByte(asset, static (SurfaceAsset o, DamageKind v) => o.Damage = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.GameSticky = v);
        reader.ReadByte(asset, static (SurfaceAsset o, DamageBehavior v) => o.Physical.GameDamageFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.SurfType = v);
        reader.SkipPadding(1); // padding, always zero
        reader.ReadByte(asset, static (o, v) => o.SlideStartAngle = v);
        reader.ReadByte(asset, static (o, v) => o.SlideStopAngle = v);
        reader.ReadByte(asset, static (SurfaceAsset o, PhysicsBehavior v) => o.PhysFlags = v);
        reader.ReadSingle(asset, static (o, v) => o.Friction = v);

        using (reader.Field(nameof(asset.MaterialFx))) asset.MaterialFx = MaterialEffect.Read(reader, profile);
        using (reader.Field(nameof(asset.ColorFx))) asset.ColorFx = ColorEffect.Read(reader, profile);

        var textureAnimFlags = reader.ReadUInt32<AnimationSlot>(PhysicalPrefix + nameof(asset.Physical.TextureAnimFlags));
        var textureAnim0 = reader.Element(nameof(asset.TextureAnims), 0, profile, static (r, p) => TextureEffect.Read(r, p));
        var textureAnim1 = reader.Element(nameof(asset.TextureAnims), 1, profile, static (r, p) => TextureEffect.Read(r, p));
        textureAnim0.IsEnabled = textureAnimFlags.HasFlag(AnimationSlot.Slot0);
        textureAnim1.IsEnabled = textureAnimFlags.HasFlag(AnimationSlot.Slot1);
        asset.TextureAnims = [textureAnim0, textureAnim1];
        asset.Physical.TextureAnimFlags = textureAnimFlags;

        var uvfxFlags = reader.ReadUInt32<UVSlot>(PhysicalPrefix + nameof(asset.Physical.UvfxFlags));
        var uvfx0 = reader.Element(nameof(asset.Uvfxs), 0, profile, static (r, p) => UVEffect.Read(r, p));
        var uvfx1 = reader.Element(nameof(asset.Uvfxs), 1, profile, static (r, p) => UVEffect.Read(r, p));
        uvfx0.IsEnabled = uvfxFlags.HasFlag(UVSlot.Slot0);
        uvfx1.IsEnabled = uvfxFlags.HasFlag(UVSlot.Slot1);
        asset.Uvfxs = [uvfx0, uvfx1];
        asset.Physical.UvfxFlags = uvfxFlags;

        reader.ReadByte(asset, static (o, v) => o.Physical.StartsOn = v);
        reader.SkipPadding(3); // padding, always zero
        if (profile.Game is not GameVersion.N100F)
        {
            reader.ReadSingle(asset, static (o, v) => o.OutOfBoundsDelay = v);
            reader.ReadSingle(asset, static (o, v) => o.WallJumpScaleXZ = v);
            reader.ReadSingle(asset, static (o, v) => o.WallJumpScaleY = v);
            if (profile.SurfaceHasDamageFields)
            {
                reader.ReadSingle(asset, static (o, v) => o.DamageTimer = v);
                reader.ReadSingle(asset, static (o, v) => o.DamageBounce = v);
            }
        }
        if (profile.Game is not (GameVersion.N100F or GameVersion.BFBB))
            ReadExtendedFields(asset, reader, profile);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(SurfaceAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write((byte)asset.Damage);
        writer.Write(asset.Physical.GameSticky);
        writer.Write((byte)asset.Physical.GameDamageFlags);
        writer.Write(asset.Physical.SurfType);
        writer.Write((byte)0); // padding
        writer.Write(asset.SlideStartAngle);
        writer.Write(asset.SlideStopAngle);
        writer.Write((byte)asset.PhysFlags);
        writer.Write(asset.Friction);

        MaterialEffect.Write(asset.MaterialFx, writer, profile);
        ColorEffect.Write(asset.ColorFx, writer, profile);

        writer.Write((uint)asset.Physical.TextureAnimFlags);
        TextureEffect.Write(asset.TextureAnims[0], writer, profile);
        TextureEffect.Write(asset.TextureAnims[1], writer, profile);

        writer.Write((uint)asset.Physical.UvfxFlags);
        UVEffect.Write(asset.Uvfxs[0], writer, profile);
        UVEffect.Write(asset.Uvfxs[1], writer, profile);

        writer.Write(asset.Physical.StartsOn);
        writer.WriteZeros(3); // padding
        if (profile.Game is not GameVersion.N100F)
        {
            writer.Write(asset.OutOfBoundsDelay);
            writer.Write(asset.WallJumpScaleXZ);
            writer.Write(asset.WallJumpScaleY);
            if (profile.SurfaceHasDamageFields)
            {
                writer.Write(asset.DamageTimer);
                writer.Write(asset.DamageBounce);
            }
        }
        if (profile.Game is not (GameVersion.N100F or GameVersion.BFBB))
            WriteExtendedFields(asset, writer, profile);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    private static void ReadExtendedFields(SurfaceAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ImpactSound = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.DashImpactType = v);
        reader.SkipPadding(3); // padding, always zero
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashImpactThrowBack = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashSprayMagnitude = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashCoolRate = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashCoolAmount = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashPass = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashRampMaxDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashRampMinDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashRampKeySpeed = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DashRampHeight = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.DashRampTarget = v);
        reader.ReadInt32(asset, static (o, v) => o.DamageAmount = v);
        reader.ReadInt32(asset, static (o, v) => o.DamageSource = v);
        using (reader.Field(nameof(asset.OffSurfaceFootsteps))) asset.OffSurfaceFootsteps = FootstepEffect.Read(reader, profile);
        using (reader.Field(nameof(asset.OnSurfaceFootsteps))) asset.OnSurfaceFootsteps = FootstepEffect.Read(reader, profile);
        asset.Physical.HitDecals = [.. Enumerable.Range(0, 3).Select(i => reader.Element(PhysicalPrefix + nameof(asset.Physical.HitDecals), i, profile, static (r, p) => HitDecal.Read(r, p)))];
        reader.ReadSingle(asset, static (o, v) => o.OffSurfaceTime = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Swimmable = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.DashFall = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.NeedButtonPress = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.DashAttach = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FootstepDecals = v);
        reader.SkipPadding(4); // padding, always zero
        reader.ReadByte(asset, static (o, v) => o.Physical.DrivingSurfaceType = v);
        reader.SkipPadding(2); // padding, always zero
    }

    private static void WriteExtendedFields(SurfaceAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.Physical.ImpactSound);
        writer.Write(asset.Physical.DashImpactType);
        writer.WriteZeros(3); // padding
        writer.Write(asset.Physical.DashImpactThrowBack);
        writer.Write(asset.Physical.DashSprayMagnitude);
        writer.Write(asset.Physical.DashCoolRate);
        writer.Write(asset.Physical.DashCoolAmount);
        writer.Write(asset.Physical.DashPass);
        writer.Write(asset.Physical.DashRampMaxDistance);
        writer.Write(asset.Physical.DashRampMinDistance);
        writer.Write(asset.Physical.DashRampKeySpeed);
        writer.Write(asset.Physical.DashRampHeight);
        writer.Write(asset.Physical.DashRampTarget);
        writer.Write(asset.DamageAmount);
        writer.Write(asset.DamageSource);
        FootstepEffect.Write(asset.OffSurfaceFootsteps, writer, profile);
        FootstepEffect.Write(asset.OnSurfaceFootsteps, writer, profile);
        foreach (var decal in asset.Physical.HitDecals)
            HitDecal.Write(decal, writer, profile);
        writer.Write(asset.OffSurfaceTime);
        writer.Write(asset.Physical.Swimmable);
        writer.Write(asset.Physical.DashFall);
        writer.Write(asset.Physical.NeedButtonPress);
        writer.Write(asset.Physical.DashAttach);
        writer.Write(asset.Physical.FootstepDecals);
        writer.WriteZeros(4); // padding
        writer.Write(asset.Physical.DrivingSurfaceType);
        writer.WriteZeros(2); // padding
    }
}
