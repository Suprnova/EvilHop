using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes a light strobe.
/// </summary>
public sealed class EffectLightEffectStrobeDynamicAsset()
    : DynamicAsset(DynamicKind.EffectLightEffectStrobe, version: 1), Physical.IEffectLightEffectStrobeDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectLightEffectStrobeDynamicAsset Physical => this;

    private Rgba _minColor;
    Rgba Physical.IEffectLightEffectStrobeDynamicAsset.MinColor { get => _minColor; set => _minColor = value; }

    private float _fadeUpTime;
    float Physical.IEffectLightEffectStrobeDynamicAsset.FadeUpTime { get => _fadeUpTime; set => _fadeUpTime = value; }

    private float _fadeDownTime;
    float Physical.IEffectLightEffectStrobeDynamicAsset.FadeDownTime { get => _fadeDownTime; set => _fadeDownTime = value; }

    private float _timeMax;
    float Physical.IEffectLightEffectStrobeDynamicAsset.TimeMax { get => _timeMax; set => _timeMax = value; }

    private float _timeMin;
    float Physical.IEffectLightEffectStrobeDynamicAsset.TimeMin { get => _timeMin; set => _timeMin = value; }

    private float _randomTimeMax;
    float Physical.IEffectLightEffectStrobeDynamicAsset.RandomTimeMax { get => _randomTimeMax; set => _randomTimeMax = value; }

    private float _randomTimeMin;
    float Physical.IEffectLightEffectStrobeDynamicAsset.RandomTimeMin { get => _randomTimeMin; set => _randomTimeMin = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectLightEffectStrobe"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EffectLightEffectStrobeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadRgba(asset, static (o, v) => o.Physical.MinColor = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeUpTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeDownTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TimeMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TimeMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RandomTimeMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RandomTimeMin = v);
    }

    internal static void Write(EffectLightEffectStrobeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.MinColor);
        writer.Write(asset.Physical.FadeUpTime);
        writer.Write(asset.Physical.FadeDownTime);
        writer.Write(asset.Physical.TimeMax);
        writer.Write(asset.Physical.TimeMin);
        writer.Write(asset.Physical.RandomTimeMax);
        writer.Write(asset.Physical.RandomTimeMin);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectLightEffectStrobeDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectLightEffectStrobeDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>minColor</c> in the game's source.</summary>
        Rgba MinColor { get; set; }

        /// <summary>Unknown. Named <c>fadeUpTime</c> in the game's source.</summary>
        float FadeUpTime { get; set; }

        /// <summary>Unknown. Named <c>fadeDownTime</c> in the game's source.</summary>
        float FadeDownTime { get; set; }

        /// <summary>Unknown. Named <c>timeMax</c> in the game's source.</summary>
        float TimeMax { get; set; }

        /// <summary>Unknown. Named <c>timeMin</c> in the game's source.</summary>
        float TimeMin { get; set; }

        /// <summary>Unknown. Named <c>randomTimeMax</c> in the game's source.</summary>
        float RandomTimeMax { get; set; }

        /// <summary>Unknown. Named <c>randomTimeMin</c> in the game's source.</summary>
        float RandomTimeMin { get; set; }
    }
}
