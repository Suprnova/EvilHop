using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for the Dennis boss.
/// </summary>
public sealed class EnemySBDennisDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBDennis, version: 3), Physical.IEnemySBDennisDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> of move points Dennis uses.</summary>
    public AssetId MovePointGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBDennisDynamicAsset Physical => this;

    private uint _unknown1;
    uint Physical.IEnemySBDennisDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    private uint _unknown2;
    uint Physical.IEnemySBDennisDynamicAsset.Unknown2 { get => _unknown2; set => _unknown2 = value; }

    private uint _unknown3;
    uint Physical.IEnemySBDennisDynamicAsset.Unknown3 { get => _unknown3; set => _unknown3 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBDennis"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 3),
    };

    internal static void Read(EnemySBDennisDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
        reader.ReadAssetId(asset, static (o, v) => o.MovePointGroupId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown2 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown3 = v);
    }

    internal static void Write(EnemySBDennisDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.Physical.Unknown1);
        writer.Write(asset.MovePointGroupId);
        writer.Write(asset.Physical.Unknown2);
        writer.Write(asset.Physical.Unknown3);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBDennisDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBDennisDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown2 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown3 { get; set; }
    }
}
