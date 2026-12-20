using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that lets the player hang from and swing an object.
/// </summary>
public sealed class HangableDynamicAsset()
    : DynamicAsset(DynamicKind.Hangable, version: 1), Physical.IHangableDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the object the player hangs from, usually a <see cref="AssetType.Platform"/> or
    /// <see cref="AssetType.SimpleObject"/>.
    /// </summary>
    public AssetId ObjectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IHangableDynamicAsset Physical => this;

    private Vector3 _pivot;
    Vector3 Physical.IHangableDynamicAsset.Pivot { get => _pivot; set => _pivot = value; }

    private Vector3 _handle;
    Vector3 Physical.IHangableDynamicAsset.HangHandle { get => _handle; set => _handle = value; }

    private float _onGravity;
    float Physical.IHangableDynamicAsset.OnGravity { get => _onGravity; set => _onGravity = value; }

    private float _offGravity;
    float Physical.IHangableDynamicAsset.OffGravity { get => _offGravity; set => _offGravity = value; }

    private float _maxAngularVelocity;
    float Physical.IHangableDynamicAsset.MaxAngularVelocity { get => _maxAngularVelocity; set => _maxAngularVelocity = value; }

    private float _minArcDegrees;
    float Physical.IHangableDynamicAsset.MinArcDegrees { get => _minArcDegrees; set => _minArcDegrees = value; }

    private uint _hangFlags;
    uint Physical.IHangableDynamicAsset.HangFlags { get => _hangFlags; set => _hangFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.Hangable"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(HangableDynamicAsset asset, EndianReader reader, FormatProfile _)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ObjectId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Pivot = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.HangHandle = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OnGravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OffGravity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MaxAngularVelocity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.MinArcDegrees = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.HangFlags = v);
    }

    internal static void Write(HangableDynamicAsset asset, EndianWriter writer, FormatProfile _)
    {
        writer.Write(asset.ObjectId);
        writer.Write(asset.Physical.Pivot);
        writer.Write(asset.Physical.HangHandle);
        writer.Write(asset.Physical.OnGravity);
        writer.Write(asset.Physical.OffGravity);
        writer.Write(asset.Physical.MaxAngularVelocity);
        writer.Write(asset.Physical.MinArcDegrees);
        writer.Write(asset.Physical.HangFlags);
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="HangableDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IHangableDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>pivot</c> in the game's source.</summary>
        Vector3 Pivot { get; set; }

        /// <summary>Unknown. Named <c>handle</c> in the game's source.</summary>
        Vector3 HangHandle { get; set; }

        /// <summary>Unknown. Named <c>onGravity</c> in the game's source.</summary>
        float OnGravity { get; set; }

        /// <summary>Unknown. Named <c>offGravity</c> in the game's source.</summary>
        float OffGravity { get; set; }

        /// <summary>Unknown. Named <c>maxAngVel</c> in the game's source.</summary>
        float MaxAngularVelocity { get; set; }

        /// <summary>Unknown. Named <c>minArcDegrees</c> in the game's source.</summary>
        float MinArcDegrees { get; set; }

        /// <summary>Unknown. Named <c>hangFlags</c> in the game's source.</summary>
        uint HangFlags { get; set; }
    }
}
