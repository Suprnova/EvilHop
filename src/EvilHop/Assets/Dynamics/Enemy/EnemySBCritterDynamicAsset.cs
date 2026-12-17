using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for a jellyfish.
/// </summary>
public sealed class EnemySBCritterDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBCritter, version: 2), Physical.IEnemySBCritterDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> the critter uses, if any.</summary>
    public AssetId MovePointId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBCritterDynamicAsset Physical => this;

    private uint _unknown1;
    uint Physical.IEnemySBCritterDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBCritter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
    };

    internal static void Read(EnemySBCritterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
    }

    internal static void Write(EnemySBCritterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.MovePointId);
        writer.Write(asset.Physical.Unknown1);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBCritterDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBCritterDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }
    }
}
