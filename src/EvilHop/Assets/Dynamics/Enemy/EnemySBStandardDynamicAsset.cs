using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for a Fogger, Slammer, Flinger, Popper, Spinner, Mini-Merv,
/// or Mervyn.
/// </summary>
public sealed class EnemySBStandardDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBStandard, version: 7), Physical.IEnemySBStandardDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> the enemy uses, if any.</summary>
    public AssetId MovePointId { get; set; }

    /// <summary>The <see cref="AssetId"/> of a <see cref="AssetType.Group"/> of move points the enemy uses, if any.</summary>
    public AssetId MovePointGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBStandardDynamicAsset Physical => this;

    private uint _enemyFlags;
    uint Physical.IEnemySBStandardDynamicAsset.EnemyFlags { get => _enemyFlags; set => _enemyFlags = value; }

    private uint _unknown1;
    uint Physical.IEnemySBStandardDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    private uint _unknown2;
    uint Physical.IEnemySBStandardDynamicAsset.Unknown2 { get => _unknown2; set => _unknown2 = value; }

    private uint _unknown3;
    uint Physical.IEnemySBStandardDynamicAsset.Unknown3 { get => _unknown3; set => _unknown3 = value; }

    private uint _unknown4;
    uint Physical.IEnemySBStandardDynamicAsset.Unknown4 { get => _unknown4; set => _unknown4 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBStandard"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 7),
    };

    internal static void Read(EnemySBStandardDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointGroupId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.EnemyFlags = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown2 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown3 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown4 = v);
    }

    internal static void Write(EnemySBStandardDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.MovePointId);
        writer.Write(asset.MovePointGroupId);
        writer.Write(asset.Physical.EnemyFlags);
        writer.Write(asset.Physical.Unknown1);
        writer.Write(asset.Physical.Unknown2);
        writer.Write(asset.Physical.Unknown3);
        writer.Write(asset.Physical.Unknown4);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBStandardDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBStandardDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names bit 0 "Prepare for Scare", bit 2 "Walk on PLATs" and bit 3 "Walk on SIMPs"; validate against the game.
        uint EnemyFlags { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown2 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown3 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown4 { get; set; }
    }
}
