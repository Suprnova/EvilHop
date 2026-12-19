using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that holds a conversation's sounds.
/// </summary>
public sealed class AudioConversationDynamicAsset() : DynamicAsset(DynamicKind.AudioConversation, version: 1)
{
    /// <summary>The <see cref="AssetId"/> of the conversation's <see cref="AssetType.SoundGroup"/>.</summary>
    public AssetId SoundGroupId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.AudioConversation"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(AudioConversationDynamicAsset asset, EndianReader reader, FormatProfile _) =>
        reader.ReadAssetId(asset, static (o, v) => o.SoundGroupId = v);

    internal static void Write(AudioConversationDynamicAsset asset, EndianWriter writer, FormatProfile _) =>
        writer.Write(asset.SoundGroupId);
}
