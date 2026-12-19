using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="UIDynamicAsset"/> that shows a model.
/// </summary>
public sealed class UIModelDynamicAsset()
    : UIDynamicAsset(DynamicKind.UIModel, version: 2), IHasModel, IHasAnimList, Physical.IUIModelDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IUIModelDynamicAsset Physical => this;

    private AssetId _modelId;
    AssetId Physical.IUIModelDynamicAsset.ModelId { get => _modelId; set => _modelId = value; }

    private AssetId _animListId;
    AssetId Physical.IUIModelDynamicAsset.AnimListId { get => _animListId; set => _animListId = value; }

    private AssetId _surfaceId;
    AssetId Physical.IUIModelDynamicAsset.SurfaceId { get => _surfaceId; set => _surfaceId = value; }

    AssetId IHasModel.ModelId { get => Physical.ModelId; set => Physical.ModelId = value; }

    AssetId IHasAnimList.AnimListId { get => Physical.AnimListId; set => Physical.AnimListId = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.UIModel"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
        (GameVersion.ROTU, 2),
    };

    internal static void Read(UIModelDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadUI(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ModelId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.AnimListId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.SurfaceId = v);
    }

    internal static void Write(UIModelDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteUI(asset, writer, profile);
        writer.Write(asset.Physical.ModelId);
        writer.Write(asset.Physical.AnimListId);
        writer.Write(asset.Physical.SurfaceId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="UIModelDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IUIModelDynamicAsset : IUIDynamicAsset
    {
        /// <summary>The <see cref="AssetId"/> of the element's <see cref="AssetType.Model"/>.</summary>
        AssetId ModelId { get; set; }

        /// <summary>The <see cref="AssetId"/> of the element's <see cref="AssetType.AnimationList"/>, if any.</summary>
        AssetId AnimListId { get; set; }

        /// <summary>Unknown. Named <c>surface</c> in the game's source.</summary>
        AssetId SurfaceId { get; set; }
    }
}
