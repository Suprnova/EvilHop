using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that holds a reference to another asset, which events can change.
/// </summary>
public sealed class LogicReferenceDynamicAsset() : DynamicAsset(DynamicKind.LogicReference, version: 1)
{
    /// <summary>
    /// The <see cref="AssetId"/> the reference starts with, usually a dynamic or a <see cref="AssetType.Group"/>, if
    /// any.
    /// </summary>
    public AssetId InitialId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.LogicReference"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(LogicReferenceDynamicAsset asset, EndianReader reader, FormatProfile _) =>
        reader.ReadAssetId(asset, static (o, v) => o.InitialId = v);

    internal static void Write(LogicReferenceDynamicAsset asset, EndianWriter writer, FormatProfile _) =>
        writer.Write(asset.InitialId);
}
