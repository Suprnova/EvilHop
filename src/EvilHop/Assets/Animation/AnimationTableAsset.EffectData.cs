using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets;

public partial class AnimationTableAsset
{
    /// <summary>
    /// What an <see cref="Effect"/> plays, in the layout its game and <see cref="Effect.Kind"/> give it.
    /// </summary>
    public abstract class EffectData
    {
        private protected EffectData() { }

        /// <summary>The bytes this takes.</summary>
        internal abstract int Size { get; }

        /// <summary>
        /// Reads the <paramref name="length"/> bytes of an effect of kind <paramref name="kind"/>, as they are when they
        /// are no layout known.
        /// </summary>
        /// <param name="reader">The reader, at the data.</param>
        /// <param name="kind">The effect's kind.</param>
        /// <param name="length">The length the effect gives its data.</param>
        /// <param name="playsGroups">Whether the game's effects play sound groups, not sounds.</param>
        internal static EffectData Read(EndianReader reader, EffectKind kind, uint length, bool playsGroups) => (kind, playsGroups, length) switch
        {
            (EffectKind.Sound, false, Sound.StoredSize) => Sound.Read(reader),
            (EffectKind.Sound or EffectKind.SoundGroup, true, SoundGroup.StoredSize) => SoundGroup.Read(reader),
            _ => Raw.Read(reader, length),
        };

        /// <summary>Writes <paramref name="value"/>.</summary>
        internal static void Write(EffectData value, EndianWriter writer)
        {
            switch (value)
            {
                case Sound v: Sound.Write(v, writer); break;
                case SoundGroup v: SoundGroup.Write(v, writer); break;
                case Raw v: writer.Write(v.Bytes); break;
            }
        }

        /// <summary>
        /// A sound to play, in <see cref="GameVersion.N100F"/> and <see cref="GameVersion.BFBB"/>.
        /// </summary>
        public sealed class Sound : EffectData
        {
            internal const int StoredSize = 24;

            /// <summary>The <see cref="AssetType.Sound"/> to play.</summary>
            /// <remarks>
            /// <see cref="GameVersion.BFBB"/> plays the playable characters' footsteps in place of three of these IDs.
            /// </remarks>
            public AssetId SoundId { get; set; }

            /// <summary>The volume to play the sound at.</summary>
            public float Volume { get; set; }

            /// <summary>The pitch to play the sound at.</summary>
            public float Pitch { get; set; }

            /// <summary>The priority to play the sound with.</summary>
            public uint Priority { get; set; }

            /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
            public uint SoundFlags { get; set; }

            /// <summary>The radius to play the sound with.</summary>
            public float Radius { get; set; }

            internal override int Size => StoredSize;

            internal static Sound Read(EndianReader reader)
            {
                var value = new Sound();
                reader.ReadAssetId(value, static (o, v) => o.SoundId = v);
                reader.ReadSingle(value, static (o, v) => o.Volume = v);
                reader.ReadSingle(value, static (o, v) => o.Pitch = v);
                reader.ReadUInt32(value, static (o, v) => o.Priority = v);
                reader.ReadUInt32(value, static (o, v) => o.SoundFlags = v);
                reader.ReadSingle(value, static (o, v) => o.Radius = v);
                return value;
            }

            internal static void Write(Sound value, EndianWriter writer)
            {
                writer.Write(value.SoundId);
                writer.Write(value.Volume);
                writer.Write(value.Pitch);
                writer.Write(value.Priority);
                writer.Write(value.SoundFlags);
                writer.Write(value.Radius);
            }
        }

        /// <summary>
        /// A sound group to play, from <see cref="GameVersion.TSSM"/> on.
        /// </summary>
        public sealed class SoundGroup : EffectData
        {
            internal const int StoredSize = 8;

            private const int PaddingSize = 3;

            /// <summary>The <see cref="AssetType.SoundGroup"/> to play.</summary>
            public AssetId SoundGroupId { get; set; }

            /// <summary>Unknown. Named <c>count</c> in the game's source.</summary>
            public byte Count { get; set; }

            /// <summary>The bytes after <see cref="Count"/>, which hold whatever the exporter left in them.</summary>
            private byte[] _padding = new byte[PaddingSize];

            internal override int Size => StoredSize;

            internal static SoundGroup Read(EndianReader reader)
            {
                var value = new SoundGroup();
                reader.ReadAssetId(value, static (o, v) => o.SoundGroupId = v);
                reader.ReadByte(value, static (o, v) => o.Count = v);
                value._padding = reader.ReadPadding(PaddingSize);
                return value;
            }

            internal static void Write(SoundGroup value, EndianWriter writer)
            {
                writer.Write(value.SoundGroupId);
                writer.Write(value.Count);
                writer.Write(value._padding);
            }
        }

        /// <summary>
        /// The bytes of an effect that isn't in a layout known, as they are stored.
        /// </summary>
        public sealed class Raw : EffectData
        {
            /// <summary>The effect's bytes.</summary>
            [SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Bytes with no known structure; a byte[] is the natural representation.")]
            public byte[] Bytes { get; set; } = [];

            internal override int Size => Bytes.Length;

            internal static Raw Read(EndianReader reader, uint length)
            {
                var value = new Raw();
                reader.ReadBytes(length, value, static (o, v) => o.Bytes = v);
                return value;
            }
        }
    }
}
