using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Buffers.Binary;

namespace EvilHop.Assets;

public sealed partial class AnimationAsset
{
    /// <summary>
    /// One <see cref="AnimationAsset"/> keyframe: a bone's rotation and translation at a given time.
    /// </summary>
    public sealed class Key
    {
        /// <summary>
        /// The index into the owning <see cref="Times"/> this keyframe applies at.
        /// </summary>
        /// <remarks>
        /// <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store the time's frame rather than
        /// its index: reading finds the time with that frame, and writing stores the frame of
        /// <c>Times[TimeIndex]</c>.
        /// </remarks>
        public ushort TimeIndex { get; set; }

        /// <summary>
        /// The bone's rotation at <see cref="TimeIndex"/>, as the format stores it.
        /// </summary>
        /// <remarks>
        /// <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/> store only X, Y and Z: the game
        /// rebuilds W's magnitude from them, negated where <see cref="NegateW"/> is set. W is 0 when read there, and
        /// isn't written.
        /// </remarks>
        public FixedQuaternion Quat { get; set; }

        /// <summary>
        /// The bone's translation offset at <see cref="TimeIndex"/>, as the format stores it.
        /// </summary>
        /// <remarks>
        /// Not present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>, whose keys use
        /// <see cref="TranslationIndex"/> instead.
        /// </remarks>
        public FixedVector3 Tran { get; set; }

        /// <summary>
        /// The index into the owning <see cref="Translations"/> of the bone's translation at <see cref="TimeIndex"/>.
        /// </summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.
        /// </remarks>
        public ushort TranslationIndex { get; set; }

        /// <summary>
        /// Whether the game negates the W component it rebuilds for <see cref="Quat"/>.
        /// </summary>
        /// <remarks>
        /// Only present in <see cref="GameVersion.ROTU"/> and <see cref="GameVersion.Ratatouille"/>.
        /// </remarks>
        public bool NegateW { get; set; }

        /// <summary>The bytes a key takes on disk: <see cref="TimeIndex"/>, then <see cref="Quat"/> and <see cref="Tran"/> as 16-bit components.</summary>
        internal const int Size = sizeof(ushort) + 4 * sizeof(short) + 3 * sizeof(short);

        /// <summary>
        /// The bytes a key takes on disk in the revised layout: its frame, <see cref="TranslationIndex"/>, then
        /// <see cref="Quat"/>'s X, Y and Z.
        /// </summary>
        internal const int RevisedSize = 2 * sizeof(ushort) + 3 * sizeof(short);

        /// <summary>The bit of a revised key's stored frame that holds <see cref="NegateW"/>.</summary>
        internal const ushort NegateWBit = 0x8000;

        internal static Key Read(EndianReader reader)
        {
            var key = new Key();
            reader.ReadUInt16(key, static (o, v) => o.TimeIndex = v);
            using (reader.Field(nameof(Quat)))
            {
                key.Quat = new FixedQuaternion(
                    reader.ReadInt16(nameof(FixedQuaternion.X)), reader.ReadInt16(nameof(FixedQuaternion.Y)),
                    reader.ReadInt16(nameof(FixedQuaternion.Z)), reader.ReadInt16(nameof(FixedQuaternion.W)));
            }
            using (reader.Field(nameof(Tran)))
            {
                key.Tran = new FixedVector3(
                    reader.ReadInt16(nameof(FixedVector3.X)), reader.ReadInt16(nameof(FixedVector3.Y)), reader.ReadInt16(nameof(FixedVector3.Z)));
            }
            return key;
        }

        /// <summary>
        /// Reads a revised key, leaving its frame (without <see cref="NegateWBit"/>) in <see cref="TimeIndex"/> for
        /// the caller to map onto the times once they're read.
        /// </summary>
        internal static Key ReadRevised(EndianReader reader)
        {
            var key = new Key();
            ushort frame = reader.ReadUInt16(); // unnamed: it becomes TimeIndex once the times are read
            key.TimeIndex = (ushort)(frame & ~NegateWBit);
            key.NegateW = (frame & NegateWBit) != 0;
            reader.ReadUInt16(key, static (o, v) => o.TranslationIndex = v);
            using (reader.Field(nameof(Quat)))
            {
                key.Quat = new FixedQuaternion(
                    reader.ReadInt16(nameof(FixedQuaternion.X)), reader.ReadInt16(nameof(FixedQuaternion.Y)),
                    reader.ReadInt16(nameof(FixedQuaternion.Z)), 0);
            }
            return key;
        }

        /// <summary>The key in the first <see cref="Size"/> bytes of <paramref name="bytes"/>, as <see cref="Read"/> reads it.</summary>
        internal static Key Decode(ReadOnlySpan<byte> bytes, bool bigEndian) => new()
        {
            TimeIndex = (ushort)Int16At(bytes, 0, bigEndian),
            Quat = new FixedQuaternion(Int16At(bytes, 2, bigEndian), Int16At(bytes, 4, bigEndian), Int16At(bytes, 6, bigEndian), Int16At(bytes, 8, bigEndian)),
            Tran = new FixedVector3(Int16At(bytes, 10, bigEndian), Int16At(bytes, 12, bigEndian), Int16At(bytes, 14, bigEndian)),
        };

        /// <summary>
        /// The key in the first <see cref="RevisedSize"/> bytes of <paramref name="bytes"/>, as <see cref="ReadRevised"/>
        /// reads it.
        /// </summary>
        internal static Key DecodeRevised(ReadOnlySpan<byte> bytes, bool bigEndian)
        {
            ushort frame = (ushort)Int16At(bytes, 0, bigEndian);
            return new()
            {
                TimeIndex = (ushort)(frame & ~NegateWBit),
                NegateW = (frame & NegateWBit) != 0,
                TranslationIndex = (ushort)Int16At(bytes, 2, bigEndian),
                Quat = new FixedQuaternion(Int16At(bytes, 4, bigEndian), Int16At(bytes, 6, bigEndian), Int16At(bytes, 8, bigEndian), 0),
            };
        }

        /// <summary>Writes this key into the first <see cref="Size"/> bytes of <paramref name="bytes"/>.</summary>
        internal void Encode(Span<byte> bytes, bool bigEndian)
        {
            Int16To(bytes, 0, (short)TimeIndex, bigEndian);
            Int16To(bytes, 2, Quat.X, bigEndian); Int16To(bytes, 4, Quat.Y, bigEndian); Int16To(bytes, 6, Quat.Z, bigEndian); Int16To(bytes, 8, Quat.W, bigEndian);
            Int16To(bytes, 10, Tran.X, bigEndian); Int16To(bytes, 12, Tran.Y, bigEndian); Int16To(bytes, 14, Tran.Z, bigEndian);
        }

        /// <summary>
        /// Writes this key into the first <see cref="RevisedSize"/> bytes of <paramref name="bytes"/>, with
        /// <paramref name="frame"/> as the frame of its time.
        /// </summary>
        internal void EncodeRevised(Span<byte> bytes, bool bigEndian, ushort frame)
        {
            Int16To(bytes, 0, (short)(NegateW ? frame | NegateWBit : frame), bigEndian);
            Int16To(bytes, 2, (short)TranslationIndex, bigEndian);
            Int16To(bytes, 4, Quat.X, bigEndian); Int16To(bytes, 6, Quat.Y, bigEndian); Int16To(bytes, 8, Quat.Z, bigEndian);
        }

        private static short Int16At(ReadOnlySpan<byte> bytes, int offset, bool bigEndian) => bigEndian
            ? BinaryPrimitives.ReadInt16BigEndian(bytes[offset..])
            : BinaryPrimitives.ReadInt16LittleEndian(bytes[offset..]);

        private static void Int16To(Span<byte> bytes, int offset, short value, bool bigEndian)
        {
            if (bigEndian) BinaryPrimitives.WriteInt16BigEndian(bytes[offset..], value);
            else BinaryPrimitives.WriteInt16LittleEndian(bytes[offset..], value);
        }
    }
}
