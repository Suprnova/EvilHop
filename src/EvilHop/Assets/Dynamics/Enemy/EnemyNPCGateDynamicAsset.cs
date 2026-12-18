using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> of Ratatouille's <c>Enemy:NPC Gate</c> kind.
/// </summary>
public sealed class EnemyNPCGateDynamicAsset()
    : DynamicAsset(DynamicKind.EnemyNPCGate, version: 3), Physical.IEnemyNPCGateDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Trigger"/> the gate uses, if any.</summary>
    public AssetId TriggerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> of NPCs the gate applies to, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId NPCGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyNPCGateDynamicAsset Physical => this;

    private uint _gateFacing;
    uint Physical.IEnemyNPCGateDynamicAsset.GateFacing { get => _gateFacing; set => _gateFacing = value; }

    private uint _gateFlags;
    uint Physical.IEnemyNPCGateDynamicAsset.GateFlags { get => _gateFlags; set => _gateFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyNPCGate"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 3),
    };

    internal static void Read(EnemyNPCGateDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.TriggerId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.GateFacing = v);
        reader.ReadAssetId(asset, static (o, v) => o.NPCGroupId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.GateFlags = v);
    }

    internal static void Write(EnemyNPCGateDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.TriggerId);
        writer.Write(asset.Physical.GateFacing);
        writer.Write(asset.NPCGroupId);
        writer.Write(asset.Physical.GateFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyNPCGateDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyNPCGateDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it GateFacing; validate against the game.
        uint GateFacing { get; set; }

        /// <summary>Unknown.</summary>
        uint GateFlags { get; set; }
    }
}
