using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemyRATSDynamicAsset"/> that places a swarm, with the fields both swarm kinds have.
/// </summary>
/// <param name="kind">The <see cref="DynamicAsset.Kind"/> of the swarm.</param>
/// <param name="version">The <see cref="Physical.IDynamicAsset.Version"/> a new instance is written with.</param>
public abstract class EnemyRATSSwarmDynamicAsset(DynamicKind kind, short version)
    : EnemyRATSDynamicAsset(kind, version), Physical.IEnemyRATSSwarmDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the asset that attracts the swarm, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId AttractorId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the asset that repels the swarm, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId RepellerId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> the swarm loops, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId LoopSoundId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the sound the swarm plays now and then, if any.</summary>
    /// TODO: the name is IndustrialPark's; validate against the game.
    public AssetId OneShotSoundId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemyRATSSwarmDynamicAsset Physical => this;

    private int _memberCount;
    int Physical.IEnemyRATSSwarmDynamicAsset.MemberCount { get => _memberCount; set => _memberCount = value; }

    private float _spawnRadius;
    float Physical.IEnemyRATSSwarmDynamicAsset.SpawnRadius { get => _spawnRadius; set => _spawnRadius = value; }

    private uint _swarmFlags;
    uint Physical.IEnemyRATSSwarmDynamicAsset.SwarmFlags { get => _swarmFlags; set => _swarmFlags = value; }

    private float _oneShotSoundMinTime;
    float Physical.IEnemyRATSSwarmDynamicAsset.OneShotSoundMinTime { get => _oneShotSoundMinTime; set => _oneShotSoundMinTime = value; }

    private float _oneShotSoundMaxTime;
    float Physical.IEnemyRATSSwarmDynamicAsset.OneShotSoundMaxTime { get => _oneShotSoundMaxTime; set => _oneShotSoundMaxTime = value; }

    /// <summary>Reads the enemy's fields and the ones every swarm has.</summary>
    internal static void ReadSwarm(EnemyRATSSwarmDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEnemy(asset, reader, profile);
        reader.ReadInt32(asset, static (o, v) => o.Physical.MemberCount = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpawnRadius = v);
        reader.ReadAssetId(asset, static (o, v) => o.AttractorId = v);
        reader.ReadAssetId(asset, static (o, v) => o.RepellerId = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SwarmFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.LoopSoundId = v);
        reader.ReadAssetId(asset, static (o, v) => o.OneShotSoundId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OneShotSoundMinTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OneShotSoundMaxTime = v);
    }

    /// <summary>Writes what <see cref="ReadSwarm"/> reads.</summary>
    internal static void WriteSwarm(EnemyRATSSwarmDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEnemy(asset, writer, profile);
        writer.Write(asset.Physical.MemberCount);
        writer.Write(asset.Physical.SpawnRadius);
        writer.Write(asset.AttractorId);
        writer.Write(asset.RepellerId);
        writer.Write(asset.Physical.SwarmFlags);
        writer.Write(asset.LoopSoundId);
        writer.Write(asset.OneShotSoundId);
        writer.Write(asset.Physical.OneShotSoundMinTime);
        writer.Write(asset.Physical.OneShotSoundMaxTime);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemyRATSSwarmDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IEnemyRATSSwarmDynamicAsset : IEnemyRATSDynamicAsset
    {
        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it MemberNumber; validate against the game.
        int MemberCount { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it SpawnRadius; validate against the game.
        float SpawnRadius { get; set; }

        /// <summary>Unknown.</summary>
        uint SwarmFlags { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it OneShotSoundMinTime; validate against the game.
        float OneShotSoundMinTime { get; set; }

        /// <summary>Unknown.</summary>
        /// TODO: IndustrialPark names it OneShotSoundMaxTime; validate against the game.
        float OneShotSoundMaxTime { get; set; }
    }
}
