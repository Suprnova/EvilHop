using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for a Bucket-O-Tron, which spawns enemies.
/// </summary>
public sealed class EnemySBBucketOTronDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBBucketOTron, version: 4), Physical.IEnemySBBucketOTronDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Group"/> of enemies it spawns, with the
    /// move points they use.
    /// </summary>
    public AssetId SpawnGroupId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBBucketOTronDynamicAsset Physical => this;

    private BucketSpawnMode _spawnMode;
    BucketSpawnMode Physical.IEnemySBBucketOTronDynamicAsset.SpawnMode { get => _spawnMode; set => _spawnMode = value; }

    private float _spawnDelay;
    float Physical.IEnemySBBucketOTronDynamicAsset.SpawnDelay { get => _spawnDelay; set => _spawnDelay = value; }

    private int _bucketFlags;
    int Physical.IEnemySBBucketOTronDynamicAsset.BucketFlags { get => _bucketFlags; set => _bucketFlags = value; }

    private int _maxSpawn;
    int Physical.IEnemySBBucketOTronDynamicAsset.MaxSpawn { get => _maxSpawn; set => _maxSpawn = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBBucketOTron"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 4),
    };

    internal static void Read(EnemySBBucketOTronDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.SpawnGroupId = v);
        reader.ReadInt32(asset, static (EnemySBBucketOTronDynamicAsset o, BucketSpawnMode v) => o.Physical.SpawnMode = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpawnDelay = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.BucketFlags = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.MaxSpawn = v);
    }

    internal static void Write(EnemySBBucketOTronDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.SpawnGroupId);
        writer.Write((int)asset.Physical.SpawnMode);
        writer.Write(asset.Physical.SpawnDelay);
        writer.Write(asset.Physical.BucketFlags);
        writer.Write(asset.Physical.MaxSpawn);
    }

    /// <summary>
    /// How a <see cref="EnemySBBucketOTronDynamicAsset"/> schedules its spawns (<c>en_spawnmode</c>).
    /// </summary>
    public enum BucketSpawnMode : int
    {
        /// <summary><c>NME_SPAWNMODE_CONTINUOUS</c>.</summary>
        Continuous = 0,
        /// <summary><c>NME_SPAWNMODE_WAVES</c>.</summary>
        Waves = 1,
        /// <summary><c>NME_SPAWNMODE_AMBUSHWAVE</c>.</summary>
        AmbushWave = 2,
        /// <summary><c>NME_SPAWNMODE_AMBUSHCONT</c>.</summary>
        AmbushContinuous = 3,
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBBucketOTronDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBBucketOTronDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown. Named <c>spawnMode</c> in the game's source.</summary>
        EnemySBBucketOTronDynamicAsset.BucketSpawnMode SpawnMode { get; set; }

        /// <summary>Unknown. Named <c>spawnDelay</c> in the game's source.</summary>
        float SpawnDelay { get; set; }

        /// <summary>Unknown. Named <c>flg_buckass</c> in the game's source.</summary>
        int BucketFlags { get; set; }

        /// <summary>Unknown. Named <c>maxSpawn</c> in the game's source.</summary>
        int MaxSpawn { get; set; }
    }
}
