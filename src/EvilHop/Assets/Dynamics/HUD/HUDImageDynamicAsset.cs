using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shows a texture on the HUD.
/// </summary>
public sealed class HUDImageDynamicAsset() : HUDDynamicAsset(DynamicKind.HUDImage, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> shown.</summary>
    public AssetId TextureId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDImage"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(HUDImageDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadHUD(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
    }

    internal static void Write(HUDImageDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteHUD(asset, writer, profile);
        writer.Write(asset.TextureId);
    }
}
