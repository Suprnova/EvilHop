using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that adjusts the camera for a while.
/// </summary>
/// <remarks>
/// Version 1 is laid out the same in <see cref="GameVersion.BFBB"/>, <see cref="GameVersion.TSSM"/> and
/// <see cref="GameVersion.Incredibles"/>; <see cref="GameVersion.Ratatouille"/>'s version 2 adds
/// <see cref="Physical.ICameraTweakDynamicAsset.PivotHeightAdjust"/> and
/// <see cref="Physical.ICameraTweakDynamicAsset.FovAdjust"/>.
/// </remarks>
public sealed class CameraTweakDynamicAsset()
    : DynamicAsset(DynamicKind.CameraTweak, version: 1), Physical.ICameraTweakDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICameraTweakDynamicAsset Physical => this;

    private int _priority;
    int Physical.ICameraTweakDynamicAsset.Priority { get => _priority; set => _priority = value; }

    private float _time;
    float Physical.ICameraTweakDynamicAsset.Time { get => _time; set => _time = value; }

    private float _pitchAdjust;
    float Physical.ICameraTweakDynamicAsset.PitchAdjust { get => _pitchAdjust; set => _pitchAdjust = value; }

    private float _distanceAdjust;
    float Physical.ICameraTweakDynamicAsset.DistanceAdjust { get => _distanceAdjust; set => _distanceAdjust = value; }

    private float _pivotHeightAdjust;
    float Physical.ICameraTweakDynamicAsset.PivotHeightAdjust { get => _pivotHeightAdjust; set => _pivotHeightAdjust = value; }

    private float _fovAdjust;
    float Physical.ICameraTweakDynamicAsset.FovAdjust { get => _fovAdjust; set => _fovAdjust = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CameraTweak"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.Ratatouille, 2),
    };

    internal static void Read(CameraTweakDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadInt32(asset, static (o, v) => o.Physical.Priority = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Time = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.PitchAdjust = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DistanceAdjust = v);
        if (asset.Physical.Version >= 2)
        {
            reader.ReadSingle(asset, static (o, v) => o.Physical.PivotHeightAdjust = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.FovAdjust = v);
        }
    }

    internal static void Write(CameraTweakDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Priority);
        writer.Write(asset.Physical.Time);
        writer.Write(asset.Physical.PitchAdjust);
        writer.Write(asset.Physical.DistanceAdjust);
        if (asset.Physical.Version >= 2)
        {
            writer.Write(asset.Physical.PivotHeightAdjust);
            writer.Write(asset.Physical.FovAdjust);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CameraTweakDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICameraTweakDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>priority</c> in the game's source.</summary>
        int Priority { get; set; }

        /// <summary>Unknown. Named <c>time</c> in the game's source.</summary>
        float Time { get; set; }

        /// <summary>Unknown. Named <c>pitch_adjust</c> in the game's source.</summary>
        float PitchAdjust { get; set; }

        /// <summary>Unknown. Named <c>dist_adjust</c> in the game's source.</summary>
        float DistanceAdjust { get; set; }

        /// <summary>Unknown. Named <c>pivot_height_adjust</c> in the game's source.</summary>
        /// <remarks>Only present from version 2.</remarks>
        float PivotHeightAdjust { get; set; }

        /// <summary>Unknown. Named <c>fov_adjust</c> in the game's source.</summary>
        /// <remarks>Only present from version 2.</remarks>
        float FovAdjust { get; set; }
    }
}
