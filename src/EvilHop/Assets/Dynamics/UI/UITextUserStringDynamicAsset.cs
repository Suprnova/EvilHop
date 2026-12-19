using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UITextDynamicAsset"/> that shows a string the player types, one character per event.
/// </summary>
public sealed class UITextUserStringDynamicAsset() : UITextDynamicAsset(DynamicKind.UITextUserString, version: 1)
{
    /// <summary>The most characters the string can ever hold.</summary>
    /// <remarks>The game sizes the string's buffer by it, and a <c>UISetMaxChars</c> event can't raise the limit past it.</remarks>
    public byte HardMaxChars { get; set; }

    /// <summary>The most characters the player can type after the element resets.</summary>
    /// <remarks>A <c>UISetMaxChars</c> event changes the limit until the next reset.</remarks>
    public byte SoftMaxChars { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.UITextUserString"/> is known to be read with.
    /// </summary>
    internal static new IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(UITextUserStringDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        UITextDynamicAsset.Read(asset, reader, profile);
        reader.ReadByte(asset, static (o, v) => o.HardMaxChars = v);
        reader.ReadByte(asset, static (o, v) => o.SoftMaxChars = v);
        reader.SkipPadding(2); // always zero
    }

    internal static void Write(UITextUserStringDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        UITextDynamicAsset.Write(asset, writer, profile);
        writer.Write(asset.HardMaxChars);
        writer.Write(asset.SoftMaxChars);
        writer.Write((ushort)0); // padding
    }
}
