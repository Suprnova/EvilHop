using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class ReactiveAnimationAsset
{
    /// <summary>
    /// One <see cref="ReactiveAnimationAsset"/> row: the models, animations, and sounds to swap to for
    /// one reactive behavior.
    /// </summary>
    public sealed class Row
    {
        /// <summary>
        /// The <see cref="AssetType.Model"/> used while the reacting object is static.
        /// </summary>
        public AssetId StaticModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used for the reacting object's bounding/collision
        /// representation.
        /// </summary>
        public AssetId BoundModelId { get; set; }

        /// <summary>
        /// The distance from the camera beyond which the reacting object's level of detail drops.
        /// </summary>
        public float LodDistance { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Animation"/> played while idle.
        /// </summary>
        public AssetId IdleAnimationId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Animation"/> played while something moves through the reacting
        /// object.
        /// </summary>
        public AssetId MoveThroughAnimationId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Animation"/> played when the reacting object is hit.
        /// </summary>
        public AssetId HitAnimationId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played while idle.
        /// </summary>
        public AssetId IdleSoundGroupId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played while something moves through the reacting
        /// object.
        /// </summary>
        public AssetId MoveThroughSoundGroupId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played when the reacting object is hit.
        /// </summary>
        public AssetId HitSoundGroupId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> swapped to once the reacting object has burnt up.
        /// </summary>
        public AssetId BurntModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Animation"/> played while the reacting object burns.
        /// </summary>
        public AssetId BurnAnimationId { get; set; }

        /// <summary>
        /// How much fuel the reacting object's fire has before burning out.
        /// </summary>
        /// TODO: figure out what this actually means.
        public float BurnFuel { get; set; }

        /// <summary>
        /// The size of the flame effect while the reacting object burns.
        /// </summary>
        public float BurnFlameSize { get; set; }

        /// <summary>
        /// The scale of the particles emitted while the reacting object burns.
        /// </summary>
        public float BurnEmitScale { get; set; }

        /// <summary>
        /// The radius within which something is considered to be moving through the reacting object.
        /// </summary>
        public float MoveThroughRadius { get; set; }

        internal static Row Read(EndianReader reader, FormatProfile _)
        {
            var value = new Row();
            reader.ReadAssetId(value, static (o, v) => o.StaticModelId = v);
            reader.ReadAssetId(value, static (o, v) => o.BoundModelId = v);
            reader.ReadSingle(value, static (o, v) => o.LodDistance = v);
            reader.ReadAssetId(value, static (o, v) => o.IdleAnimationId = v);
            reader.ReadAssetId(value, static (o, v) => o.MoveThroughAnimationId = v);
            reader.ReadAssetId(value, static (o, v) => o.HitAnimationId = v);
            reader.ReadAssetId(value, static (o, v) => o.IdleSoundGroupId = v);
            reader.ReadAssetId(value, static (o, v) => o.MoveThroughSoundGroupId = v);
            reader.ReadAssetId(value, static (o, v) => o.HitSoundGroupId = v);
            reader.ReadAssetId(value, static (o, v) => o.BurntModelId = v);
            reader.ReadAssetId(value, static (o, v) => o.BurnAnimationId = v);
            reader.ReadSingle(value, static (o, v) => o.BurnFuel = v);
            reader.ReadSingle(value, static (o, v) => o.BurnFlameSize = v);
            reader.ReadSingle(value, static (o, v) => o.BurnEmitScale = v);
            reader.ReadSingle(value, static (o, v) => o.MoveThroughRadius = v);
            return value;
        }

        internal static void Write(Row value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.StaticModelId);
            writer.Write(value.BoundModelId);
            writer.Write(value.LodDistance);
            writer.Write(value.IdleAnimationId);
            writer.Write(value.MoveThroughAnimationId);
            writer.Write(value.HitAnimationId);
            writer.Write(value.IdleSoundGroupId);
            writer.Write(value.MoveThroughSoundGroupId);
            writer.Write(value.HitSoundGroupId);
            writer.Write(value.BurntModelId);
            writer.Write(value.BurnAnimationId);
            writer.Write(value.BurnFuel);
            writer.Write(value.BurnFlameSize);
            writer.Write(value.BurnEmitScale);
            writer.Write(value.MoveThroughRadius);
        }
    }
}
