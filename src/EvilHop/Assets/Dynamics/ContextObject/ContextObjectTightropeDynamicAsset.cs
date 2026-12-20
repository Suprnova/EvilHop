using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that makes a spline a tightrope the player can walk.
/// </summary>
public sealed class ContextObjectTightropeDynamicAsset()
    : DynamicAsset(DynamicKind.ContextObjectTightrope, version: 3), Physical.IContextObjectTightropeDynamicAsset
{
    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.Spline"/> the tightrope follows.</summary>
    public AssetId CurveId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IContextObjectTightropeDynamicAsset Physical => this;

    private AssetId _objectId;
    AssetId Physical.IContextObjectTightropeDynamicAsset.ObjectId { get => _objectId; set => _objectId = value; }

    private byte _fallBelow;
    byte Physical.IContextObjectTightropeDynamicAsset.FallBelow { get => _fallBelow; set => _fallBelow = value; }

    private byte _tightropeFlags;
    byte Physical.IContextObjectTightropeDynamicAsset.TightropeFlags { get => _tightropeFlags; set => _tightropeFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.ContextObjectTightrope"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 3),
    };

    internal static void Read(ContextObjectTightropeDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.CurveId = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ObjectId = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.FallBelow = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.TightropeFlags = v);
        reader.SkipPadding(2); // always zero
    }

    internal static void Write(ContextObjectTightropeDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.CurveId);
        writer.Write(asset.Physical.ObjectId);
        writer.Write(asset.Physical.FallBelow);
        writer.Write(asset.Physical.TightropeFlags);
        writer.WriteZeros(2); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="ContextObjectTightropeDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IContextObjectTightropeDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>objectID</c> in the game's source.</summary>
        AssetId ObjectId { get; set; }

        /// <summary>Unknown. Named <c>fallBelow</c> in the game's source.</summary>
        byte FallBelow { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        byte TightropeFlags { get; set; }
    }
}
