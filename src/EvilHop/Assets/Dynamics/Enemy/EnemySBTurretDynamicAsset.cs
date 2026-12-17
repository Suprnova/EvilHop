using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for a turret.
/// </summary>
public sealed class EnemySBTurretDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBTurret, version: 4), Physical.IEnemySBTurretDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBTurretDynamicAsset Physical => this;

    private float _unknown1;
    float Physical.IEnemySBTurretDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    private uint _unknown2;
    uint Physical.IEnemySBTurretDynamicAsset.Unknown2 { get => _unknown2; set => _unknown2 = value; }

    private int _unknown3;
    int Physical.IEnemySBTurretDynamicAsset.Unknown3 { get => _unknown3; set => _unknown3 = value; }

    private uint _unknown4;
    uint Physical.IEnemySBTurretDynamicAsset.Unknown4 { get => _unknown4; set => _unknown4 = value; }

    private uint _unknown5;
    uint Physical.IEnemySBTurretDynamicAsset.Unknown5 { get => _unknown5; set => _unknown5 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBTurret"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 4),
    };

    internal static void Read(EnemySBTurretDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadSingle(asset, static (o, v) => o.Physical.Unknown1 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown2 = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.Unknown3 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown4 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown5 = v);
    }

    internal static void Write(EnemySBTurretDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.Physical.Unknown1);
        writer.Write(asset.Physical.Unknown2);
        writer.Write(asset.Physical.Unknown3);
        writer.Write(asset.Physical.Unknown4);
        writer.Write(asset.Physical.Unknown5);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBTurretDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBTurretDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark calls it Rotation; validate against the game.
        float Unknown1 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown2 { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark calls it TargetPlayer; validate against the game.
        int Unknown3 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown4 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown5 { get; set; }
    }
}
