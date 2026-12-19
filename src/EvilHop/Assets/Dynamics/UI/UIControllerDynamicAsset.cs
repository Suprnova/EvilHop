using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UIDynamicAsset"/> that draws nothing, with no fields beyond those every UI element has.
/// </summary>
public sealed class UIControllerDynamicAsset() : UIDynamicAsset(DynamicKind.UIController, version: 0)
{
    /// <summary>
    /// The layouts <see cref="DynamicKind.UIController"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 0),
        (GameVersion.Incredibles, 0),
        (GameVersion.ROTU, 0),
        (GameVersion.Ratatouille, 0),
    };

    internal static void Read(UIControllerDynamicAsset asset, EndianReader reader, FormatProfile profile) =>
        ReadUI(asset, reader, profile);

    internal static void Write(UIControllerDynamicAsset asset, EndianWriter writer, FormatProfile profile) =>
        WriteUI(asset, writer, profile);
}
