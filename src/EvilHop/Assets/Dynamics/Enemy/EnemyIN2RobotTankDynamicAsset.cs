using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyIN2DynamicAsset"/> of the <c>Enemy:IN2:RobotTank</c> kind.
/// </summary>
public sealed class EnemyIN2RobotTankDynamicAsset()
    : EnemyIN2DynamicAsset(DynamicKind.EnemyIN2RobotTank, version: 1), Physical.IEnemyIN2RobotTankDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyIN2RobotTankDynamicAsset Physical => this;

    private uint _unknown;
    uint Physical.IEnemyIN2RobotTankDynamicAsset.Unknown { get => _unknown; set => _unknown = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyIN2RobotTank"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EnemyIN2RobotTankDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEnemy(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown = v);
    }

    internal static void Write(EnemyIN2RobotTankDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEnemy(asset, writer, profile);
        writer.Write(asset.Physical.Unknown);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyIN2RobotTankDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyIN2RobotTankDynamicAsset : IEnemyIN2DynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown { get; set; }
    }
}
