using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that plays an animation and a sound on an NPC.
/// </summary>
public sealed class NPCNPCCustomAVDynamicAsset()
    : DynamicAsset(DynamicKind.NPCNPCCustomAV, version: 4), Physical.INPCNPCCustomAVDynamicAsset
{
    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.INPCNPCCustomAVDynamicAsset Physical => this;

    private uint _animationId;
    uint Physical.INPCNPCCustomAVDynamicAsset.AnimationId { get => _animationId; set => _animationId = value; }

    private float _animationDelay;
    float Physical.INPCNPCCustomAVDynamicAsset.AnimationDelay { get => _animationDelay; set => _animationDelay = value; }

    private AssetId _soundGroupId;
    AssetId Physical.INPCNPCCustomAVDynamicAsset.SoundGroupId { get => _soundGroupId; set => _soundGroupId = value; }

    private float _soundDelay;
    float Physical.INPCNPCCustomAVDynamicAsset.SoundDelay { get => _soundDelay; set => _soundDelay = value; }

    private byte _waitOnSound;
    byte Physical.INPCNPCCustomAVDynamicAsset.WaitOnSound { get => _waitOnSound; set => _waitOnSound = value; }

    private float _loopTime;
    float Physical.INPCNPCCustomAVDynamicAsset.LoopTime { get => _loopTime; set => _loopTime = value; }

    private AssetId _faceTargetId;
    AssetId Physical.INPCNPCCustomAVDynamicAsset.FaceTargetId { get => _faceTargetId; set => _faceTargetId = value; }

    private float _animationBlendTime;
    float Physical.INPCNPCCustomAVDynamicAsset.AnimationBlendTime { get => _animationBlendTime; set => _animationBlendTime = value; }

    private float _speedMin;
    float Physical.INPCNPCCustomAVDynamicAsset.SpeedMin { get => _speedMin; set => _speedMin = value; }

    private float _speedMax;
    float Physical.INPCNPCCustomAVDynamicAsset.SpeedMax { get => _speedMax; set => _speedMax = value; }

    private byte _randomStartTime;
    byte Physical.INPCNPCCustomAVDynamicAsset.RandomStartTime { get => _randomStartTime; set => _randomStartTime = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.NPCNPCCustomAV"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.ROTU, 4),
    };

    internal static void Read(NPCNPCCustomAVDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadUInt32(asset, static (o, v) => o.Physical.AnimationId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AnimationDelay = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.SoundGroupId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SoundDelay = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.WaitOnSound = v);
        reader.SkipPadding(3); // always zero
        reader.ReadSingle(asset, static (o, v) => o.Physical.LoopTime = v);
        reader.ReadAssetId(asset, static (o, v) => o.Physical.FaceTargetId = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.AnimationBlendTime = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpeedMin = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.SpeedMax = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.RandomStartTime = v);
        reader.SkipPadding(3); // always zero
    }

    internal static void Write(NPCNPCCustomAVDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.Physical.AnimationId);
        writer.Write(asset.Physical.AnimationDelay);
        writer.Write(asset.Physical.SoundGroupId);
        writer.Write(asset.Physical.SoundDelay);
        writer.Write(asset.Physical.WaitOnSound);
        writer.WriteZeros(3); // padding
        writer.Write(asset.Physical.LoopTime);
        writer.Write(asset.Physical.FaceTargetId);
        writer.Write(asset.Physical.AnimationBlendTime);
        writer.Write(asset.Physical.SpeedMin);
        writer.Write(asset.Physical.SpeedMax);
        writer.Write(asset.Physical.RandomStartTime);
        writer.WriteZeros(3); // padding
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="NPCNPCCustomAVDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface INPCNPCCustomAVDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>animID</c> in the game's source.</summary>
        uint AnimationId { get; set; }

        /// <summary>Unknown. Named <c>animDelay</c> in the game's source.</summary>
        float AnimationDelay { get; set; }

        /// <summary>Unknown. Named <c>soundGroupID</c> in the game's source.</summary>
        AssetId SoundGroupId { get; set; }

        /// <summary>Unknown. Named <c>soundDelay</c> in the game's source.</summary>
        float SoundDelay { get; set; }

        /// <summary>Unknown. Named <c>waitOnSound</c> in the game's source.</summary>
        byte WaitOnSound { get; set; }

        /// <summary>Unknown. Named <c>loopTime</c> in the game's source.</summary>
        float LoopTime { get; set; }

        /// <summary>Unknown. Named <c>faceTargetID</c> in the game's source.</summary>
        AssetId FaceTargetId { get; set; }

        /// <summary>Unknown. Named <c>animBlendTime</c> in the game's source.</summary>
        float AnimationBlendTime { get; set; }

        /// <summary>Unknown. Named <c>speedMin</c> in the game's source.</summary>
        float SpeedMin { get; set; }

        /// <summary>Unknown. Named <c>speedMax</c> in the game's source.</summary>
        float SpeedMax { get; set; }

        /// <summary>Unknown. Named <c>randomStartTime</c> in the game's source.</summary>
        byte RandomStartTime { get; set; }
    }
}
