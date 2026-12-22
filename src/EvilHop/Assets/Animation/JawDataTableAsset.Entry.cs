using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

public partial class JawDataTableAsset
{
    /// <summary>
    /// One <see cref="JawDataTableAsset"/> entry: a sound and the mouth open/close positions to animate
    /// while it plays.
    /// </summary>
    public sealed class Entry
    {
        /// <summary>
        /// The <see cref="AssetType.Sound"/> or <see cref="AssetType.StreamingSound"/> this jaw data
        /// animates alongside.
        /// </summary>
        public AssetId SoundId { get; set; }

        /// <summary>
        /// The speaker's mouth position at each frame of <see cref="SoundId"/>, sixty frames a second, one
        /// byte per frame, as the table stores them. The game blends between neighbouring frames, and plays
        /// the first <see cref="FrameCount"/> of them.
        /// </summary>
        /// <remarks>
        /// In <see cref="GameVersion.BFBB"/> and <see cref="GameVersion.TSSM"/>, a byte is how far the mouth
        /// is open, from 0 (closed) to 255 (fully open). In <see cref="GameVersion.ROTU"/>, its low six bits
        /// are how far it is open, from 0 to 63, and its top two bits are a value from 0 to 3 that the game
        /// returns alongside; two neighbouring frames whose top bits differ aren't blended.
        /// </remarks>
        public Collection<byte> JawData { get; private set; } = [];

        private int? _overriddenFrameCount;

        /// <summary>
        /// How many of <see cref="JawData"/>'s frames the game plays: the number it holds, unless set to
        /// another.
        /// </summary>
        /// <remarks>
        /// Stored separately from <see cref="JawData"/>, and written in its place, when the two disagree.
        /// Shipped tables do both ways: BFBB's leftover <c>gl01.HOP</c> archives store up to five frames
        /// past the ones they play, and ROTU's <c>boot.HIP</c> stores half the frames it claims, so the game
        /// reads the rest from whatever follows the entry.
        /// </remarks>
        public int FrameCount
        {
            get => _overriddenFrameCount ?? JawData.Count;
            set => _overriddenFrameCount = value == JawData.Count ? null : value;
        }

        /// <summary>
        /// Unknown. Only present in <see cref="GameVersion.ROTU"/>.
        /// </summary>
        public uint Unknown { get; set; }

        /// <summary>The bytes an entry stores before its <see cref="JawData"/>.</summary>
        internal static int HeaderSize(FormatProfile profile) => profile.Game is GameVersion.ROTU ? 8 : 4;

        /// <summary>The bytes an entry occupies, from its first to the last of its <see cref="JawData"/>.</summary>
        internal int Size(FormatProfile profile) => HeaderSize(profile) + JawData.Count;

        /// <remarks>
        /// The owning <see cref="JawDataTableAsset"/> reads <paramref name="soundId"/> and the entry's size
        /// from its leading table of contents; this reads the entry itself, <paramref name="size"/> bytes,
        /// and the padding after it.
        /// </remarks>
        [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Thin, non-owning wrapper over the caller's own stream.")]
        internal static Entry Read(EndianReader reader, FormatProfile profile, AssetId soundId, int size)
        {
            var entry = new Entry { SoundId = soundId };
            int frameCount;
            if (profile.Game is GameVersion.ROTU)
            {
                frameCount = reader.ReadInt32(nameof(FrameCount));
                reader.ReadUInt32(entry, static (o, v) => o.Unknown = v);
            }
            else
            {
                // little-endian on every platform; the game swaps it on big-endian hardware
                frameCount = reader.WithEndianness(Endianness.Little).ReadInt32(nameof(FrameCount));
            }

            int stored = size - HeaderSize(profile);
            byte[] jawData = reader.ReadBytes(stored, nameof(JawData));

            int padding = Align4(size) - size;
            if (padding > 0) reader.SkipPadding(padding); // 4-byte alignment padding, always zero

            // Copied whole into a list of its own, which a caller can still add to or remove from: one
            // per frame, a table's jaw data is most of its bytes.
            entry.JawData = new(new List<byte>(jawData));
            entry.FrameCount = frameCount;
            return entry;
        }

        internal static void Write(Entry value, EndianWriter writer, FormatProfile profile)
        {
            if (profile.Game is GameVersion.ROTU)
            {
                writer.Write(value.FrameCount);
                writer.Write(value.Unknown);
            }
            else
            {
                Span<byte> writeBuffer = stackalloc byte[4];
                BinaryPrimitives.WriteInt32LittleEndian(writeBuffer, value.FrameCount);
                writer.Write(writeBuffer);
            }
            writer.Write(value.JawData.ToArray());

            int size = value.Size(profile);
            for (int i = Align4(size) - size; i > 0; i--) writer.Write((byte)0);
        }

        private static int Align4(int value) => (value + 3) & ~3;
    }
}
