using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using System.Collections.ObjectModel;

namespace EvilHop.Assets;

public sealed partial class CutsceneTableEntry
{
    /// <summary>
    /// When one part of a cutscene's model is drawn.
    /// </summary>
    public sealed class VisibilityTrack
    {
        /// <summary>
        /// Which of the models the cutscene animates this is about: the index of its animation among those of a TimeChunk.
        /// An index no TimeChunk has, such as 65535, is about none.
        /// </summary>
        public ushort ModelIndex { get; set; }

        /// <summary>The index of the part, an atomic, in the model.</summary>
        public ushort AtomicIndex { get; set; }

        /// <summary>
        /// The frame <see cref="EndFrame"/> is counted from. The game uses only the difference between the two.
        /// </summary>
        public ushort StartFrame { get; set; }

        /// <summary>The last frame <see cref="Frames"/> has a bit for, counted from <see cref="StartFrame"/>.</summary>
        public ushort EndFrame { get; set; }

        /// <summary>
        /// A bit for each frame of the cutscene, at 30 frames a second, set when the part is drawn: 32 to a number, from
        /// the lowest bit up. After the last frame, the part stays as it was in it.
        /// </summary>
        /// <remarks>
        /// The game reads one number more than the 32s in <see cref="EndFrame"/> less <see cref="StartFrame"/>, whatever
        /// is here.
        /// </remarks>
        public Collection<uint> Frames { get; } = [];

        /// <summary>The numbers a track takes before its <see cref="Frames"/>.</summary>
        internal const int HeaderWords = 2;

        /// <summary>The numbers <see cref="Frames"/> takes for a track from <paramref name="start"/> to <paramref name="end"/>.</summary>
        internal static int FrameWordsOf(int start, int end) => (end - start) / 32 + 1;

        internal static VisibilityTrack Read(EndianReader reader)
        {
            // Each pair is stored as one number, the first of it in the low half.
            var value = new VisibilityTrack();
            if (reader.Endianness is Endianness.Big)
            {
                reader.ReadUInt16(value, static (o, v) => o.AtomicIndex = v);
                reader.ReadUInt16(value, static (o, v) => o.ModelIndex = v);
                reader.ReadUInt16(value, static (o, v) => o.EndFrame = v);
                reader.ReadUInt16(value, static (o, v) => o.StartFrame = v);
            }
            else
            {
                reader.ReadUInt16(value, static (o, v) => o.ModelIndex = v);
                reader.ReadUInt16(value, static (o, v) => o.AtomicIndex = v);
                reader.ReadUInt16(value, static (o, v) => o.StartFrame = v);
                reader.ReadUInt16(value, static (o, v) => o.EndFrame = v);
            }

            int words = FrameWordsOf(value.StartFrame, value.EndFrame);
            for (int i = 0; i < words; i++) value.Frames.Add(reader.Element(nameof(value.Frames), i).ReadUInt32());
            return value;
        }

        internal static void Write(VisibilityTrack value, EndianWriter writer)
        {
            writer.Write((uint)(value.AtomicIndex << 16 | value.ModelIndex));
            writer.Write((uint)(value.EndFrame << 16 | value.StartFrame));
            foreach (uint frames in value.Frames) writer.Write(frames);
        }
    }
}
