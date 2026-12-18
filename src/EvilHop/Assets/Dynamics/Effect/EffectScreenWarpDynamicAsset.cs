using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a screen warp.
/// </summary>
public sealed class EffectScreenWarpDynamicAsset()
    : DynamicAsset(DynamicKind.EffectScreenWarp, version: 1), Physical.IEffectScreenWarpDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectScreenWarpDynamicAsset Physical => this;

    private uint _effectType;
    uint Physical.IEffectScreenWarpDynamicAsset.EffectType { get => _effectType; set => _effectType = value; }

    private uint _warpFlags;
    uint Physical.IEffectScreenWarpDynamicAsset.WarpFlags { get => _warpFlags; set => _warpFlags = value; }

    private Vector3 _position;
    Vector3 Physical.IEffectScreenWarpDynamicAsset.Position { get => _position; set => _position = value; }

    private float _radius;
    float Physical.IEffectScreenWarpDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private float _duration;
    float Physical.IEffectScreenWarpDynamicAsset.Duration { get => _duration; set => _duration = value; }

    private float _repeatDelay;
    float Physical.IEffectScreenWarpDynamicAsset.RepeatDelay { get => _repeatDelay; set => _repeatDelay = value; }

    private float _intensity;
    float Physical.IEffectScreenWarpDynamicAsset.Intensity { get => _intensity; set => _intensity = value; }

    private float _frequency;
    float Physical.IEffectScreenWarpDynamicAsset.Frequency { get => _frequency; set => _frequency = value; }

    private float _triggerDistance;
    float Physical.IEffectScreenWarpDynamicAsset.TriggerDistance { get => _triggerDistance; set => _triggerDistance = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectScreenWarp"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EffectScreenWarpDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.EffectType = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.WarpFlags = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Duration = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.RepeatDelay = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Intensity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Frequency = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TriggerDistance = v);
    }

    internal static void Write(EffectScreenWarpDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.EffectType);
        writer.Write(asset.Physical.WarpFlags);
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.Duration);
        writer.Write(asset.Physical.RepeatDelay);
        writer.Write(asset.Physical.Intensity);
        writer.Write(asset.Physical.Frequency);
        writer.Write(asset.Physical.TriggerDistance);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectScreenWarpDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectScreenWarpDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it EffectType; validate against the game.
        uint EffectType { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Flags; validate against the game.
        uint WarpFlags { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the warp's position; validate against the game.
        Vector3 Position { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Radius; validate against the game.
        float Radius { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Duration; validate against the game.
        float Duration { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it RepeatDelay; validate against the game.
        float RepeatDelay { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Intensity; validate against the game.
        float Intensity { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Frequency; validate against the game.
        float Frequency { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it TriggerDistance; validate against the game.
        float TriggerDistance { get; set; }
    }
}
