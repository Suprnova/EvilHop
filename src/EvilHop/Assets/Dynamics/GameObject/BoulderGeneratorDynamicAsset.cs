using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="DynamicAsset"/> that launches copies of an object, such as boulders.
/// </summary>
public sealed class BoulderGeneratorDynamicAsset()
    : DynamicAsset(DynamicKind.BoulderGenerator, version: 1), Physical.IBoulderGeneratorDynamicAsset
{
    /// <summary>
    /// The <see cref="AssetId"/> of the object the generator launches, usually a <see cref="AssetType.Boulder"/>,
    /// <see cref="AssetType.Platform"/> or <see cref="AssetType.SimpleObject"/>.
    /// </summary>
    public AssetId ObjectId { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.IBoulderGeneratorDynamicAsset Physical => this;

    private Vector3 _offset;
    Vector3 Physical.IBoulderGeneratorDynamicAsset.Offset { get => _offset; set => _offset = value; }

    private float _offsetRand;
    float Physical.IBoulderGeneratorDynamicAsset.OffsetRand { get => _offsetRand; set => _offsetRand = value; }

    private Vector3 _initialVelocity;
    Vector3 Physical.IBoulderGeneratorDynamicAsset.InitialVelocity { get => _initialVelocity; set => _initialVelocity = value; }

    private float _velocityAngleRand;
    float Physical.IBoulderGeneratorDynamicAsset.VelocityAngleRand { get => _velocityAngleRand; set => _velocityAngleRand = value; }

    private float _velocityMagnitudeRand;
    float Physical.IBoulderGeneratorDynamicAsset.VelocityMagnitudeRand { get => _velocityMagnitudeRand; set => _velocityMagnitudeRand = value; }

    private Vector3 _initialAxis;
    Vector3 Physical.IBoulderGeneratorDynamicAsset.InitialAxis { get => _initialAxis; set => _initialAxis = value; }

    private float _angularVelocity;
    float Physical.IBoulderGeneratorDynamicAsset.AngularVelocity { get => _angularVelocity; set => _angularVelocity = value; }

    private Vector3 _rotation;
    Vector3 Physical.IBoulderGeneratorDynamicAsset.Rotation { get => _rotation; set => _rotation = value; }

    private uint _generatorFlags;
    uint Physical.IBoulderGeneratorDynamicAsset.GeneratorFlags { get => _generatorFlags; set => _generatorFlags = value; }

    /// <summary>
    /// The layouts <see cref="DynamicKind.BoulderGenerator"/> is known to be read with.
    /// </summary>
    internal static IReadOnlySet<(GameVersion Game, short Version)> SupportedLayouts { get; } = new HashSet<(GameVersion, short)>
    {
        (GameVersion.BFBB, 1),
        (GameVersion.TSSM, 1),
        (GameVersion.Incredibles, 1),
        (GameVersion.ROTU, 1),
    };

    internal static void Read(BoulderGeneratorDynamicAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.ObjectId = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.Offset = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.OffsetRand = v);
        reader.ReadVector3(asset, static (o, v) => o.Physical.InitialVelocity = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityAngleRand = v);
        reader.ReadSingle(asset, static (o, v) => o.Physical.VelocityMagnitudeRand = v);
        if (profile.Game == GameVersion.BFBB)
        {
            reader.ReadVector3(asset, static (o, v) => o.Physical.InitialAxis = v);
            reader.ReadSingle(asset, static (o, v) => o.Physical.AngularVelocity = v);
        }
        else
        {
            reader.ReadVector3(asset, static (o, v) => o.Physical.Rotation = v);
            reader.ReadUInt32(asset, static (o, v) => o.Physical.GeneratorFlags = v);
        }
    }

    internal static void Write(BoulderGeneratorDynamicAsset asset, EndianWriter writer, FormatProfile profile)
    {
        writer.Write(asset.ObjectId);
        writer.Write(asset.Physical.Offset);
        writer.Write(asset.Physical.OffsetRand);
        writer.Write(asset.Physical.InitialVelocity);
        writer.Write(asset.Physical.VelocityAngleRand);
        writer.Write(asset.Physical.VelocityMagnitudeRand);
        if (profile.Game == GameVersion.BFBB)
        {
            writer.Write(asset.Physical.InitialAxis);
            writer.Write(asset.Physical.AngularVelocity);
        }
        else
        {
            writer.Write(asset.Physical.Rotation);
            writer.Write(asset.Physical.GeneratorFlags);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="BoulderGeneratorDynamicAsset"/>'s underlying values.
    /// </summary>
    public interface IBoulderGeneratorDynamicAsset : IDynamicAsset
    {
        /// <summary>Unknown. Named <c>offset</c> in the game's source.</summary>
        Vector3 Offset { get; set; }

        /// <summary>Unknown. Named <c>offsetRand</c> in the game's source.</summary>
        float OffsetRand { get; set; }

        /// <summary>Unknown. Named <c>initvel</c> in the game's source.</summary>
        Vector3 InitialVelocity { get; set; }

        /// <summary>Unknown. Named <c>velAngleRand</c> in the game's source.</summary>
        float VelocityAngleRand { get; set; }

        /// <summary>Unknown. Named <c>velMagRand</c> in the game's source.</summary>
        float VelocityMagnitudeRand { get; set; }

        /// <summary>Unknown. Named <c>initaxis</c> in the game's source.</summary>
        /// <remarks>Only present in <see cref="GameVersion.BFBB"/>.</remarks>
        Vector3 InitialAxis { get; set; }

        /// <summary>Unknown. Named <c>angvel</c> in the game's source.</summary>
        /// <remarks>Only present in <see cref="GameVersion.BFBB"/>.</remarks>
        float AngularVelocity { get; set; }

        /// <summary>Unknown. Named <c>rotation</c> in the game's source.</summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.TSSM"/>, <see cref="GameVersion.Incredibles"/> and
        /// <see cref="GameVersion.ROTU"/>, where it takes the place of <see cref="InitialAxis"/>.
        /// </remarks>
        Vector3 Rotation { get; set; }

        /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.TSSM"/>, <see cref="GameVersion.Incredibles"/> and
        /// <see cref="GameVersion.ROTU"/>, where it takes the place of <see cref="AngularVelocity"/>.
        /// </remarks>
        uint GeneratorFlags { get; set; }
    }
}
