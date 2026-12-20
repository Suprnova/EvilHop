using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that is the source of a lens flare, drawn with
/// <see cref="EffectLensFlareElementDynamicAsset"/>s.
/// </summary>
public sealed class EffectLensFlareSourceDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLensFlareSource, version: 3), Physical.IEffectLensFlareSourceDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLensFlareSourceDynamicAsset Physical => this;

    private AssetId _objectId;
    AssetId Physical.IEffectLensFlareSourceDynamicAsset.ObjectId { get => _objectId; set => _objectId = value; }

    private AssetId _elementId;
    AssetId Physical.IEffectLensFlareSourceDynamicAsset.ElementId { get => _elementId; set => _elementId = value; }

    private uint _elementCount;
    uint Physical.IEffectLensFlareSourceDynamicAsset.ElementCount { get => _elementCount; set => _elementCount = value; }

    private float _size;
    float Physical.IEffectLensFlareSourceDynamicAsset.Size { get => _size; set => _size = value; }

    private float _intensity;
    float Physical.IEffectLensFlareSourceDynamicAsset.Intensity { get => _intensity; set => _intensity = value; }

    private float _coneAngle;
    float Physical.IEffectLensFlareSourceDynamicAsset.ConeAngle { get => _coneAngle; set => _coneAngle = value; }

    private uint _distanceAttenuationMode;
    uint Physical.IEffectLensFlareSourceDynamicAsset.DistanceAttenuationMode { get => _distanceAttenuationMode; set => _distanceAttenuationMode = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLensFlareSource"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 3),
    };

    internal static void Read(EffectLensFlareSourceDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ObjectId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ElementId = v);
        reader.SkipRuntime(4, "elementArray"); // xScrFxLensFlareElement**
        reader.ReadUInt32(asset, static (o, v) => o.Physical.ElementCount = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Size = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Intensity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ConeAngle = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.DistanceAttenuationMode = v);
    }

    internal static void Write(EffectLensFlareSourceDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.ObjectId);
        writer.Write(asset.Physical.ElementId);
        writer.Write(0u); // runtime-resolved
        writer.Write(asset.Physical.ElementCount);
        writer.Write(asset.Physical.Size);
        writer.Write(asset.Physical.Intensity);
        writer.Write(asset.Physical.ConeAngle);
        writer.Write(asset.Physical.DistanceAttenuationMode);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLensFlareSourceDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLensFlareSourceDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>object</c> in the game's source.</summary>
        AssetId ObjectId { get; set; }

        /// <summary>Unknown. Named <c>elementID</c> in the game's source.</summary>
        AssetId ElementId { get; set; }

        /// <summary>Unknown. Named <c>numElements</c> in the game's source.</summary>
        uint ElementCount { get; set; }

        /// <summary>Unknown. Named <c>size</c> in the game's source.</summary>
        float Size { get; set; }

        /// <summary>Unknown. Named <c>intensity</c> in the game's source.</summary>
        float Intensity { get; set; }

        /// <summary>Unknown. Named <c>coneAngle</c> in the game's source.</summary>
        float ConeAngle { get; set; }

        /// <summary>Unknown. Named <c>distanceAttenuationMode</c> in the game's source.</summary>
        uint DistanceAttenuationMode { get; set; }
    }
}
