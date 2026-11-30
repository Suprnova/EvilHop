using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class SoundInfoAsset
{
    /// <summary>
    /// Metadata for one sound stored in a <see cref="SoundInfoAsset"/>'s FSB3-embedded
    /// <see cref="SoundBanks"/>.
    /// </summary>
    public sealed class Sound
    {
        /// <summary>
        /// The <see cref="AssetType.Sound"/> or <see cref="AssetType.StreamingSound"/> asset this entry
        /// describes.
        /// </summary>
        public AssetId SoundAssetId { get; set; }

        /// <summary>Whether the sound loops, and whether it is streamed rather than RAM-resident.</summary>
        public Identity Flags { get; set; }

        /// <summary>The zero-based index of the sound within its <see cref="SoundBankIndex"/> bank.</summary>
        public byte SampleIndex { get; set; }

        /// <summary>
        /// The zero-based index, into <see cref="SoundBanks"/>, of the bank containing
        /// this sound.
        /// </summary>
        public byte SoundBankIndex { get; set; }

        /// <summary>Unknown.</summary>
        public byte SoundInfoIndex { get; set; }

        internal static Sound Read(EndianReader reader, FormatProfile _)
        {
            var value = new Sound();
            reader.ReadAssetId(v => value.SoundAssetId = v);
            reader.ReadByte(v => value.Flags = (Identity)v);
            reader.ReadByte(v => value.SampleIndex = v);
            reader.ReadByte(v => value.SoundBankIndex = v);
            reader.ReadByte(v => value.SoundInfoIndex = v);
            return value;
        }

        internal static void Write(Sound entry, EndianWriter writer, FormatProfile _)
        {
            writer.Write(entry.SoundAssetId);
            writer.Write((byte)entry.Flags);
            writer.Write(entry.SampleIndex);
            writer.Write(entry.SoundBankIndex);
            writer.Write(entry.SoundInfoIndex);
        }

        /// <summary>Flags for one <see cref="Sound"/>.</summary>
        [Flags]
        public enum Identity : byte
        {
            /// <summary>A RAM-resident, non-looping sound.</summary>
            None = 0,

            /// <summary>The sound loops.</summary>
            Looped = 1 << 0,

            /// <summary>The sound is streamed from disk rather than RAM-resident.</summary>
            Streaming = 1 << 1,
        }
    }
}
