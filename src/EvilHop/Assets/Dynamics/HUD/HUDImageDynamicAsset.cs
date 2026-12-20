using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shows a texture on the HUD.
/// </summary>
public sealed class HUDImageDynamicAsset()
    : DynamicAsset(DynamicKind.HUDImage, version: 1), Physical.IHUDImageDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> shown.</summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDImageDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.IHUDImageDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _size;
    Vector3 Physical.IHUDImageDynamicAsset.Size { get => _size; set => _size = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDImage"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(HUDImageDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Size = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
    }

    internal static void Write(HUDImageDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Size);
        writer.Write(asset.TextureId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDImageDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDImageDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>loc</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>size</c> in the game's source.</summary>
        Vector3 Size { get; set; }
    }
}
