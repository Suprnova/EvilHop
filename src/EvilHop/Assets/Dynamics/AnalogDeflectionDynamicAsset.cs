using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that reads how far an analog stick is pushed along an axis.
/// </summary>
public sealed class AnalogDeflectionDynamicAsset()
    : DynamicAsset(DynamicKind.AnalogDeflection, version: 1), Physical.IAnalogDeflectionDynamicAsset
{
    /// <summary>The number of slots in <see cref="OutputIds"/>.</summary>
    public const int OutputSlots = 2;

    /// <summary>
    /// The <see cref="AssetId"/>s of the two dynamics the input feeds. An unused slot is <see cref="AssetId.None"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The assigned value's length isn't 2.</exception>
    public ImmutableArray<AssetId> OutputIds
    {
        get;
        set => field = value.Length == OutputSlots
            ? value
            : throw new ArgumentException($"{nameof(OutputIds)} must contain exactly {OutputSlots} elements.", nameof(value));
    } = [.. new AssetId[OutputSlots]];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IAnalogDeflectionDynamicAsset Physical => this;

    private uint _stick;
    uint Physical.IAnalogDeflectionDynamicAsset.Stick { get => _stick; set => _stick = value; }

    private uint _axis;
    uint Physical.IAnalogDeflectionDynamicAsset.Axis { get => _axis; set => _axis = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.AnalogDeflection"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Ratatouille, 1),
    };

    internal static void Read(AnalogDeflectionDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Stick = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.Axis = v);
        asset.OutputIds = [.. Enumerable.Range(0, OutputSlots).Select(i => reader.Element(nameof(asset.OutputIds), i).ReadAssetId())];
    }

    internal static void Write(AnalogDeflectionDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Stick);
        writer.Write(asset.Physical.Axis);
        foreach (var id in asset.OutputIds)
            writer.Write(id);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="AnalogDeflectionDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IAnalogDeflectionDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>stick</c> in the game's source.</summary>
        uint Stick { get; set; }

        /// <summary>Unknown. Named <c>axis</c> in the game's source.</summary>
        uint Axis { get; set; }
    }
}
