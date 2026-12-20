using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that pairs a <see cref="AssetType.JSP"/> with a <see cref="AssetType.Group"/>.
/// </summary>
public sealed class JSPExtraDataDynamicAsset() : DynamicAsset(DynamicKind.JSPExtraData, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.JSP"/>.</summary>
    public AssetId JSPId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Group"/>.</summary>
    public AssetId GroupId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.JSPExtraData"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(JSPExtraDataDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.JSPId = v);
        reader.ReadAssetId(asset, static (o, v) => o.GroupId = v);
    }

    internal static void Write(JSPExtraDataDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.JSPId);
        writer.Write(asset.GroupId);
    }
}
