using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets up a camera held to the player as if on a rubber band.
/// </summary>
public sealed class RbandCameraAssetDynamicAsset()
    : DynamicAsset(DynamicKind.RbandCameraAsset, version: 1), Physical.IRbandCameraAssetDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IRbandCameraAssetDynamicAsset Physical => this;

    private float _springLength;
    float Physical.IRbandCameraAssetDynamicAsset.SpringLength { get => _springLength; set => _springLength = value; }

    private float _springConstant;
    float Physical.IRbandCameraAssetDynamicAsset.SpringConstant { get => _springConstant; set => _springConstant = value; }

    private float _dampConstant;
    float Physical.IRbandCameraAssetDynamicAsset.DampConstant { get => _dampConstant; set => _dampConstant = value; }

    private float _verticalOffset;
    float Physical.IRbandCameraAssetDynamicAsset.VerticalOffset { get => _verticalOffset; set => _verticalOffset = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.RbandCameraAsset"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(RbandCameraAssetDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpringLength = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpringConstant = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DampConstant = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VerticalOffset = v);
    }

    internal static void Write(RbandCameraAssetDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.SpringLength);
        writer.Write(asset.Physical.SpringConstant);
        writer.Write(asset.Physical.DampConstant);
        writer.Write(asset.Physical.VerticalOffset);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="RbandCameraAssetDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IRbandCameraAssetDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>spring_len</c> in the game's source.</summary>
        float SpringLength { get; set; }

        /// <summary>Unknown. Named <c>spring_const</c> in the game's source.</summary>
        float SpringConstant { get; set; }

        /// <summary>Unknown. Named <c>damp_const</c> in the game's source.</summary>
        float DampConstant { get; set; }

        /// <summary>Unknown. Named <c>vertical_offset</c> in the game's source.</summary>
        float VerticalOffset { get; set; }
    }
}
