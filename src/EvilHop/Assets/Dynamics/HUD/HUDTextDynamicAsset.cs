using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that shows text on the HUD, laid out by a text box.
/// </summary>
public sealed class HUDTextDynamicAsset() : HUDDynamicAsset(DynamicKind.HUDText, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="TextBoxDynamicAsset"/> that lays the text out.</summary>
    public AssetId TextBoxId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Text"/> shown, if any.</summary>
    public AssetId TextId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDText"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(HUDTextDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadHUD(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.TextBoxId = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextId = v);
    }

    internal static void Write(HUDTextDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteHUD(asset, writer, profile);
        writer.Write(asset.TextBoxId);
        writer.Write(asset.TextId);
    }
}
