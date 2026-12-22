using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using System.Collections.ObjectModel;

namespace EvilHop.Assets;

public partial class AnimationTableAsset
{
    /// <summary>
    /// One <see cref="AnimationTableAsset"/> file: one or more of the table's <see cref="Raw"/>
    /// animations, optionally blended together across a bilinear grid.
    /// </summary>
    public sealed class File : Physical.IAnimationTableFile
    {
        /// <summary>
        /// Playback and format flags for this file.
        /// </summary>
        public Behavior Flags { get; set; }

        /// <summary>
        /// The playback duration, in seconds.
        /// </summary>
        public float Duration { get; set; }

        /// <summary>
        /// The time, in seconds, playback starts at within the underlying raw animation(s).
        /// </summary>
        public float TimeOffset { get; set; }

        /// <summary>
        /// The bilinear blend grid's width, in raw animations. 1 for a non-blended file.
        /// </summary>
        public ushort NumAnimsX { get; set; }

        /// <summary>
        /// The bilinear blend grid's height, in raw animations. 1 for a non-blended file.
        /// </summary>
        public ushort NumAnimsY { get; set; }

        /// <summary>
        /// The index into <see cref="Raw"/> of each animation of the blend grid, <see cref="NumAnimsX"/> to a row and
        /// <see cref="NumAnimsY"/> rows.
        /// </summary>
        public Collection<uint> RawIndices { get; } = [];

        /// <summary>
        /// Unknown. Usually -1.
        /// </summary>
        public int Physics { get; set; }

        /// <summary>
        /// Unknown. Usually -1.
        /// </summary>
        public int StartPose { get; set; }

        /// <summary>
        /// Unknown. Usually -1.
        /// </summary>
        public int EndPose { get; set; }

        /// <inheritdoc cref="Asset.Physical"/>
        public Physical.IAnimationTableFile Physical => this;

        private uint _rawDataOffset;
        uint Physical.IAnimationTableFile.RawDataOffset { get => _rawDataOffset; set => _rawDataOffset = value; }

        /// <summary>The bytes a file takes, but for its <see cref="RawIndices"/>.</summary>
        internal const int Size = 32;

        internal static void ReadRawIndices(File value, EndianReader reader)
        {
            for (int count = value.NumAnimsX * value.NumAnimsY; value.RawIndices.Count < count;)
                value.RawIndices.Add(reader.Element(nameof(value.RawIndices), value.RawIndices.Count).ReadUInt32());
        }

        internal static File Read(EndianReader reader)
        {
            var value = new File();
            reader.ReadUInt32(value, static (File o, Behavior v) => o.Flags = v);
            reader.ReadSingle(value, static (o, v) => o.Duration = v);
            reader.ReadSingle(value, static (o, v) => o.TimeOffset = v);
            reader.ReadUInt16(value, static (o, v) => o.NumAnimsX = v);
            reader.ReadUInt16(value, static (o, v) => o.NumAnimsY = v);
            reader.ReadUInt32(value, static (o, v) => o.Physical.RawDataOffset = v);
            reader.ReadInt32(value, static (o, v) => o.Physics = v);
            reader.ReadInt32(value, static (o, v) => o.StartPose = v);
            reader.ReadInt32(value, static (o, v) => o.EndPose = v);
            return value;
        }

        internal static void Write(File value, EndianWriter writer, uint rawDataOffset)
        {
            writer.Write((uint)value.Flags);
            writer.Write(value.Duration);
            writer.Write(value.TimeOffset);
            writer.Write(value.NumAnimsX);
            writer.Write(value.NumAnimsY);
            writer.Write(rawDataOffset);
            writer.Write(value.Physics);
            writer.Write(value.StartPose);
            writer.Write(value.EndPose);
        }


        /// <summary>
        /// Flags governing the playback and blending of an <see cref="File"/>.
        /// </summary>
        [Flags]
        public enum Behavior : uint
        {
            /// <summary>No flags are set.</summary>
            None = 0,

            /// <summary>Plays the animation in reverse.</summary>
            Reverse = 1 << 12,

            /// <summary>Doubles the duration and plays the second half in reverse.</summary>
            ReverseSecondHalf = 1 << 13,

            /// <summary>Marks this file's blend dimensions as an active bilinear blend grid.</summary>
            Bilinear = 1 << 14,

            /// <summary>Marks this as vertex/morph animation data rather than skeletal.</summary>
            Morph = 1 << 15,
        }
    }

}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with an <see cref="AnimationTableAsset.File"/>'s underlying values.
    /// </summary>
    public interface IAnimationTableFile
    {
        /// <summary>
        /// The byte offset, from the start of the owning <see cref="AnimationTableAsset"/>'s data, that
        /// <see cref="AnimationTableAsset.File.RawIndices"/> were read at. Written only when no file of the table has
        /// indices and no state has effects; otherwise writing works it out.
        /// </summary>
        uint RawDataOffset { get; set; }
    }
}
