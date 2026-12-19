using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that describes a controller rumble and camera shake effect.
/// </summary>
public sealed class EffectRumbleDynamicAsset()
    : DynamicAsset(DynamicKind.EffectRumble, version: 3), Physical.IEffectRumbleDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectRumbleDynamicAsset Physical => this;

    private float _time;
    float Physical.IEffectRumbleDynamicAsset.Time { get => _time; set => _time = value; }

    private float _intensity;
    float Physical.IEffectRumbleDynamicAsset.Intensity { get => _intensity; set => _intensity = value; }

    private uint _rumbleId;
    uint Physical.IEffectRumbleDynamicAsset.RumbleId { get => _rumbleId; set => _rumbleId = value; }

    private byte _priority;
    byte Physical.IEffectRumbleDynamicAsset.Priority { get => _priority; set => _priority = value; }

    private byte _rumbleType;
    byte Physical.IEffectRumbleDynamicAsset.RumbleType { get => _rumbleType; set => _rumbleType = value; }

    private byte _rumbleInPause;
    byte Physical.IEffectRumbleDynamicAsset.RumbleInPause { get => _rumbleInPause; set => _rumbleInPause = value; }

    private float _param1;
    float Physical.IEffectRumbleDynamicAsset.Param1 { get => _param1; set => _param1 = value; }

    private float _param2;
    float Physical.IEffectRumbleDynamicAsset.Param2 { get => _param2; set => _param2 = value; }

    private float _shakeMagnitude;
    float Physical.IEffectRumbleDynamicAsset.ShakeMagnitude { get => _shakeMagnitude; set => _shakeMagnitude = value; }

    private float _shakeCycleMax;
    float Physical.IEffectRumbleDynamicAsset.ShakeCycleMax { get => _shakeCycleMax; set => _shakeCycleMax = value; }

    private float _shakeRotationalMagnitude;
    float Physical.IEffectRumbleDynamicAsset.ShakeRotationalMagnitude { get => _shakeRotationalMagnitude; set => _shakeRotationalMagnitude = value; }

    private byte _shakeY;
    byte Physical.IEffectRumbleDynamicAsset.ShakeY { get => _shakeY; set => _shakeY = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectRumble"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 3),
        (GameVersion.Incredibles, 3),
        (GameVersion.ROTU, 3),
        (GameVersion.Ratatouille, 3),
    };

    internal static void Read(EffectRumbleDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.Time = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Intensity = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.RumbleId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Priority = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.RumbleType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.RumbleInPause = v);
        reader.SkipPadding(1); // always zero
        reader.ReadSingle(asset, static (o, v) => o.Physical.Param1 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Param2 = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ShakeMagnitude = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ShakeCycleMax = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ShakeRotationalMagnitude = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ShakeY = v);
        reader.SkipPadding(3); // always zero
    }

    internal static void Write(EffectRumbleDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Time);
        writer.Write(asset.Physical.Intensity);
        writer.Write(asset.Physical.RumbleId);
        writer.Write(asset.Physical.Priority);
        writer.Write(asset.Physical.RumbleType);
        writer.Write(asset.Physical.RumbleInPause);
        writer.WriteZeros(1); // padding
        writer.Write(asset.Physical.Param1);
        writer.Write(asset.Physical.Param2);
        writer.Write(asset.Physical.ShakeMagnitude);
        writer.Write(asset.Physical.ShakeCycleMax);
        writer.Write(asset.Physical.ShakeRotationalMagnitude);
        writer.Write(asset.Physical.ShakeY);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectRumbleDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectRumbleDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>time</c> in the game's source.</summary>
        float Time { get; set; }

        /// <summary>Unknown. Named <c>intensity</c> in the game's source.</summary>
        float Intensity { get; set; }

        /// <summary>Unknown. Named <c>id</c> in the game's source.</summary>
        uint RumbleId { get; set; }

        /// <summary>Unknown. Named <c>priority</c> in the game's source.</summary>
        byte Priority { get; set; }

        /// <summary>Unknown. Named <c>type</c> in the game's source.</summary>
        byte RumbleType { get; set; }

        /// <summary>Unknown. Named <c>rumbleInPause</c> in the game's source.</summary>
        byte RumbleInPause { get; set; }

        /// <summary>Unknown. Named <c>param1</c> in the game's source.</summary>
        float Param1 { get; set; }

        /// <summary>Unknown. Named <c>param2</c> in the game's source.</summary>
        float Param2 { get; set; }

        /// <summary>Unknown. Named <c>shakeMagnitude</c> in the game's source.</summary>
        float ShakeMagnitude { get; set; }

        /// <summary>Unknown. Named <c>shakeCycleMax</c> in the game's source.</summary>
        float ShakeCycleMax { get; set; }

        /// <summary>Unknown. Named <c>shakeRotationalMagnitude</c> in the game's source.</summary>
        float ShakeRotationalMagnitude { get; set; }

        /// <summary>Unknown. Named <c>shakeY</c> in the game's source.</summary>
        byte ShakeY { get; set; }
    }
}
