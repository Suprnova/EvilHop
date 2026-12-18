using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a springboard.
/// </summary>
public sealed class ContextObjectSpringboardDynamicAsset()
    : DynamicAsset(DynamicKind.ContextObjectSpringboard, version: 4), Physical.IContextObjectSpringboardDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IContextObjectSpringboardDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IContextObjectSpringboardDynamicAsset.Position { get => _position; set => _position = value; }

    private float _yaw;
    float Physical.IContextObjectSpringboardDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.IContextObjectSpringboardDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _roll;
    float Physical.IContextObjectSpringboardDynamicAsset.Roll { get => _roll; set => _roll = value; }

    private AssetId _modelId;
    AssetId Physical.IContextObjectSpringboardDynamicAsset.ModelId { get => _modelId; set => _modelId = value; }

    private float _adjustment;
    float Physical.IContextObjectSpringboardDynamicAsset.Adjustment { get => _adjustment; set => _adjustment = value; }

    private byte _top;
    byte Physical.IContextObjectSpringboardDynamicAsset.Top { get => _top; set => _top = value; }

    private byte _springboardType;
    byte Physical.IContextObjectSpringboardDynamicAsset.SpringboardType { get => _springboardType; set => _springboardType = value; }

    private byte _size;
    byte Physical.IContextObjectSpringboardDynamicAsset.Size { get => _size; set => _size = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.ContextObjectSpringboard"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 4),
    };

    internal static void Read(ContextObjectSpringboardDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Roll = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ModelId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Adjustment = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Top = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.SpringboardType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Size = v);
        reader.SkipPadding(1);
    }

    internal static void Write(ContextObjectSpringboardDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.Roll);
        writer.Write(asset.Physical.ModelId);
        writer.Write(asset.Physical.Adjustment);
        writer.Write(asset.Physical.Top);
        writer.Write(asset.Physical.SpringboardType);
        writer.Write(asset.Physical.Size);
        writer.Write((byte)0); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="ContextObjectSpringboardDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IContextObjectSpringboardDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the springboard's position; validate against the game.
        Vector3 Position { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the springboard's yaw; validate against the game.
        float Yaw { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the springboard's pitch; validate against the game.
        float Pitch { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the springboard's roll; validate against the game.
        float Roll { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it ModelID, but no asset in the archives has the IDs it holds; validate against the game.
        AssetId ModelId { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Adjustment; validate against the game.
        float Adjustment { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Top; validate against the game.
        byte Top { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it SpringboardType; validate against the game.
        byte SpringboardType { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it Size; validate against the game.
        byte Size { get; set; }
    }
}
