using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes a light flicker.
/// </summary>
public sealed class EffectLightEffectFlickerDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLightEffectFlicker, version: 1), Physical.IEffectLightEffectFlickerDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLightEffectFlickerDynamicAsset Physical => this;

    private Rgba _maxColorVariation;
    Rgba Physical.IEffectLightEffectFlickerDynamicAsset.MaxColorVariation { get => _maxColorVariation; set => _maxColorVariation = value; }

    private float _flickerRate;
    float Physical.IEffectLightEffectFlickerDynamicAsset.FlickerRate { get => _flickerRate; set => _flickerRate = value; }

    private float _randomFlickerRate;
    float Physical.IEffectLightEffectFlickerDynamicAsset.RandomFlickerRate { get => _randomFlickerRate; set => _randomFlickerRate = value; }

    private float _blendTime;
    float Physical.IEffectLightEffectFlickerDynamicAsset.BlendTime { get => _blendTime; set => _blendTime = value; }

    private uint _flickerFlags;
    uint Physical.IEffectLightEffectFlickerDynamicAsset.FlickerFlags { get => _flickerFlags; set => _flickerFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLightEffectFlicker"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EffectLightEffectFlickerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadRgba(asset, static (o, v) => o.Physical.MaxColorVariation = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FlickerRate = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RandomFlickerRate = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.BlendTime = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.FlickerFlags = v);
    }

    internal static void Write(EffectLightEffectFlickerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.MaxColorVariation);
        writer.Write(asset.Physical.FlickerRate);
        writer.Write(asset.Physical.RandomFlickerRate);
        writer.Write(asset.Physical.BlendTime);
        writer.Write(asset.Physical.FlickerFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLightEffectFlickerDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLightEffectFlickerDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>maxColorVariation</c> in the game's source.</summary>
        Rgba MaxColorVariation { get; set; }

        /// <summary>Unknown. Named <c>flickerRate</c> in the game's source.</summary>
        float FlickerRate { get; set; }

        /// <summary>Unknown. Named <c>randomFlickerRate</c> in the game's source.</summary>
        float RandomFlickerRate { get; set; }

        /// <summary>Unknown. Named <c>blendTime</c> in the game's source.</summary>
        float BlendTime { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint FlickerFlags { get; set; }
    }
}
