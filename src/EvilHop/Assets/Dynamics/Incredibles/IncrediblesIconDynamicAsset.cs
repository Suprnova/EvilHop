using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an icon in the world, such as one the reticle shows.
/// </summary>
public sealed class IncrediblesIconDynamicAsset()
    : DynamicAsset(DynamicKind.IncrediblesIcon, version: 1), Physical.IIncrediblesIconDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IIncrediblesIconDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IIncrediblesIconDynamicAsset.Position { get => _position; set => _position = value; }

    private float _yaw;
    float Physical.IIncrediblesIconDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.IIncrediblesIconDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _roll;
    float Physical.IIncrediblesIconDynamicAsset.Roll { get => _roll; set => _roll = value; }

    private float _radius;
    float Physical.IIncrediblesIconDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private uint _iconFlags;
    uint Physical.IIncrediblesIconDynamicAsset.IconFlags { get => _iconFlags; set => _iconFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.IncrediblesIcon"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(IncrediblesIconDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Roll = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.IconFlags = v);
    }

    internal static void Write(IncrediblesIconDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.Roll);
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.IconFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="IncrediblesIconDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IIncrediblesIconDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>yaw</c> in the game's source.</summary>
        float Yaw { get; set; }

        /// <summary>Unknown. Named <c>pitch</c> in the game's source.</summary>
        float Pitch { get; set; }

        /// <summary>Unknown. Named <c>roll</c> in the game's source.</summary>
        float Roll { get; set; }

        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint IconFlags { get; set; }
    }
}
