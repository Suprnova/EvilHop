using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> representing a ring object.
/// </summary>
public sealed class RingDynamicAsset() : DynamicAsset(DynamicKind.Ring, version: 2), Physical.IRingDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IRingDynamicAsset Physical => this;

    private Vector3 _location;
    Vector3 Physical.IRingDynamicAsset.Location { get => _location; set => _location = value; }

    private Vector3 _direction;
    Vector3 Physical.IRingDynamicAsset.Direction { get => _direction; set => _direction = value; }

    private Vector3 _offset;
    Vector3 Physical.IRingDynamicAsset.Offset { get => _offset; set => _offset = value; }

    private Vector3 _scale;
    Vector3 Physical.IRingDynamicAsset.Scale { get => _scale; set => _scale = value; }

    private uint _triggerBoundsType;
    uint Physical.IRingDynamicAsset.TriggerBoundsType { get => _triggerBoundsType; set => _triggerBoundsType = value; }

    private float _radius;
    float Physical.IRingDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private float _width;
    float Physical.IRingDynamicAsset.Width { get => _width; set => _width = value; }

    private float _height;
    float Physical.IRingDynamicAsset.Height { get => _height; set => _height = value; }

    private float _timeOut;
    float Physical.IRingDynamicAsset.TimeOut { get => _timeOut; set => _timeOut = value; }

    private float _warningTime;
    float Physical.IRingDynamicAsset.WarningTime { get => _warningTime; set => _warningTime = value; }

    private AssetId _drivenById;
    AssetId Physical.IRingDynamicAsset.DrivenById { get => _drivenById; set => _drivenById = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Ring"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
    };

    internal static void Read(RingDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Location = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Direction = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Scale = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.TriggerBoundsType = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Width = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Height = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.TimeOut = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.WarningTime = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.DrivenById = v);
    }

    internal static void Write(RingDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Location);
        writer.Write(asset.Physical.Direction);
        writer.Write(asset.Physical.Offset);
        writer.Write(asset.Physical.Scale);
        writer.Write(asset.Physical.TriggerBoundsType);
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.Width);
        writer.Write(asset.Physical.Height);
        writer.Write(asset.Physical.TimeOut);
        writer.Write(asset.Physical.WarningTime);
        writer.Write(asset.Physical.DrivenById);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="RingDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IRingDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>location</c> in the game's source.</summary>
        Vector3 Location { get; set; }

        /// <summary>Unknown. Named <c>direction</c> in the game's source.</summary>
        Vector3 Direction { get; set; }

        /// <summary>Unknown. Named <c>offset</c> in the game's source.</summary>
        Vector3 Offset { get; set; }

        /// <summary>Unknown. Named <c>scale</c> in the game's source.</summary>
        Vector3 Scale { get; set; }

        /// <summary>Unknown. Named <c>triggerBoundsType</c> in the game's source.</summary>
        uint TriggerBoundsType { get; set; }

        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>width</c> in the game's source.</summary>
        float Width { get; set; }

        /// <summary>Unknown. Named <c>height</c> in the game's source.</summary>
        float Height { get; set; }

        /// <summary>Unknown. Named <c>timeOut</c> in the game's source.</summary>
        float TimeOut { get; set; }

        /// <summary>Unknown. Named <c>warningTime</c> in the game's source.</summary>
        float WarningTime { get; set; }

        /// <summary>Unknown. Named <c>drivenByID</c> in the game's source.</summary>
        AssetId DrivenById { get; set; }
    }
}
