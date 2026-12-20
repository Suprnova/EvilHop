using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a static camera.
/// </summary>
public sealed class CameraParamAssetDynamicAsset()
    : DynamicAsset(DynamicKind.CameraParamAsset, version: 1), Physical.ICameraParamAssetDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ICameraParamAssetDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.ICameraParamAssetDynamicAsset.Position { get => _position; set => _position = value; }

    private float _blendTime;
    float Physical.ICameraParamAssetDynamicAsset.BlendTime { get => _blendTime; set => _blendTime = value; }

    private float _fovFilterPeriod;
    float Physical.ICameraParamAssetDynamicAsset.FovFilterPeriod { get => _fovFilterPeriod; set => _fovFilterPeriod = value; }

    private float _startFov;
    float Physical.ICameraParamAssetDynamicAsset.StartFov { get => _startFov; set => _startFov = value; }

    private float _endFov;
    float Physical.ICameraParamAssetDynamicAsset.EndFov { get => _endFov; set => _endFov = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.CameraParamAsset"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(CameraParamAssetDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.BlendTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.FovFilterPeriod = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.StartFov = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.EndFov = v);
    }

    internal static void Write(CameraParamAssetDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.BlendTime);
        writer.Write(asset.Physical.FovFilterPeriod);
        writer.Write(asset.Physical.StartFov);
        writer.Write(asset.Physical.EndFov);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="CameraParamAssetDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface ICameraParamAssetDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>x</c>, <c>y</c> and <c>z</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>blend_time</c> in the game's source.</summary>
        float BlendTime { get; set; }

        /// <summary>Unknown. Named <c>fovfilter_period</c> in the game's source.</summary>
        float FovFilterPeriod { get; set; }

        /// <summary>Unknown. Named <c>start_fov</c> in the game's source.</summary>
        float StartFov { get; set; }

        /// <summary>Unknown. Named <c>end_fov</c> in the game's source.</summary>
        float EndFov { get; set; }
    }
}
