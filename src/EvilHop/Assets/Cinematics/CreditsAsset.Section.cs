using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using System.Numerics;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public partial class CreditsAsset
{
    /// <summary>
    /// One independently-scrolling block of a <see cref="CreditsAsset"/>: a set of reusable text/texture
    /// presets, and the timed <see cref="Hunk"/>s that use them.
    /// </summary>
    public sealed class Section
    {
        /// <summary>
        /// This section's duration, in seconds.
        /// </summary>
        public float Duration { get; set; }

        /// <summary>
        /// Unknown. Alternates between 0 and 1 across a <see cref="CreditsAsset"/>'s sections.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        /// The scroll position this section starts at, as a percentage (0 to 1) of the screen - 0 is the
        /// top, 1 is the bottom.
        /// </summary>
        public Vector2 Start { get; set; }

        /// <summary>
        /// The scroll position this section ends at, as a percentage (0 to 1) of the screen - 0 is the
        /// top, 1 is the bottom.
        /// </summary>
        public Vector2 End { get; set; }

        /// <summary>
        /// The rate this section scrolls at.
        /// </summary>
        public float ScrollRate { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public float Lifetime { get; set; }

        /// <summary>
        /// The point, from 0 (start) to 1 (end), at which this section's fade-in begins.
        /// </summary>
        public float FadeInStart { get; set; }

        /// <summary>
        /// The point, from 0 (start) to 1 (end), at which this section's fade-in ends.
        /// </summary>
        public float FadeInEnd { get; set; }

        /// <summary>
        /// The point, from 0 (start) to 1 (end), at which this section's fade-out begins.
        /// </summary>
        public float FadeOutStart { get; set; }

        /// <summary>
        /// The point, from 0 (start) to 1 (end), at which this section's fade-out ends.
        /// </summary>
        public float FadeOutEnd { get; set; }

        /// <summary>
        /// This section's reusable text and texture styles, referenced by position from
        /// <see cref="Hunks"/>.
        /// </summary>
        public Collection<Preset> Presets { get; } = [];

        /// <summary>
        /// This section's timed lines of credits text.
        /// </summary>
        public Collection<Hunk> Hunks { get; } = [];

        internal static int SectionByteLength(Section section) =>
            SectionHeaderSize + section.Presets.Count * PresetSize + section.Hunks.Sum(Hunk.HunkByteLength);

        /// <param name="reader">A reader over <paramref name="body"/>.</param>
        /// <param name="body">The asset's whole (decrypted) body, which its hunks' texts are read from.</param>
        /// <param name="profile">The format being read.</param>
        internal static Section Read(EndianReader reader, ReadOnlySpan<byte> body, FormatProfile profile)
        {
            long sectionStart = reader.BaseStream.Position;
            uint creditsSize = reader.ReadUInt32(PhysicalPrefix + "Size");

            var section = new Section();
            reader.ReadSingle(section, static (o, v) => o.Duration = v);
            reader.ReadUInt32(section, static (o, v) => o.Flags = v);
            reader.ReadVector2(section, static (o, v) => o.Start = v);
            reader.ReadVector2(section, static (o, v) => o.End = v);
            reader.ReadSingle(section, static (o, v) => o.ScrollRate = v);
            reader.ReadSingle(section, static (o, v) => o.Lifetime = v);
            reader.ReadSingle(section, static (o, v) => o.FadeInStart = v);
            reader.ReadSingle(section, static (o, v) => o.FadeInEnd = v);
            reader.ReadSingle(section, static (o, v) => o.FadeOutStart = v);
            reader.ReadSingle(section, static (o, v) => o.FadeOutEnd = v);

            uint numPresets = reader.ReadUInt32($"{nameof(section.Presets)}.Length");
            for (uint i = 0; i < numPresets; i++)
                using (reader.Field(nameof(section.Presets), section.Presets.Count)) section.Presets.Add(Preset.Read(reader, profile));

            while (reader.BaseStream.Position - sectionStart < creditsSize)
                using (reader.Field(nameof(section.Hunks), section.Hunks.Count)) section.Hunks.Add(Hunk.Read(reader, body, profile));

            return section;
        }

        internal static void Write(Section section, EndianWriter writer, FormatProfile profile)
        {
            writer.Write((uint)SectionByteLength(section));
            writer.Write(section.Duration);
            writer.Write(section.Flags);
            writer.Write(section.Start.X);
            writer.Write(section.Start.Y);
            writer.Write(section.End.X);
            writer.Write(section.End.Y);
            writer.Write(section.ScrollRate);
            writer.Write(section.Lifetime);
            writer.Write(section.FadeInStart);
            writer.Write(section.FadeInEnd);
            writer.Write(section.FadeOutStart);
            writer.Write(section.FadeOutEnd);
            writer.Write((uint)section.Presets.Count);

            foreach (var preset in section.Presets)
                Preset.Write(preset, writer, profile);

            foreach (var hunk in section.Hunks)
                Hunk.Write(hunk, writer, profile);
        }
    }
}
