using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that places an interest pointer, which
/// <see cref="EnemyIN2DynamicAsset.InterestPointerGroupId"/> groups for an enemy.
/// </summary>
public sealed class InterestPointerDynamicAsset()
    : DynamicAsset(DynamicKind.InterestPointer, version: 1), Physical.IInterestPointerDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IInterestPointerDynamicAsset Physical => this;

    private Vector3 _position;
    Vector3 Physical.IInterestPointerDynamicAsset.Position { get => _position; set => _position = value; }

    private float _yaw;
    float Physical.IInterestPointerDynamicAsset.Yaw { get => _yaw; set => _yaw = value; }

    private float _pitch;
    float Physical.IInterestPointerDynamicAsset.Pitch { get => _pitch; set => _pitch = value; }

    private float _roll;
    float Physical.IInterestPointerDynamicAsset.Roll { get => _roll; set => _roll = value; }

    private uint _interestType;
    uint Physical.IInterestPointerDynamicAsset.InterestType { get => _interestType; set => _interestType = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.InterestPointer"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(InterestPointerDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadVector3(asset, static (o, v) => o.Physical.Position = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Yaw = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Pitch = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Roll = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.InterestType = v);
    }

    internal static void Write(InterestPointerDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Position);
        writer.Write(asset.Physical.Yaw);
        writer.Write(asset.Physical.Pitch);
        writer.Write(asset.Physical.Roll);
        writer.Write(asset.Physical.InterestType);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="InterestPointerDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IInterestPointerDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the pointer's position; validate against the game.
        Vector3 Position { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the pointer's yaw; validate against the game.
        float Yaw { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the pointer's pitch; validate against the game.
        float Pitch { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark reads it as the pointer's roll; validate against the game.
        float Roll { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it InterestType; validate against the game.
        uint InterestType { get; set; }
    }
}
