using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes an object a pole the player can swing on.
/// </summary>
public sealed class ContextObjectPoleSwingDynamicAsset()
    : DynamicAsset(DynamicKind.ContextObjectPoleSwing, version: 1), Physical.IContextObjectPoleSwingDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the object that is the pole, such as a <see cref="AssetType.SimpleObject"/>.</summary>
    public AssetId PoleId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IContextObjectPoleSwingDynamicAsset Physical => this;

    private float _length;
    float Physical.IContextObjectPoleSwingDynamicAsset.Length { get => _length; set => _length = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.ContextObjectPoleSwing"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(ContextObjectPoleSwingDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.PoleId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Length = v);
    }

    internal static void Write(ContextObjectPoleSwingDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.PoleId);
        writer.Write(asset.Physical.Length);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="ContextObjectPoleSwingDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IContextObjectPoleSwingDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>length</c> in the game's source.</summary>
        float Length { get; set; }
    }
}
