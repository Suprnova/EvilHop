using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that fades the screen to a color and back.
/// </summary>
public sealed class EffectScreenFadeDynamicAsset()
    : DynamicAsset(DynamicKind.EffectScreenFade, version: 1), Physical.IEffectScreenFadeDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectScreenFadeDynamicAsset Physical => this;

    private Rgba _destination;
    Rgba Physical.IEffectScreenFadeDynamicAsset.Destination { get => _destination; set => _destination = value; }

    private float _fadeDownTime;
    float Physical.IEffectScreenFadeDynamicAsset.FadeDownTime { get => _fadeDownTime; set => _fadeDownTime = value; }

    private float _waitTime;
    float Physical.IEffectScreenFadeDynamicAsset.WaitTime { get => _waitTime; set => _waitTime = value; }

    private float _fadeUpTime;
    float Physical.IEffectScreenFadeDynamicAsset.FadeUpTime { get => _fadeUpTime; set => _fadeUpTime = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectScreenFade"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EffectScreenFadeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Destination = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeDownTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WaitTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FadeUpTime = v);
    }

    internal static void Write(EffectScreenFadeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.WriteRgba32(asset.Physical.Destination);
        writer.Write(asset.Physical.FadeDownTime);
        writer.Write(asset.Physical.WaitTime);
        writer.Write(asset.Physical.FadeUpTime);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectScreenFadeDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectScreenFadeDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>dest</c> in the game's source.</summary>
        Rgba Destination { get; set; }

        /// <summary>Unknown. Named <c>fadeDownTime</c> in the game's source.</summary>
        float FadeDownTime { get; set; }

        /// <summary>Unknown. Named <c>waitTime</c> in the game's source.</summary>
        float WaitTime { get; set; }

        /// <summary>Unknown. Named <c>fadeUpTime</c> in the game's source.</summary>
        float FadeUpTime { get; set; }
    }
}
