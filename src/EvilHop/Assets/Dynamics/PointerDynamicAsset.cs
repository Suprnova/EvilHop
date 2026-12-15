using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> marking a position and orientation in the world. A portal or menu
/// warp that names a pointer places the player at its <see cref="Position"/>, facing its
/// <see cref="Yaw"/> unless the portal's own angle is 1000 or more.
/// </summary>
public sealed class PointerDynamicAsset() : DynamicAsset(DynamicKind.Pointer, version: 1)
{
    /// <summary>
    /// The world-space position of this pointer.
    /// </summary>
    public Vector3 Position { get; set; }

    /// <summary>
    /// The yaw angle in degrees.
    /// </summary>
    public float Yaw { get; set; }

    /// <summary>
    /// The pitch angle in degrees. Zero in all but a few Incredibles and ROTU pointers.
    /// </summary>
    public float Pitch { get; set; }

    /// <summary>
    /// The roll angle in degrees. Zero in all but a few Incredibles and ROTU pointers.
    /// </summary>
    public float Roll { get; set; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Pointer"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 0),
        (GameVersion.BFBB, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.TSSM, 1),
        (GameVersion.ROTU, 1),
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(PointerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Roll = v);
    }

    internal static void Write(PointerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Position);
        writer.Write(asset.Yaw);
        writer.Write(asset.Pitch);
        writer.Write(asset.Roll);
    }
}
