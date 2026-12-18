using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places a flamethrower.
/// </summary>
public sealed class EffectFlamethrowerDynamicAsset()
    : DynamicAsset(DynamicKind.EffectFlamethrower, version: 3), Physical.IEffectFlamethrowerDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEffectFlamethrowerDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IEffectFlamethrowerDynamicAsset.Position { get => _position; set => _position = value; }

    private Vector3 _rotation;
    Vector3 Physical.IEffectFlamethrowerDynamicAsset.Rotation { get => _rotation; set => _rotation = value; }

    private byte _visible;
    byte Physical.IEffectFlamethrowerDynamicAsset.Visible { get => _visible; set => _visible = value; }

    private float _onLength;
    float Physical.IEffectFlamethrowerDynamicAsset.OnLength { get => _onLength; set => _onLength = value; }

    private float _offLength;
    float Physical.IEffectFlamethrowerDynamicAsset.OffLength { get => _offLength; set => _offLength = value; }

    private Rgba _color;
    Rgba Physical.IEffectFlamethrowerDynamicAsset.Color { get => _color; set => _color = value; }

    private int _damage;
    int Physical.IEffectFlamethrowerDynamicAsset.Damage { get => _damage; set => _damage = value; }

    private float _knockback;
    float Physical.IEffectFlamethrowerDynamicAsset.Knockback { get => _knockback; set => _knockback = value; }

    private float _damageRadius;
    float Physical.IEffectFlamethrowerDynamicAsset.DamageRadius { get => _damageRadius; set => _damageRadius = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EffectFlamethrower"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 3),
    };

    internal static void Read(EffectFlamethrowerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Rotation = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.Visible = v);
        reader.SkipPadding(3);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OnLength = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OffLength = v);
        reader.ReadRgba32(asset, static (o, v) => o.Physical.Color = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.Damage = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Knockback = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DamageRadius = v);
    }

    internal static void Write(EffectFlamethrowerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Rotation);
        writer.Write(asset.Physical.Visible);
        writer.Write((byte)0); // padding
        writer.Write((short)0);
        writer.Write(asset.Physical.OnLength);
        writer.Write(asset.Physical.OffLength);
        writer.WriteRgba32(asset.Physical.Color);
        writer.Write(asset.Physical.Damage);
        writer.Write(asset.Physical.Knockback);
        writer.Write(asset.Physical.DamageRadius);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EffectFlamethrowerDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEffectFlamethrowerDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>position</c> in the game's source.</summary>
        Vector3 Position { get; set; }

        /// <summary>Unknown. Named <c>rotation</c> in the game's source.</summary>
        /// <remarks>The game's source also names it <c>direction</c>.</remarks>
        Vector3 Rotation { get; set; }

        /// <summary>Unknown. Named <c>visible</c> in the game's source.</summary>
        byte Visible { get; set; }

        /// <summary>Unknown. Named <c>on_length</c> in the game's source.</summary>
        float OnLength { get; set; }

        /// <summary>Unknown. Named <c>off_length</c> in the game's source.</summary>
        float OffLength { get; set; }

        /// <summary>Unknown. Named <c>color</c> in the game's source.</summary>
        Rgba Color { get; set; }

        /// <summary>Unknown. Named <c>damage</c> in the game's source.</summary>
        int Damage { get; set; }

        /// <summary>Unknown. Named <c>knockback</c> in the game's source.</summary>
        float Knockback { get; set; }

        /// <summary>Unknown. Named <c>damage_radius</c> in the game's source.</summary>
        float DamageRadius { get; set; }
    }
}
