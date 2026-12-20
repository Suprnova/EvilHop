using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that draws the HUD compass.
/// </summary>
public sealed class HUDCompassSystemDynamicAsset()
    : DynamicAsset(DynamicKind.HUDCompassSystem, version: 3), Physical.IHUDCompassSystemDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Texture"/> the compass draws.</summary>
    public AssetId TextureId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHUDCompassSystemDynamicAsset Physical => this;

    private float _radius;
    float Physical.IHUDCompassSystemDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private float _centerY;
    float Physical.IHUDCompassSystemDynamicAsset.CenterY { get => _centerY; set => _centerY = value; }

    private float _centerX;
    float Physical.IHUDCompassSystemDynamicAsset.CenterX { get => _centerX; set => _centerX = value; }

    private float _maxDistance;
    float Physical.IHUDCompassSystemDynamicAsset.MaxDistance { get => _maxDistance; set => _maxDistance = value; }

    private float _minBeadSize;
    float Physical.IHUDCompassSystemDynamicAsset.MinBeadSize { get => _minBeadSize; set => _minBeadSize = value; }

    private float _maxBeadSize;
    float Physical.IHUDCompassSystemDynamicAsset.MaxBeadSize { get => _maxBeadSize; set => _maxBeadSize = value; }

    private uint _systemOpacity;
    uint Physical.IHUDCompassSystemDynamicAsset.SystemOpacity { get => _systemOpacity; set => _systemOpacity = value; }

    private uint _beadOpacity;
    uint Physical.IHUDCompassSystemDynamicAsset.BeadOpacity { get => _beadOpacity; set => _beadOpacity = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.HUDCompassSystem"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 3),
    };

    internal static void Read(HUDCompassSystemDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CenterY = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.CenterX = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextureId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MinBeadSize = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxBeadSize = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SystemOpacity = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.BeadOpacity = v);
    }

    internal static void Write(HUDCompassSystemDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.CenterY);
        writer.Write(asset.Physical.CenterX);
        writer.Write(asset.TextureId);
        writer.Write(asset.Physical.MaxDistance);
        writer.Write(asset.Physical.MinBeadSize);
        writer.Write(asset.Physical.MaxBeadSize);
        writer.Write(asset.Physical.SystemOpacity);
        writer.Write(asset.Physical.BeadOpacity);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HUDCompassSystemDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHUDCompassSystemDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>centerY</c> in the game's source.</summary>
        float CenterY { get; set; }

        /// <summary>Unknown. Named <c>centerX</c> in the game's source.</summary>
        float CenterX { get; set; }

        /// <summary>Unknown. Named <c>maxDistance</c> in the game's source.</summary>
        float MaxDistance { get; set; }

        /// <summary>Unknown. Named <c>minBeadSize</c> in the game's source.</summary>
        float MinBeadSize { get; set; }

        /// <summary>Unknown. Named <c>maxBeadSize</c> in the game's source.</summary>
        float MaxBeadSize { get; set; }

        /// <summary>Unknown. Named <c>systemOpacity</c> in the game's source.</summary>
        uint SystemOpacity { get; set; }

        /// <summary>Unknown. Named <c>beadOpacity</c> in the game's source.</summary>
        uint BeadOpacity { get; set; }
    }
}
