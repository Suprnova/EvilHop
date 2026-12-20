using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes an object a point the player can grapple to.
/// </summary>
public sealed class GrappleDynamicAsset()
    : DynamicAsset(DynamicKind.Grapple, version: 1), Physical.IGrappleDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the object grappled to, such as a <see cref="AssetType.Platform"/>,
    /// <see cref="AssetType.SimpleObject"/>, <see cref="AssetType.Group"/> or <see cref="AssetType.Marker"/>.
    /// </summary>
    public AssetId ObjectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IGrappleDynamicAsset Physical => this;

    private Vector3 _offset;
    Vector3 Physical.IGrappleDynamicAsset.Offset { get => _offset; set => _offset = value; }

    private uint _grappleFlags;
    uint Physical.IGrappleDynamicAsset.GrappleFlags { get => _grappleFlags; set => _grappleFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Grapple"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(GrappleDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ObjectId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.GrappleFlags = v);
    }

    internal static void Write(GrappleDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.ObjectId);
        writer.Write(asset.Physical.Offset);
        writer.Write(asset.Physical.GrappleFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="GrappleDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IGrappleDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>offset</c> in the game's source.</summary>
        Vector3 Offset { get; set; }

        /// <summary>Unknown. Named <c>grapFlags</c> in the game's source.</summary>
        uint GrappleFlags { get; set; }
    }
}
