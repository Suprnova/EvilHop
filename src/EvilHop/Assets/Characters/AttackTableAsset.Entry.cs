using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class AttackTableAsset
{
    /// <summary>
    /// One <see cref="AttackTableAsset"/> entry: an attack selectable by controller input, playing one of
    /// the owning table's <see cref="States"/>.
    /// </summary>
    public sealed class Entry
    {
        /// <summary>
        /// A hash identifying the <see cref="States"/> entry (or the entity's animation
        /// table state) this attack plays.
        /// </summary>
        public uint AnimationStateId { get; set; }

        /// <summary>
        /// The start of this entry's range into an animation-related sub-list. The list itself isn't
        /// individually resolved by this type.
        /// </summary>
        public ushort AnimationStart { get; set; }

        /// <summary>
        /// The length of <see cref="AnimationStart"/>'s range.
        /// </summary>
        public ushort AnimationCount { get; set; }

        /// <summary>
        /// The index into the owning <see cref="AttackTableAsset"/>'s <see cref="Transitions"/>
        /// where this entry's range begins, mirroring how <see cref="Section.Start"/> ranges
        /// over <see cref="Entries"/>.
        /// </summary>
        public ushort Start { get; set; }

        /// <summary>
        /// The number of <see cref="Transitions"/> in this entry's range, starting at
        /// <see cref="Start"/>.
        /// </summary>
        public ushort Count { get; set; }

        /// <summary>
        /// Input flags that must be held for this entry to trigger. Always 0.
        /// </summary>
        public ushort OnFlags { get; set; }

        /// <summary>
        /// Input flags that must not be held for this entry to trigger. Always 0.
        /// </summary>
        public ushort OffFlags { get; set; }

        /// <summary>
        /// The controller input that triggers this entry.
        /// </summary>
        public byte Input { get; set; }

        /// <summary>
        /// The power level required to trigger this entry.
        /// </summary>
        public byte Power { get; set; }

        /// <summary>
        /// The time, in seconds into the current animation, at which this entry becomes selectable.
        /// </summary>
        public float StartTime { get; set; }

        internal static Entry Read(EndianReader reader, FormatProfile _)
        {
            var entry = new Entry();
            reader.ReadUInt32(entry, static (o, v) => o.AnimationStateId = v);

            reader.SkipRuntime(4, "AnimState"); // xAnimState*
            reader.ReadUInt16(entry, static (o, v) => o.AnimationStart = v);
            reader.ReadUInt16(entry, static (o, v) => o.AnimationCount = v);
            reader.ReadUInt16(entry, static (o, v) => o.Start = v);
            reader.ReadUInt16(entry, static (o, v) => o.Count = v);
            reader.ReadUInt16(entry, static (o, v) => o.OnFlags = v);
            reader.ReadUInt16(entry, static (o, v) => o.OffFlags = v);
            reader.ReadByte(entry, static (o, v) => o.Input = v);
            reader.ReadByte(entry, static (o, v) => o.Power = v);
            reader.SkipPadding(2); // padding, always zero
            reader.ReadSingle(entry, static (o, v) => o.StartTime = v);

            return entry;
        }

        internal static void Write(Entry entry, EndianWriter writer, FormatProfile _)
        {
            writer.Write(entry.AnimationStateId);
            writer.Write(0u); // runtime-resolved
            writer.Write(entry.AnimationStart);
            writer.Write(entry.AnimationCount);
            writer.Write(entry.Start);
            writer.Write(entry.Count);
            writer.Write(entry.OnFlags);
            writer.Write(entry.OffFlags);
            writer.Write(entry.Input);
            writer.Write(entry.Power);
            writer.Write((ushort)0); // padding
            writer.Write(entry.StartTime);
        }
    }
}
