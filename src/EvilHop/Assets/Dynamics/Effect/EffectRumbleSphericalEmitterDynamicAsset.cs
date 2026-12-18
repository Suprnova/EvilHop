using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a spherical rumble emitter.
/// </summary>
public sealed class EffectRumbleSphericalEmitterDynamicAsset()
    : DynamicAsset(DynamicKind.EffectRumbleSphericalEmitter, version: 1), Physical.IEffectRumbleSphericalEmitterDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the rumble dynamic the emitter plays.</summary>
    public AssetId EffectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectRumbleSphericalEmitterDynamicAsset Physical => this;

    private float _radius;
    float Physical.IEffectRumbleSphericalEmitterDynamicAsset.Radius { get => _radius; set => _radius = value; }

    private Vector3 _position;
    Vector3 Physical.IEffectRumbleSphericalEmitterDynamicAsset.Position { get => _position; set => _position = value; }

    private byte _onlyRumbleOnY;
    byte Physical.IEffectRumbleSphericalEmitterDynamicAsset.OnlyRumbleOnY { get => _onlyRumbleOnY; set => _onlyRumbleOnY = value; }

    private byte _fallOff;
    byte Physical.IEffectRumbleSphericalEmitterDynamicAsset.FallOff { get => _fallOff; set => _fallOff = value; }

    private byte _onlyOnFloor;
    byte Physical.IEffectRumbleSphericalEmitterDynamicAsset.OnlyOnFloor { get => _onlyOnFloor; set => _onlyOnFloor = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectRumbleSphericalEmitter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EffectRumbleSphericalEmitterDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.EffectId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Radius = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.OnlyRumbleOnY = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FallOff = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.OnlyOnFloor = v);
        reader.SkipPadding(1);
    }

    internal static void Write(EffectRumbleSphericalEmitterDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.EffectId);
        writer.Write(asset.Physical.Radius);
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.OnlyRumbleOnY);
        writer.Write(asset.Physical.FallOff);
        writer.Write(asset.Physical.OnlyOnFloor);
        writer.Write((byte)0); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectRumbleSphericalEmitterDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEffectRumbleSphericalEmitterDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
        float Radius { get; set; }

        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>onlyRumbleOnY</c> in the game's source.</summary>
        byte OnlyRumbleOnY { get; set; }

        /// <summary>Unknown. Named <c>fallOff</c> in the game's source.</summary>
        byte FallOff { get; set; }

        /// <summary>Unknown. Named <c>onlyOnFloor</c> in the game's source.</summary>
        byte OnlyOnFloor { get; set; }
    }
}
