using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// An <see cref="EnemySBDynamicAsset"/> for Mindy, or SpongeBob or Patrick as a character the player
/// talks to.
/// </summary>
public sealed class EnemySBMindyDynamicAsset()
    : EnemySBDynamicAsset(DynamicKind.EnemySBMindy, version: 3), Physical.IEnemySBMindyDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="TaskBoxDynamicAsset"/> the character runs.</summary>
    public AssetId TaskBoxId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="DynamicKind.TextBox"/> the character speaks through,
    /// if any.
    /// </summary>
    public AssetId TextBoxId { get; set; }

    /// <summary>The <see cref="AssetId"/> of a second <see cref="TaskBoxDynamicAsset"/>, if any.</summary>
    public AssetId SecondaryTaskBoxId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IEnemySBMindyDynamicAsset Physical => this;

    private float _clamOpenDistance;
    float Physical.IEnemySBMindyDynamicAsset.ClamOpenDistance { get => _clamOpenDistance; set => _clamOpenDistance = value; }

    private float _clamCloseDistance;
    float Physical.IEnemySBMindyDynamicAsset.ClamCloseDistance { get => _clamCloseDistance; set => _clamCloseDistance = value; }

    private int _primaryCharacter;
    int Physical.IEnemySBMindyDynamicAsset.PrimaryCharacter { get => _primaryCharacter; set => _primaryCharacter = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.EnemySBMindy"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 3),
    };

    internal static void Read(EnemySBMindyDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        ReadEntity(asset, reader, profile);
        reader.ReadAssetId(asset, static (o, v) => o.TaskBoxId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ClamOpenDistance = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.ClamCloseDistance = v);
        reader.ReadAssetId(asset, static (o, v) => o.TextBoxId = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.PrimaryCharacter = v);
        reader.ReadAssetId(asset, static (o, v) => o.SecondaryTaskBoxId = v);
    }

    internal static void Write(EnemySBMindyDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        WriteEntity(asset, writer, profile);
        writer.Write(asset.TaskBoxId);
        writer.Write(asset.Physical.ClamOpenDistance);
        writer.Write(asset.Physical.ClamCloseDistance);
        writer.Write(asset.TextBoxId);
        writer.Write(asset.Physical.PrimaryCharacter);
        writer.Write(asset.SecondaryTaskBoxId);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="EnemySBMindyDynamicAsset"/>'s
    /// underlying values.
    /// </summary>
    public interface IEnemySBMindyDynamicAsset : IEnemySBDynamicAsset
    {
        /// <summary>Unknown. Named <c>clamOpenDistance</c> in the game's source.</summary>
        float ClamOpenDistance { get; set; }

        /// <summary>Unknown. Named <c>clamCloseDistance</c> in the game's source.</summary>
        float ClamCloseDistance { get; set; }

        /// <summary>Unknown. Named <c>primaryCharacter</c> in the game's source.</summary>
        int PrimaryCharacter { get; set; }
    }
}
