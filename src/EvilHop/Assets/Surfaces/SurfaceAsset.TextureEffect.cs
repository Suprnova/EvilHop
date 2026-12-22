using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class SurfaceAsset
{
    /// <summary>
    /// One of a <see cref="SurfaceAsset"/>'s two texture animations: cycles through the models in
    /// <see cref="Group"/>.
    /// </summary>
    public sealed class TextureEffect
    {
        /// <summary>
        /// Whether this animation is active.
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// How this animation advances through <see cref="Group"/>.
        /// </summary>
        public AnimationMode Mode { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Group"/> of models this animation cycles through.
        /// </summary>
        public AssetId Group { get; set; }

        /// <summary>
        /// How quickly this animation advances, in frames per second.
        /// </summary>
        public float Speed { get; set; }

        internal static TextureEffect Read(EndianReader reader, FormatProfile _)
        {
            var value = new TextureEffect();
            reader.SkipPadding(2); // padding, always zero
            reader.ReadUInt16(value, static (TextureEffect o, AnimationMode v) => o.Mode = v);
            reader.ReadAssetId(value, static (o, v) => o.Group = v);
            reader.ReadSingle(value, static (o, v) => o.Speed = v);
            return value;
        }

        internal static void Write(TextureEffect anim, EndianWriter writer, FormatProfile _)
        {
            writer.Write((ushort)0); // padding
            writer.Write((ushort)anim.Mode);
            writer.Write(anim.Group);
            writer.Write(anim.Speed);
        }

        /// <summary>
        /// Defines how a surface texture animation advances through its target group of models.
        /// </summary>
        public enum AnimationMode : ushort
        {
            /// <summary>
            /// Cycles forward through the group.
            /// </summary>
            Forward = 0,
            /// <summary>
            /// Cycles backward through the group.
            /// </summary>
            Backward = 1,
            /// <summary>
            /// Jumps to a random member of the group.
            /// </summary>
            Random = 2,
        }
    }
}
