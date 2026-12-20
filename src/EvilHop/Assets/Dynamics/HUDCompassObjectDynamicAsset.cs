using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that marks an object on the HUD compass.
/// </summary>
public sealed class HUDCompassObjectDynamicAsset()
    : DynamicAsset(DynamicKind.HUDCompassObject, version: 1), Physical.IHUDCompassObjectDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the object the compass points to, such as a <see cref="AssetType.Trigger"/>.</summary>
    public AssetId ObjectId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> the compass draws for the object.</summary>
    public AssetId TextureId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the compass system dynamic the object shows on.</summary>
    public AssetId CompassSystemId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDCompassObjectDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.IHUDCompassObjectDynamicAsset.Location { get => _location; set => _location = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDCompassObject"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(HUDCompassObjectDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ObjectId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.ReadAssetId(asset, static (o, v) => o.CompassSystemId = v);
    }

    internal static void Write(HUDCompassObjectDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.ObjectId);
        writer.Write(asset.Physical.Location);
        writer.Write(asset.TextureId);
        writer.Write(asset.CompassSystemId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDCompassObjectDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDCompassObjectDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>location</c> in the game's source.</summary>
        Vector3 Location { get; set; }
    }
}
