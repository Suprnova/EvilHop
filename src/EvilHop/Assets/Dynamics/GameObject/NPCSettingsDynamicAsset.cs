using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that holds settings for the NPCs that use it.
/// </summary>
public sealed class NPCSettingsDynamicAsset()
    : DynamicAsset(DynamicKind.NPCSettings, version: 2), Physical.INPCSettingsDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.INPCSettingsDynamicAsset Physical => this;

    private uint _basisType;
    uint Physical.INPCSettingsDynamicAsset.BasisType { get => _basisType; set => _basisType = value; }

    private byte _allowDetect;
    byte Physical.INPCSettingsDynamicAsset.AllowDetect { get => _allowDetect; set => _allowDetect = value; }

    private byte _allowPatrol;
    byte Physical.INPCSettingsDynamicAsset.AllowPatrol { get => _allowPatrol; set => _allowPatrol = value; }

    private byte _allowWander;
    byte Physical.INPCSettingsDynamicAsset.AllowWander { get => _allowWander; set => _allowWander = value; }

    private byte _reduceCollide;
    byte Physical.INPCSettingsDynamicAsset.ReduceCollide { get => _reduceCollide; set => _reduceCollide = value; }

    private byte _useNavSplines;
    byte Physical.INPCSettingsDynamicAsset.UseNavSplines { get => _useNavSplines; set => _useNavSplines = value; }

    private byte _allowChase;
    byte Physical.INPCSettingsDynamicAsset.AllowChase { get => _allowChase; set => _allowChase = value; }

    private byte _allowAttack;
    byte Physical.INPCSettingsDynamicAsset.AllowAttack { get => _allowAttack; set => _allowAttack = value; }

    private byte _assumeLineOfSight;
    byte Physical.INPCSettingsDynamicAsset.AssumeLineOfSight { get => _assumeLineOfSight; set => _assumeLineOfSight = value; }

    private byte _assumeFieldOfView;
    byte Physical.INPCSettingsDynamicAsset.AssumeFieldOfView { get => _assumeFieldOfView; set => _assumeFieldOfView = value; }

    private uint _duploWaveMode;
    uint Physical.INPCSettingsDynamicAsset.DuploWaveMode { get => _duploWaveMode; set => _duploWaveMode = value; }

    private float _duploSpawnDelay;
    float Physical.INPCSettingsDynamicAsset.DuploSpawnDelay { get => _duploSpawnDelay; set => _duploSpawnDelay = value; }

    private int _duploSpawnLifeMax;
    int Physical.INPCSettingsDynamicAsset.DuploSpawnLifeMax { get => _duploSpawnLifeMax; set => _duploSpawnLifeMax = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.NPCSettings"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 2),
    };

    internal static void Read(NPCSettingsDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.BasisType = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AllowDetect = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AllowPatrol = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AllowWander = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.ReduceCollide = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.UseNavSplines = v);
        reader.SkipPadding(3); // always zero
        reader.ReadByte(asset, static (o, v) => o.Physical.AllowChase = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AllowAttack = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AssumeLineOfSight = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.AssumeFieldOfView = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.DuploWaveMode = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.DuploSpawnDelay = v);
        reader.ReadInt32(asset, static (o, v) => o.Physical.DuploSpawnLifeMax = v);
    }

    internal static void Write(NPCSettingsDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.BasisType);
        writer.Write(asset.Physical.AllowDetect);
        writer.Write(asset.Physical.AllowPatrol);
        writer.Write(asset.Physical.AllowWander);
        writer.Write(asset.Physical.ReduceCollide);
        writer.Write(asset.Physical.UseNavSplines);
        writer.WriteZeros(3); // padding
        writer.Write(asset.Physical.AllowChase);
        writer.Write(asset.Physical.AllowAttack);
        writer.Write(asset.Physical.AssumeLineOfSight);
        writer.Write(asset.Physical.AssumeFieldOfView);
        writer.Write(asset.Physical.DuploWaveMode);
        writer.Write(asset.Physical.DuploSpawnDelay);
        writer.Write(asset.Physical.DuploSpawnLifeMax);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="NPCSettingsDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface INPCSettingsDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>basisType</c> in the game's source.</summary>
        uint BasisType { get; set; }

        /// <summary>Unknown. Named <c>allowDetect</c> in the game's source.</summary>
        byte AllowDetect { get; set; }

        /// <summary>Unknown. Named <c>allowPatrol</c> in the game's source.</summary>
        byte AllowPatrol { get; set; }

        /// <summary>Unknown. Named <c>allowWander</c> in the game's source.</summary>
        byte AllowWander { get; set; }

        /// <summary>Unknown. Named <c>reduceCollide</c> in the game's source.</summary>
        byte ReduceCollide { get; set; }

        /// <summary>Unknown. Named <c>useNavSplines</c> in the game's source.</summary>
        byte UseNavSplines { get; set; }

        /// <summary>Unknown. Named <c>allowChase</c> in the game's source.</summary>
        byte AllowChase { get; set; }

        /// <summary>Unknown. Named <c>allowAttack</c> in the game's source.</summary>
        byte AllowAttack { get; set; }

        /// <summary>Unknown. Named <c>assumeLOS</c> in the game's source.</summary>
        byte AssumeLineOfSight { get; set; }

        /// <summary>Unknown. Named <c>assumeFOV</c> in the game's source.</summary>
        byte AssumeFieldOfView { get; set; }

        /// <summary>Unknown. Named <c>duploWaveMode</c> in the game's source.</summary>
        uint DuploWaveMode { get; set; }

        /// <summary>Unknown. Named <c>duploSpawnDelay</c> in the game's source.</summary>
        float DuploSpawnDelay { get; set; }

        /// <summary>Unknown. Named <c>duploSpawnLifeMax</c> in the game's source.</summary>
        int DuploSpawnLifeMax { get; set; }
    }
}
