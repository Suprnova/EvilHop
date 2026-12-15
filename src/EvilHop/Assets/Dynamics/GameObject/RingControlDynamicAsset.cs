using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that controls a sequence of <see cref="DynamicKind.Ring"/> assets.
/// </summary>
public sealed class RingControlDynamicAsset() : DynamicAsset(DynamicKind.RingControl, version: 3), Physical.IRingControlDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/>s of the <see cref="DynamicKind.Ring"/> assets controlled by this
    /// ring control.
    /// </summary>
    public Collection<AssetId> Rings { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IRingControlDynamicAsset Physical => this;

    private int _player;
    int Physical.IRingControlDynamicAsset.Player { get => _player; set => _player = value; }

    private AssetId _modelForRings;
    AssetId Physical.IRingControlDynamicAsset.ModelForRings { get => _modelForRings; set => _modelForRings = value; }

    private float _defaultWarningTime;
    float Physical.IRingControlDynamicAsset.DefaultWarningTime { get => _defaultWarningTime; set => _defaultWarningTime = value; }

    private uint? _overriddenRingCount;
    uint Physical.IRingControlDynamicAsset.RingCount
    {
        get => _overriddenRingCount ?? (uint)Rings.Count;
        set => _overriddenRingCount = value == (uint)Rings.Count ? null : value;
    }

    private uint _notUsedOffset = 0x28;
    uint Physical.IRingControlDynamicAsset.NotUsedOffset { get => _notUsedOffset; set => _notUsedOffset = value; }

    private ImmutableArray<AssetId> _sounds = [AssetId.None, AssetId.None, AssetId.None, AssetId.None];
    ImmutableArray<AssetId> Physical.IRingControlDynamicAsset.Sounds
    {
        get => _sounds;
        set => _sounds = value.Length == 4
            ? value
            : throw new ArgumentException($"{nameof(Assets.Physical.IRingControlDynamicAsset.Sounds)} must contain exactly 4 elements.", nameof(value));
    }

    private uint _numNextRingsToShow;
    uint Physical.IRingControlDynamicAsset.NumNextRingsToShow { get => _numNextRingsToShow; set => _numNextRingsToShow = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.RingControl"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.TSSM, 3),
    };

    internal static void Read(RingControlDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadInt32(asset, static (o, v) => o.Physical.Player = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.ModelForRings = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DefaultWarningTime = v);
        uint ringCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.RingCount));
        reader.ReadUInt32(asset, static (o, v) => o.Physical.NotUsedOffset = v);
        asset.Physical.Sounds =
        [
            reader.ReadAssetId($"{PhysicalPrefix}{nameof(asset.Physical.Sounds)}[0]"),
            reader.ReadAssetId($"{PhysicalPrefix}{nameof(asset.Physical.Sounds)}[1]"),
            reader.ReadAssetId($"{PhysicalPrefix}{nameof(asset.Physical.Sounds)}[2]"),
            reader.ReadAssetId($"{PhysicalPrefix}{nameof(asset.Physical.Sounds)}[3]"),
        ];
        reader.ReadUInt32(asset, static (o, v) => o.Physical.NumNextRingsToShow = v);

        for (uint i = 0; i < ringCount; i++)
            asset.Rings.Add(reader.Element(nameof(asset.Rings), (int)i).ReadAssetId());
        asset.Physical.RingCount = (uint)asset.Rings.Count;
    }

    internal static void Write(RingControlDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.Player);
        writer.Write(asset.Physical.ModelForRings);
        writer.Write(asset.Physical.DefaultWarningTime);
        writer.Write(asset.Physical.RingCount);
        writer.Write(asset.Physical.NotUsedOffset);
        foreach (var sound in asset.Physical.Sounds)
            writer.Write(sound);
        writer.Write(asset.Physical.NumNextRingsToShow);

        foreach (var ring in asset.Rings)
            writer.Write(ring);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="RingControlDynamicAsset"/>'s underlying
    /// values.
    /// </summary>
    public interface IRingControlDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>player</c> in the game's source.</summary>
        int Player { get; set; }

        /// <summary>Unknown. Named <c>modelForRings</c> in the game's source.</summary>
        AssetId ModelForRings { get; set; }

        /// <summary>Unknown. Named <c>defaultWarningTime</c> in the game's source.</summary>
        float DefaultWarningTime { get; set; }

        /// <summary>
        /// The number of rings in <see cref="RingControlDynamicAsset.Rings"/>, or an explicit
        /// override written in its place.
        /// </summary>
        uint RingCount { get; set; }

        /// <summary>Unknown. Named <c>notUsedOffset</c> in the game's source.</summary>
        uint NotUsedOffset { get; set; }

        /// <summary>Unknown. Named <c>sounds</c> in the game's source. Always exactly 4 elements.</summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 4.</exception>
        ImmutableArray<AssetId> Sounds { get; set; }

        /// <summary>Unknown. Named <c>numNextRingsToShow</c> in the game's source.</summary>
        uint NumNextRingsToShow { get; set; }
    }
}
