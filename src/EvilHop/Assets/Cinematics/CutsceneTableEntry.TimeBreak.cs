using EvilHop.Assets.Serialization;
using EvilHop.Primitives;

namespace EvilHop.Assets;

public sealed partial class CutsceneTableEntry
{
    /// <summary>
    /// A time the camera or an animation jumps at, such as a cut. For the last frame before it, the game holds what jumps
    /// a thirtieth of a second before the break, so that it isn't blended across it.
    /// </summary>
    public sealed class TimeBreak
    {
        /// <summary>The <see cref="ModelIndex"/> of a break in the camera.</summary>
        public const int Camera = -1;

        /// <summary>The time in the cutscene, in seconds.</summary>
        public float Time { get; set; }

        /// <summary>
        /// Which of the models the cutscene animates jumps, as the index of its animation among those of a TimeChunk, or
        /// <see cref="Camera"/>.
        /// </summary>
        public int ModelIndex { get; set; } = Camera;

        /// <summary>The bytes a break takes.</summary>
        internal const int Size = 8;

        internal static TimeBreak Read(EndianReader reader)
        {
            var value = new TimeBreak();
            reader.ReadSingle(value, static (o, v) => o.Time = v);
            reader.ReadInt32(value, static (o, v) => o.ModelIndex = v);
            return value;
        }

        internal static void Write(TimeBreak value, EndianWriter writer)
        {
            writer.Write(value.Time);
            writer.Write(value.ModelIndex);
        }
    }
}
