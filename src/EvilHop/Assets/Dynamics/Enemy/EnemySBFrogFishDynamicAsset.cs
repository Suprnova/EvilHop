using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for the Frogfish boss.
/// </summary>
public sealed class EnemySBFrogFishDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBFrogFish, version: 2), Physical.IEnemySBFrogFishDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBFrogFishDynamicAsset Physical => this;

    private uint _unknown1;
    uint Physical.IEnemySBFrogFishDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBFrogFish"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 2),
    };

    internal static void Read(EnemySBFrogFishDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
    }

    internal static void Write(EnemySBFrogFishDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.Physical.Unknown1);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBFrogFishDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBFrogFishDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }
    }
}
