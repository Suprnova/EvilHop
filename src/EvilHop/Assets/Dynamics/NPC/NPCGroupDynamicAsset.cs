using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that groups NPCs, limiting how many of them attack at once.
/// </summary>
public sealed class NPCGroupDynamicAsset()
    : DynamicAsset(DynamicKind.NPCGroup, version: 1), Physical.INPCGroupDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.INPCGroupDynamicAsset Physical => this;

    private int _maxAttackers;
    int Physical.INPCGroupDynamicAsset.MaxAttackers { get => _maxAttackers; set => _maxAttackers = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.NPCGroup"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
    };

    internal static void Read(NPCGroupDynamicAsset asset, EndianReader reader, FormatProfile _) =>
        reader.ReadInt32(asset, static (o, v) => o.Physical.MaxAttackers = v);

    internal static void Write(NPCGroupDynamicAsset asset, EndianWriter writer, FormatProfile _) =>
        writer.Write(asset.Physical.MaxAttackers);
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="NPCGroupDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface INPCGroupDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>max_attackers</c> in the game's source.</summary>
        int MaxAttackers { get; set; }
    }
}
