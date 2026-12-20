using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that sets the spline the camera follows during a dash.
/// </summary>
public sealed class DashCameraSplineDynamicAsset() : DynamicAsset(DynamicKind.DashCameraSpline, version: 2)
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Spline"/> the camera follows.</summary>
    public AssetId SplineId { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.DashCameraSpline"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 2),
    };

    internal static void Read(DashCameraSplineDynamicAsset asset, EndianReader reader, FormatProfile _) =>
        reader.ReadAssetId(asset, static (o, v) => o.SplineId = v);

    internal static void Write(DashCameraSplineDynamicAsset asset, EndianWriter writer, FormatProfile _) =>
        writer.Write(asset.SplineId);
}
