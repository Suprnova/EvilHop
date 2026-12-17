using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for the King Neptune boss.
/// </summary>
public sealed class EnemySBNeptuneDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBNeptune, version: 4), Physical.IEnemySBNeptuneDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBNeptuneDynamicAsset Physical => this;

    private uint _unknown1;
    uint Physical.IEnemySBNeptuneDynamicAsset.Unknown1 { get => _unknown1; set => _unknown1 = value; }

    private uint _unknown2;
    uint Physical.IEnemySBNeptuneDynamicAsset.Unknown2 { get => _unknown2; set => _unknown2 = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBNeptune"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 4),
    };

    internal static void Read(EnemySBNeptuneDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown1 = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Unknown2 = v);
    }

    internal static void Write(EnemySBNeptuneDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.Physical.Unknown1);
        writer.Write(asset.Physical.Unknown2);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBNeptuneDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBNeptuneDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown.</summary>
        uint Unknown1 { get; set; }

        /// <summary>Unknown.</summary>
        uint Unknown2 { get; set; }
    }
}
