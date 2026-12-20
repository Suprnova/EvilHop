using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that throws pieces of rubble from one place to another.
/// </summary>
/// <remarks>
/// <see cref="GameVersion.Incredibles"/>' version 5 and <see cref="GameVersion.ROTU"/>'s version 8 lay out the
/// launch fields differently: version 5 has
/// <see cref="Physical.IRubbleGeneratorDynamicAsset.MinVelocity"/>,
/// <see cref="Physical.IRubbleGeneratorDynamicAsset.MaxVelocity"/> and whole-number rotation counts, and version 8
/// has launch angles, bounce ratios and fractional rotations.
/// </remarks>
public sealed class RubbleGeneratorDynamicAsset()
    : DynamicAsset(DynamicKind.RubbleGenerator, version: 5), Physical.IRubbleGeneratorDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> or <see cref="AssetType.Group"/> the rubble is
    /// thrown from.
    /// </summary>
    public AssetId SpawnFromId { get; set; }

    /// <summary>
    /// The <see cref="AssetId"/> of the <see cref="AssetType.Marker"/> or <see cref="AssetType.Group"/> the rubble is
    /// thrown to.
    /// </summary>
    public AssetId SpawnToId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played on launch, if any.</summary>
    public AssetId LaunchSoundGroupId { get; set; }

    /// <summary>The <see cref="AssetId"/> of the <see cref="AssetType.SoundGroup"/> played on landing, if any.</summary>
    public AssetId LandSoundGroupId { get; set; }

    /// <summary>The <see cref="AssetId"/>s of the <see cref="AssetType.Model"/>s thrown as rubble.</summary>
    public Collection<AssetId> Models { get; } = [];

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IRubbleGeneratorDynamicAsset Physical => this;

    private uint _generatorFlags;
    uint Physical.IRubbleGeneratorDynamicAsset.GeneratorFlags { get => _generatorFlags; set => _generatorFlags = value; }

    private uint? _overriddenModelCount;
    uint Physical.IRubbleGeneratorDynamicAsset.ModelCount
    {
        get => _overriddenModelCount ?? (uint)Models.Count;
        set => _overriddenModelCount = value == (uint)Models.Count ? null : value;
    }

    private uint? _overriddenModelOffset;
    uint Physical.IRubbleGeneratorDynamicAsset.ModelOffset
    {
        get => _overriddenModelOffset ?? FixedSize(Physical.Version);
        set => _overriddenModelOffset = value == FixedSize(Physical.Version) ? null : value;
    }

    private float _spawnRate;
    float Physical.IRubbleGeneratorDynamicAsset.SpawnRate { get => _spawnRate; set => _spawnRate = value; }

    private uint _spawnLimit;
    uint Physical.IRubbleGeneratorDynamicAsset.SpawnLimit { get => _spawnLimit; set => _spawnLimit = value; }

    private float _minVelocity;
    float Physical.IRubbleGeneratorDynamicAsset.MinVelocity { get => _minVelocity; set => _minVelocity = value; }

    private float _maxVelocity;
    float Physical.IRubbleGeneratorDynamicAsset.MaxVelocity { get => _maxVelocity; set => _maxVelocity = value; }

    private uint _minRotationCount;
    uint Physical.IRubbleGeneratorDynamicAsset.MinRotationCount { get => _minRotationCount; set => _minRotationCount = value; }

    private uint _maxRotationCount;
    uint Physical.IRubbleGeneratorDynamicAsset.MaxRotationCount { get => _maxRotationCount; set => _maxRotationCount = value; }

    private float _minLaunchAngle;
    float Physical.IRubbleGeneratorDynamicAsset.MinLaunchAngle { get => _minLaunchAngle; set => _minLaunchAngle = value; }

    private float _maxLaunchAngle;
    float Physical.IRubbleGeneratorDynamicAsset.MaxLaunchAngle { get => _maxLaunchAngle; set => _maxLaunchAngle = value; }

    private float _minBouncesDistanceRatio;
    float Physical.IRubbleGeneratorDynamicAsset.MinBouncesDistanceRatio { get => _minBouncesDistanceRatio; set => _minBouncesDistanceRatio = value; }

    private float _maxBouncesDistanceRatio;
    float Physical.IRubbleGeneratorDynamicAsset.MaxBouncesDistanceRatio { get => _maxBouncesDistanceRatio; set => _maxBouncesDistanceRatio = value; }

    private float _minRotations;
    float Physical.IRubbleGeneratorDynamicAsset.MinRotations { get => _minRotations; set => _minRotations = value; }

    private float _maxRotations;
    float Physical.IRubbleGeneratorDynamicAsset.MaxRotations { get => _maxRotations; set => _maxRotations = value; }

    private uint _landEffectType;
    uint Physical.IRubbleGeneratorDynamicAsset.LandEffectType { get => _landEffectType; set => _landEffectType = value; }

    private uint _repeatType;
    uint Physical.IRubbleGeneratorDynamicAsset.RepeatType { get => _repeatType; set => _repeatType = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.RubbleGenerator"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 5),
        (GameVersion.ROTU, 8),
    };

    /// <summary>The size of the fields before the model list, where the model list starts.</summary>
    private static uint FixedSize(short version) => version >= 8 ? 68u : 60u;

    internal static void Read(RubbleGeneratorDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        long start = reader.BaseStream.Position;
        reader.ReadUInt32(asset, static (o, v) => o.Physical.GeneratorFlags = v);
        reader.ReadAssetId(asset, static (o, v) => o.SpawnFromId = v);
        reader.ReadAssetId(asset, static (o, v) => o.SpawnToId = v);
        uint modelCount = reader.ReadUInt32(PhysicalPrefix + nameof(asset.Physical.ModelCount));
        reader.ReadUInt32(asset, static (o, v) => o.Physical.ModelOffset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpawnRate = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.SpawnLimit = v);
        if (asset.Physical.Version >= 8)
        {
            reader.ReadSingle(asset, static (o, v) => o.Physical.MinLaunchAngle = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MaxLaunchAngle = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MinBouncesDistanceRatio = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MaxBouncesDistanceRatio = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MinRotations = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MaxRotations = v);
        }
        else
        {
            reader.ReadSingle(asset, static (o, v) => o.Physical.MinVelocity = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.MaxVelocity = v);
            reader.ReadUInt32(asset, static (o, v) => o.Physical.MinRotationCount = v);
            reader.ReadUInt32(asset, static (o, v) => o.Physical.MaxRotationCount = v);
        }

        reader.ReadUInt32(asset, static (o, v) => o.Physical.LandEffectType = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.RepeatType = v);
        reader.ReadAssetId(asset, static (o, v) => o.LaunchSoundGroupId = v);
        reader.ReadAssetId(asset, static (o, v) => o.LandSoundGroupId = v);

        // a model list stored anywhere but straight after these fields stays in the unparsed tail
        if (asset.Physical.ModelOffset != reader.BaseStream.Position - start)
        {
            asset.Physical.ModelCount = modelCount;
            return;
        }

        for (uint i = 0; i < modelCount; i++)
            asset.Models.Add(reader.Element(nameof(asset.Models), (int)i).ReadAssetId());
        asset.Physical.ModelCount = (uint)asset.Models.Count;
    }

    internal static void Write(RubbleGeneratorDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.GeneratorFlags);
        writer.Write(asset.SpawnFromId);
        writer.Write(asset.SpawnToId);
        writer.Write(asset.Physical.ModelCount);
        writer.Write(asset.Physical.ModelOffset);
        writer.Write(asset.Physical.SpawnRate);
        writer.Write(asset.Physical.SpawnLimit);
        if (asset.Physical.Version >= 8)
        {
            writer.Write(asset.Physical.MinLaunchAngle);
            writer.Write(asset.Physical.MaxLaunchAngle);
            writer.Write(asset.Physical.MinBouncesDistanceRatio);
            writer.Write(asset.Physical.MaxBouncesDistanceRatio);
            writer.Write(asset.Physical.MinRotations);
            writer.Write(asset.Physical.MaxRotations);
        }
        else
        {
            writer.Write(asset.Physical.MinVelocity);
            writer.Write(asset.Physical.MaxVelocity);
            writer.Write(asset.Physical.MinRotationCount);
            writer.Write(asset.Physical.MaxRotationCount);
        }

        writer.Write(asset.Physical.LandEffectType);
        writer.Write(asset.Physical.RepeatType);
        writer.Write(asset.LaunchSoundGroupId);
        writer.Write(asset.LandSoundGroupId);
        foreach (var model in asset.Models)
            writer.Write(model);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="RubbleGeneratorDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IRubbleGeneratorDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        uint GeneratorFlags { get; set; }

        /// <summary>The number of <see cref="RubbleGeneratorDynamicAsset.Models"/>.</summary>
        uint ModelCount { get; set; }

        /// <summary>
        /// Where <see cref="RubbleGeneratorDynamicAsset.Models"/> start, in bytes from the start of the kind's
        /// fields.
        /// </summary>
        uint ModelOffset { get; set; }

        /// <summary>Unknown. Named <c>spawnRate</c> in the game's source.</summary>
        float SpawnRate { get; set; }

        /// <summary>Unknown. Named <c>spawnLimit</c> in the game's source.</summary>
        uint SpawnLimit { get; set; }

        /// <summary>Unknown. Named <c>minVelocity</c> in the game's source.</summary>
        /// <remarks>Only present before version 8.</remarks>
        float MinVelocity { get; set; }

        /// <summary>Unknown. Named <c>maxVelocity</c> in the game's source.</summary>
        /// <remarks>Only present before version 8.</remarks>
        float MaxVelocity { get; set; }

        /// <summary>Unknown. Named <c>minRotations</c> in the game's source.</summary>
        /// <remarks>Only present before version 8, where <see cref="MinRotations"/> replaces it.</remarks>
        uint MinRotationCount { get; set; }

        /// <summary>Unknown. Named <c>maxRotations</c> in the game's source.</summary>
        /// <remarks>Only present before version 8, where <see cref="MaxRotations"/> replaces it.</remarks>
        uint MaxRotationCount { get; set; }

        /// <summary>Unknown. Named <c>minLaunchAngle</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MinLaunchAngle { get; set; }

        /// <summary>Unknown. Named <c>maxLaunchAngle</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MaxLaunchAngle { get; set; }

        /// <summary>Unknown. Named <c>minBouncesDistRatio</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MinBouncesDistanceRatio { get; set; }

        /// <summary>Unknown. Named <c>maxBouncesDistRatio</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MaxBouncesDistanceRatio { get; set; }

        /// <summary>Unknown. Named <c>minRotations</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MinRotations { get; set; }

        /// <summary>Unknown. Named <c>maxRotations</c> in the game's source.</summary>
        /// <remarks>Only present from version 8.</remarks>
        float MaxRotations { get; set; }

        /// <summary>Unknown. Named <c>landEffectType</c> in the game's source.</summary>
        uint LandEffectType { get; set; }

        /// <summary>Unknown. Named <c>repeatType</c> in the game's source.</summary>
        uint RepeatType { get; set; }
    }
}
