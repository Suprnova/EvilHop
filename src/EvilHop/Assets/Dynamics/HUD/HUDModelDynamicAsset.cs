using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shows a model on the HUD.
/// </summary>
public sealed class HUDModelDynamicAsset() : HUDDynamicAsset(DynamicKind.HUDModel, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Model"/> shown.</summary>
    public AssetId ModelId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDModel"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 1),
    };

    internal static void Read(HUDModelDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadHUD(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.ModelId = v);
    }

    internal static void Write(HUDModelDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteHUD(asset, writer, profile);
        writer.Write(asset.ModelId);
    }
}
