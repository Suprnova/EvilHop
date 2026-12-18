using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyIN2DynamicAsset"/> of the <c>Enemy:IN2:Shooter</c> kind.
/// </summary>
public sealed class EnemyIN2ShooterDynamicAsset()
    : EnemyIN2DynamicAsset(DynamicKind.EnemyIN2Shooter, version: 1), Physical.IEnemyIN2ShooterDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyIN2ShooterDynamicAsset Physical => this;

    private uint _unknown;
    uint Physical.IEnemyIN2ShooterDynamicAsset.Unknown { get => _unknown; set => _unknown = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemyIN2Shooter"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 1),
    };

    internal static void Read(EnemyIN2ShooterDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEnemy(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown = v);
    }

    internal static void Write(EnemyIN2ShooterDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEnemy(asset, writer, profile);
        writer.Write(asset.Physical.Unknown);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyIN2ShooterDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyIN2ShooterDynamicAsset : IEnemyIN2DynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown { get; set; }
    }
}
