using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;

namespace EvilHop.Assets;

public partial class AnimationTableAsset
{
    /// <summary>
    /// One <see cref="AnimationTableAsset"/> state: a named entry in the table's runtime state machine.
    /// </summary>
    public sealed class State : Physical.IAnimationTableState
    {
        /// <summary>
        /// A hash identifying this state, matched against link/animation-table lookups by name.
        /// </summary>
        public uint StateId { get; set; }

        /// <summary>
        /// The index into the owning <see cref="AnimationTableAsset"/>'s <see cref="Files"/>
        /// this state plays.
        /// </summary>
        public uint FileIndex { get; set; }

        /// <summary>
        /// What this state starts as its animation plays, such as sounds.
        /// </summary>
        public Collection<Effect> Effects { get; } = [];

        /// <summary>
        /// The playback speed multiplier applied while in this state.
        /// </summary>
        public float Speed { get; set; }

        /// <summary>
        /// The id of a "sub-state" this state's file is additionally registered under, if any - see
        /// <see cref="SubStateCount"/>.
        /// </summary>
        /// <remarks>
        /// Not present in <see cref="GameVersion.N100F"/>.
        /// </remarks>
        public uint SubStateId { get; set; }

        /// <summary>
        /// The number of files sharing <see cref="SubStateId"/>, chosen between at random when this state
        /// is entered.
        /// </summary>
        /// <remarks>
        /// Not present in <see cref="GameVersion.N100F"/>.
        /// </remarks>
        public uint SubStateCount { get; set; }

        /// <inheritdoc cref="Asset.Physical"/>
        public Physical.IAnimationTableState Physical => this;

        private uint? _overriddenEffectCount;
        uint Physical.IAnimationTableState.EffectCount
        {
            get => _overriddenEffectCount ?? (uint)Effects.Count;
            set => _overriddenEffectCount = value == (uint)Effects.Count ? null : value;
        }

        private uint _effectOffset;
        uint Physical.IAnimationTableState.EffectOffset { get => _effectOffset; set => _effectOffset = value; }

        /// <summary>The bytes a state takes in <paramref name="profile"/>'s game, but for its <see cref="Effects"/>.</summary>
        internal static int SizeOf(FormatProfile profile) =>
            (profile.AnimationTableHasStateSpeed ? 20 : 16) + (profile.Game is GameVersion.N100F ? 0 : 8);

        internal static void ReadEffects(State value, EndianReader reader, FormatProfile profile)
        {
            uint count = value.Physical.EffectCount;
            while (value.Effects.Count < count)
                using (reader.Field(nameof(value.Effects), value.Effects.Count)) value.Effects.Add(Effect.Read(reader, profile));
            value.Physical.EffectCount = count;
        }

        internal static State Read(EndianReader reader, FormatProfile profile)
        {
            var state = new State();
            reader.ReadUInt32(state, static (o, v) => o.StateId = v);
            reader.ReadUInt32(state, static (o, v) => o.FileIndex = v);
            reader.ReadUInt32(state, static (o, v) => o.Physical.EffectCount = v);
            reader.ReadUInt32(state, static (o, v) => o.Physical.EffectOffset = v);
            if (profile.AnimationTableHasStateSpeed)
                reader.ReadSingle(state, static (o, v) => o.Speed = v);
            if (profile.Game != GameVersion.N100F)
            {
                reader.ReadUInt32(state, static (o, v) => o.SubStateId = v);
                reader.ReadUInt32(state, static (o, v) => o.SubStateCount = v);
            }
            return state;
        }

        internal static void Write(State value, EndianWriter writer, FormatProfile profile, uint effectOffset)
        {
            writer.Write(value.StateId);
            writer.Write(value.FileIndex);
            writer.Write(value.Physical.EffectCount);
            writer.Write(effectOffset);
            if (profile.AnimationTableHasStateSpeed)
                writer.Write(value.Speed);
            if (profile.Game != GameVersion.N100F)
            {
                writer.Write(value.SubStateId);
                writer.Write(value.SubStateCount);
            }
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with an <see cref="AnimationTableAsset.State"/>'s underlying values.
    /// </summary>
    public interface IAnimationTableState
    {
        /// <summary>
        /// The number of <see cref="AnimationTableAsset.State.Effects"/> stored for this state.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="AnimationTableAsset.State.Effects"/>.Count exist, this field wins during
        /// serialization.
        /// </remarks>
        uint EffectCount { get; set; }

        /// <summary>
        /// The byte offset, from the start of the owning <see cref="AnimationTableAsset"/>'s data, that
        /// <see cref="AnimationTableAsset.State.Effects"/> were read at. Written only when no state of the table has
        /// effects and no file has indices, or when this state has no effects and this is zero; otherwise writing works
        /// it out.
        /// </summary>
        uint EffectOffset { get; set; }
    }
}
