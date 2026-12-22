using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A dynamic light source, optionally following <see cref="AttachedEntityId"/>'s position each frame.
/// </summary>
/// <remarks>
/// <seealso href="https://heavyironmodding.org/wiki/LITE">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class LightAsset() : BaseAsset(AssetType.Light, baseType: 0x25)
{
    /// <summary>This light's type.</summary>
    public Shape Kind { get; set; }

    /// <summary>Which flickering, strobing, dimming, or color-cycling effect this light plays.</summary>
    public Pattern Effect { get; set; }

    /// <summary>Whether this light is turned on, and whether it affects level geometry.</summary>
    public Behavior Flags { get; set; }

    /// <summary>This light's color.</summary>
    public Rgba Color { get; set; }

    /// <summary>This light's rotation.</summary>
    public Vector3 Direction { get; set; }

    /// <summary>The cone angle of a <see cref="Shape.Spot"/> light.</summary>
    public float ConeAngle { get; set; }

    /// <summary>This light's position, ignored while attached to <see cref="AttachedEntityId"/>.</summary>
    public Vector3 Position { get; set; }

    /// <summary>How far this light reaches.</summary>
    public float Radius { get; set; }

    /// <summary>
    /// An optional entity this light follows, moved to its position plus one Y unit every frame
    /// instead of staying at <see cref="Position"/>.
    /// </summary>
    public AssetId AttachedEntityId { get; set; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.Light"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.N100F,
    };

    internal static LightAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new LightAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadByte(asset, static (LightAsset o, Shape v) => o.Kind = v);
        reader.ReadByte(asset, static (LightAsset o, Pattern v) => o.Effect = v);
        reader.SkipPadding(2); // padding, always zero
        reader.ReadUInt32(asset, static (LightAsset o, Behavior v) => o.Flags = v);
        reader.ReadRgba(asset, static (o, v) => o.Color = v);
        reader.ReadVector3(asset, static (o, v) => o.Direction = v);
        reader.ReadSingle(asset, static (o, v) => o.ConeAngle = v);
        reader.ReadVector3(asset, static (o, v) => o.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Radius = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttachedEntityId = v);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(LightAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write((byte)asset.Kind);
        writer.Write((byte)asset.Effect);
        writer.Write((short)0); // padding
        writer.Write((uint)asset.Flags);
        writer.Write(asset.Color);
        writer.Write(asset.Direction);
        writer.Write(asset.ConeAngle);
        writer.Write(asset.Position);
        writer.Write(asset.Radius);
        writer.Write(asset.AttachedEntityId);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>A <see cref="LightAsset"/>'s type.</summary>
    public enum Shape : byte
    {
        /// <summary>A light radiating from <see cref="Position"/> in every direction, out to <see cref="Radius"/>.</summary>
        Point = 0,

        /// <summary>
        /// A light radiating from <see cref="Position"/> in a cone along
        /// <see cref="Direction"/>, out to <see cref="Radius"/> and
        /// <see cref="ConeAngle"/>.
        /// </summary>
        Spot = 1,

        /// <summary>Functionally identical to <see cref="Point"/>.</summary>
        Point2 = 2,

        /// <summary>Functionally identical to <see cref="Point"/>.</summary>
        Point3 = 3,
    }

    /// <summary>Which flickering, strobing, dimming, or color-cycling effect a <see cref="LightAsset"/> plays.</summary>
    public enum Pattern : byte
    {
        /// <summary>No effect.</summary>
        None = 0,

        /// <summary>Flickers slowly.</summary>
        FlickerSlow = 2,

        /// <summary>Flickers.</summary>
        Flicker = 3,

        /// <summary>Flickers erratically.</summary>
        FlickerErratic = 4,

        /// <summary>Strobes slowly.</summary>
        StrobeSlow = 5,

        /// <summary>Strobes.</summary>
        Strobe = 6,

        /// <summary>Strobes fast.</summary>
        StrobeFast = 7,

        /// <summary>Dims slowly.</summary>
        DimSlow = 8,

        /// <summary>Dims.</summary>
        Dim = 9,

        /// <summary>Dims fast.</summary>
        DimFast = 10,

        /// <summary>Dims to half brightness slowly.</summary>
        HalfDimSlow = 11,

        /// <summary>Dims to half brightness.</summary>
        HalfDim = 12,

        /// <summary>Dims to half brightness fast.</summary>
        HalfDimFast = 13,

        /// <summary>Cycles through random colors slowly.</summary>
        RandomColSlow = 14,

        /// <summary>Cycles through random colors.</summary>
        RandomCol = 15,

        /// <summary>Cycles through random colors fast.</summary>
        RandomColFast = 16,

        /// <summary>Flickers with the warm, uneven glow of a cauldron fire.</summary>
        Cauldron = 17,
    }

    /// <summary>
    /// Flags toggling light state and scene interaction behavior for a <see cref="LightAsset"/>.
    /// </summary>
    [Flags]
    public enum Behavior : uint
    {
        /// <summary>The light is turned off.</summary>
        None = 0,

        /// <summary>The light affects level geometry, not just entities.</summary>
        Environment = 1 << 3,

        /// <summary>The light is turned on.</summary>
        On = 1 << 5,
    }
}
