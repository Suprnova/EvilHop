using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

public partial class AnimationTableAsset
{
    /// <summary>
    /// Something a <see cref="State"/> starts at a set time in its animation, such as a sound.
    /// </summary>
    public sealed class Effect
    {
        /// <summary>The time in the animation, in seconds, this effect starts at.</summary>
        public float StartTime { get; set; }

        /// <summary>
        /// The time in the animation, in seconds, this effect stops at when <see cref="Flags"/> has
        /// <see cref="Behavior.StopsAtEndTime"/>.
        /// </summary>
        public float EndTime { get; set; }

        /// <summary>When this effect starts and stops.</summary>
        /// <remarks>
        /// Stored in four bytes in <see cref="GameVersion.N100F"/> and <see cref="GameVersion.BFBB"/>, and in one from
        /// <see cref="GameVersion.TSSM"/> on.
        /// </remarks>
        public Behavior Flags { get; set; }

        /// <summary>What this effect does.</summary>
        public EffectKind Kind { get; set; }

        /// <summary>The chance, in percent, that this effect plays when it starts.</summary>
        /// <remarks>
        /// Not present in <see cref="GameVersion.N100F"/> or <see cref="GameVersion.BFBB"/>, whose effects always play.
        /// </remarks>
        public byte Probability { get; set; } = 100;

        /// <summary>What this effect plays.</summary>
        public EffectData Data { get; set; } = new EffectData.Raw();

        /// <summary>The byte after <see cref="Probability"/>, which holds whatever the exporter left in it.</summary>
        private byte[] _padding = [0];

        /// <summary>The bytes <paramref name="value"/> takes in <paramref name="profile"/>'s game.</summary>
        internal static uint SizeOf(Effect value, FormatProfile profile) => (uint)(HeaderSizeOf(profile) + value.Data.Size);

        /// <summary>The bytes an effect takes before its <see cref="Data"/>.</summary>
        internal static int HeaderSizeOf(FormatProfile profile) => IsPacked(profile) ? 20 : 24;

        /// <summary>Where in an effect the length of its <see cref="Data"/> is.</summary>
        internal static int DataLengthOffsetOf(FormatProfile profile) => IsPacked(profile) ? 12 : 20;

        /// <summary>Whether <paramref name="profile"/>'s game stores an effect's flags and kind in a byte each.</summary>
        private static bool IsPacked(FormatProfile profile) => profile.Game is not (GameVersion.N100F or GameVersion.BFBB);

        internal static Effect Read(EndianReader reader, FormatProfile profile)
        {
            var value = new Effect();
            reader.ReadUInt32(PhysicalPrefix + "StateId");
            reader.ReadSingle(value, static (o, v) => o.StartTime = v);
            reader.ReadSingle(value, static (o, v) => o.EndTime = v);

            uint length;
            if (IsPacked(profile))
            {
                length = reader.ReadUInt32(PhysicalPrefix + "DataLength");
                reader.ReadByte(value, static (Effect o, Behavior v) => o.Flags = v);
                reader.ReadByte(value, static (Effect o, EffectKind v) => o.Kind = v);
                reader.ReadByte(value, static (o, v) => o.Probability = v);
                value._padding = reader.ReadPadding(1);
            }
            else
            {
                reader.ReadUInt32(value, static (Effect o, Behavior v) => o.Flags = v);
                reader.ReadUInt32(value, static (Effect o, EffectKind v) => o.Kind = v);
                length = reader.ReadUInt32(PhysicalPrefix + "DataLength");
            }

            using (reader.Field(nameof(Data))) value.Data = EffectData.Read(reader, value.Kind, length, IsPacked(profile));
            return value;
        }

        internal static void Write(Effect value, EndianWriter writer, FormatProfile profile, uint stateId)
        {
            writer.Write(stateId);
            writer.Write(value.StartTime);
            writer.Write(value.EndTime);
            if (IsPacked(profile))
            {
                writer.Write((uint)value.Data.Size);
                writer.Write(checked((byte)value.Flags));
                writer.Write(checked((byte)value.Kind));
                writer.Write(value.Probability);
                writer.Write(value._padding);
            }
            else
            {
                writer.Write((uint)value.Flags);
                writer.Write((uint)value.Kind);
                writer.Write((uint)value.Data.Size);
            }
            EffectData.Write(value.Data, writer);
        }

        /// <summary>
        /// Flags governing when an <see cref="Effect"/> starts and stops.
        /// </summary>
        [Flags]
        public enum Behavior : uint
        {
            /// <summary>No flags are set. The effect never starts as its animation plays.</summary>
            None = 0,

            /// <summary>Starts the effect when its animation gets to <see cref="StartTime"/>.</summary>
            StartsAtStartTime = 1 << 0,

            /// <summary>
            /// Stops the effect when its animation gets to <see cref="EndTime"/>, or when its state ends. An effect
            /// without this is left to end by itself.
            /// </summary>
            StopsAtEndTime = 1 << 1,

            /// <summary>
            /// With <see cref="StartsAtStartTime"/>, also starts the effect when its state starts past
            /// <see cref="StartTime"/>.
            /// </summary>
            StartsWhenPassed = 1 << 2,

            /// <summary>
            /// With <see cref="StartsAtStartTime"/>, also starts the effect when its state ends before
            /// <see cref="StartTime"/>.
            /// </summary>
            StartsWhenNotReached = 1 << 3,

            /// <summary>
            /// Keeps an effect that has <see cref="StopsAtEndTime"/> from starting when its state starts between
            /// <see cref="StartTime"/> and <see cref="EndTime"/>, as it otherwise would.
            /// </summary>
            SkipsWhenEnteredPartway = 1 << 4,

            /// <summary>
            /// Keeps the effect playing past <see cref="EndTime"/> and as its animation loops, and from starting again
            /// while it plays.
            /// </summary>
            Persists = 1 << 5,
        }
    }

    /// <summary>
    /// What an <see cref="Effect"/> does.
    /// </summary>
    public enum EffectKind : uint
    {
        /// <summary>Nothing.</summary>
        None = 0,

        /// <summary>
        /// Plays a sound. In <see cref="GameVersion.TSSM"/> this is the same as <see cref="SoundGroup"/>.
        /// </summary>
        Sound = 1,

        /// <summary>
        /// Plays a sound group. Not present in <see cref="GameVersion.N100F"/> or <see cref="GameVersion.BFBB"/>.
        /// </summary>
        SoundGroup = 2,
    }
}
