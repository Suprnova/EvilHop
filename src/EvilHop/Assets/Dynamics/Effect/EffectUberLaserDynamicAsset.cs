using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that fires a laser from one marker to another.
/// </summary>
public sealed class EffectUberLaserDynamicAsset()
    : DynamicAsset(DynamicKind.EffectUberLaser, version: 1), Physical.IEffectUberLaserDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the laser starts at.</summary>
    public AssetId StartMarkerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> the laser ends at.</summary>
    public AssetId EndMarkerId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectUberLaserDynamicAsset Physical => this;

    private float _time;
    float Physical.IEffectUberLaserDynamicAsset.Time { get => _time; set => _time = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectUberLaser"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(EffectUberLaserDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.StartMarkerId = v);
        reader.ReadAssetId(asset, static (o, v) => o.EndMarkerId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Time = v);
    }

    internal static void Write(EffectUberLaserDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.StartMarkerId);
        writer.Write(asset.EndMarkerId);
        writer.Write(asset.Physical.Time);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectUberLaserDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectUberLaserDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>time</c> in the game's source.</summary>
        float Time { get; set; }
    }
}
