using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> of Ratatouille's <c>Enemy:NPC Walls</c> kind, which
/// <see cref="EnemyRATSDynamicAsset.NPCWallsId"/> names.
/// </summary>
public sealed class EnemyNPCWallsDynamicAsset()
    : DynamicAsset(DynamicKind.EnemyNPCWalls, version: 1), Physical.IEnemyNPCWallsDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> of walls, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId WallsGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyNPCWallsDynamicAsset Physical => this;

    private uint _wallsFlags;
    uint Physical.IEnemyNPCWallsDynamicAsset.WallsFlags { get => _wallsFlags; set => _wallsFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyNPCWalls"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(EnemyNPCWallsDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.WallsGroupId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.WallsFlags = v);
    }

    internal static void Write(EnemyNPCWallsDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.WallsGroupId);
        writer.Write(asset.Physical.WallsFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyNPCWallsDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyNPCWallsDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint WallsFlags { get; set; }
    }
}
