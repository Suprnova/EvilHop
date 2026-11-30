using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.Immutable;
using System.Numerics;

namespace EvilHop.Assets;

public partial class AttackTableAsset
{
    /// <summary>
    /// One <see cref="AttackTableAsset"/> state: the damage, hitboxes, and effects for a single attack
    /// animation, matched by <see cref="Entry.AnimationStateId"/> and
    /// <see cref="Transition"/>.
    /// </summary>
    public sealed class State
    {
        /// <summary>
        /// A hash identifying this state, matched against <see cref="Entry.AnimationStateId"/>
        /// and <see cref="Transition"/>.
        /// </summary>
        public uint StateId { get; set; }

        /// <summary>
        /// The distance the entity moves along its facing direction while in this state.
        /// </summary>
        public float MoveDistanceZ { get; set; }

        /// <summary>
        /// The distance the entity moves vertically while in this state.
        /// </summary>
        public float MoveDistanceY { get; set; }

        /// <summary>
        /// The time, in seconds, <see cref="MoveDistanceZ"/>/<see cref="MoveDistanceY"/> take to complete.
        /// </summary>
        public float MoveTime { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, the attack's hit window opens. <c>-1</c> if this
        /// state has no attack.
        /// </summary>
        public float AttackStart { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, the attack's hit window closes.
        /// </summary>
        public float AttackEnd { get; set; }

        /// <summary>
        /// The radius of the attack's hit check, centered on <see cref="HitBones"/>.
        /// </summary>
        public float AttackRadius { get; set; }

        private ImmutableArray<HitBone> _hitBones = ZeroedHitBones();

        /// <summary>
        /// The 4 bones <see cref="AttackRadius"/> is checked against.
        /// </summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 4.</exception>
        public ImmutableArray<HitBone> HitBones
        {
            get => _hitBones;
            set => _hitBones = value.Length == 4
                ? value
                : throw new ArgumentException($"{nameof(HitBones)} must contain exactly 4 elements.", nameof(value));
        }

        /// <summary>
        /// The damage dealt on a successful hit.
        /// </summary>
        public short Damage { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public ushort Source { get; set; }

        /// <summary>
        /// An index into an effect table, played for the duration of this state.
        /// </summary>
        public ushort Effect { get; set; }

        /// <summary>
        /// An index into an effect table, played on a successful hit.
        /// </summary>
        public ushort HitEffect { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, <see cref="Effect"/> starts playing.
        /// </summary>
        public float EffectStart { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, <see cref="Effect"/> stops playing. <c>-1</c> if
        /// unused.
        /// </summary>
        public float EffectEnd { get; set; }

        private ImmutableArray<ushort> _effectBonesOutside = ZeroedEffectBones();

        /// <summary>
        /// The 2 bones <see cref="Effect"/> is attached to while playing outside the target.
        /// </summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 2.</exception>
        public ImmutableArray<ushort> EffectBonesOutside
        {
            get => _effectBonesOutside;
            set => _effectBonesOutside = value.Length == 2
                ? value
                : throw new ArgumentException($"{nameof(EffectBonesOutside)} must contain exactly 2 elements.", nameof(value));
        }

        private ImmutableArray<ushort> _effectBonesInside = ZeroedEffectBones();

        /// <summary>
        /// The 2 bones <see cref="Effect"/> is attached to while playing inside the target.
        /// </summary>
        /// <exception cref="ArgumentException">The assigned value's length isn't 2.</exception>
        public ImmutableArray<ushort> EffectBonesInside
        {
            get => _effectBonesInside;
            set => _effectBonesInside = value.Length == 2
                ? value
                : throw new ArgumentException($"{nameof(EffectBonesInside)} must contain exactly 2 elements.", nameof(value));
        }

        /// <summary>
        /// The time, in seconds into the animation, controller rumble starts.
        /// </summary>
        public float RumbleStartTime { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public uint RumbleEmitterId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Shrapnel"/> spawned by this state, if any.
        /// </summary>
        public AssetId ShrapnelId { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, <see cref="ShrapnelId"/> spawns.
        /// </summary>
        public float ShrapnelStartTime { get; set; }

        /// <summary>
        /// The upward velocity applied to a hit target.
        /// </summary>
        public float VelocityUp { get; set; }

        /// <summary>
        /// The outward velocity applied to a hit target.
        /// </summary>
        public float VelocityAway { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        /// The time, in seconds, a held input is required before this state can be interrupted by
        /// another action.
        /// </summary>
        public float HoldTime { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, a jump can interrupt this state.
        /// </summary>
        public float JumpBreakTime { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, a crouch can interrupt this state.
        /// </summary>
        public float CrouchBreakTime { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, camera turn-locking begins.
        /// </summary>
        public float TurnLockStart { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, camera turn-locking ends.
        /// </summary>
        public float TurnLockStop { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, a climax (combo finisher) camera move begins.
        /// </summary>
        public float ClimaxTime { get; set; }

        /// <summary>
        /// The camera offset used during the climax camera move.
        /// </summary>
        public Vector3 ClimaxOffset { get; set; }

        /// <summary>
        /// The rate, per second, this state drains from a resource (e.g. a power meter) while active.
        /// </summary>
        public float DrainRate { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, a screen blur effect starts fading in.
        /// </summary>
        public float BlurStart { get; set; }

        /// <summary>
        /// The time, in seconds into the animation, the screen blur effect starts fading out.
        /// </summary>
        public float BlurEnd { get; set; }

        /// <summary>
        /// The total duration, in seconds, the screen blur effect is visible for.
        /// </summary>
        public float BlurLife { get; set; }

        /// <summary>
        /// The peak opacity of the screen blur effect.
        /// </summary>
        public float BlurAlpha { get; set; }

        /// <summary>
        /// The time, in seconds, the screen blur effect takes to fade in.
        /// </summary>
        public float BlurFadeInTime { get; set; }

        /// <summary>
        /// The time, in seconds, the screen blur effect takes to fade out.
        /// </summary>
        public float BlurFadeOutTime { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public short FlashAlpha { get; set; }

        /// <summary>
        /// The time, in seconds, a screen flash effect lasts.
        /// </summary>
        public float FlashTime { get; set; }

        /// <summary>
        /// The combo score bonus awarded for this state.
        /// </summary>
        public float ComboBonus { get; set; }

        /// <summary>
        /// Unknown.
        /// </summary>
        public short ComboType { get; set; }

        /// <summary>
        /// The power meter bonus awarded for this state.
        /// </summary>
        public short PowerBonus { get; set; }

        private static ImmutableArray<HitBone> ZeroedHitBones() => [new(), new(), new(), new()];
        private static ImmutableArray<ushort> ZeroedEffectBones() => [0, 0];

        internal static State Read(EndianReader reader, FormatProfile profile)
        {
            var state = new State();
            reader.ReadUInt32(v => state.StateId = v);
            reader.ReadSingle(v => state.MoveDistanceZ = v);
            reader.ReadSingle(v => state.MoveDistanceY = v);
            reader.ReadSingle(v => state.MoveTime = v);
            reader.ReadSingle(v => state.AttackStart = v);
            reader.ReadSingle(v => state.AttackEnd = v);
            reader.ReadSingle(v => state.AttackRadius = v);
            state.HitBones =
            [
                reader.Element(nameof(state.HitBones), 0, r => HitBone.Read(r, profile)),
                reader.Element(nameof(state.HitBones), 1, r => HitBone.Read(r, profile)),
                reader.Element(nameof(state.HitBones), 2, r => HitBone.Read(r, profile)),
                reader.Element(nameof(state.HitBones), 3, r => HitBone.Read(r, profile)),
            ];
            reader.ReadInt16(v => state.Damage = v);
            reader.ReadUInt16(v => state.Source = v);
            reader.ReadUInt16(v => state.Effect = v);
            reader.ReadUInt16(v => state.HitEffect = v);
            reader.ReadSingle(v => state.EffectStart = v);
            reader.ReadSingle(v => state.EffectEnd = v);
            state.EffectBonesOutside =
            [
                ReadEffectBone(reader, nameof(EffectBonesOutside), 0),
                ReadEffectBone(reader, nameof(EffectBonesOutside), 1),
            ];
            state.EffectBonesInside =
            [
                ReadEffectBone(reader, nameof(EffectBonesInside), 0),
                ReadEffectBone(reader, nameof(EffectBonesInside), 1),
            ];
            reader.SkipPadding(4); // runtime-resolved zAnimCacheEntry* cache, always zero
            reader.SkipPadding(4); // runtime-resolved zAnimCacheEntry* cache, always zero
            reader.ReadSingle(v => state.RumbleStartTime = v);
            reader.ReadUInt32(v => state.RumbleEmitterId = v);
            reader.ReadAssetId(v => state.ShrapnelId = v);
            reader.SkipPadding(4); // runtime-resolved zShrapnelAsset pointer, always zero
            reader.ReadSingle(v => state.ShrapnelStartTime = v);
            reader.ReadSingle(v => state.VelocityUp = v);
            reader.ReadSingle(v => state.VelocityAway = v);
            reader.ReadUInt32(v => state.Flags = v);
            reader.ReadSingle(v => state.HoldTime = v);
            reader.ReadSingle(v => state.JumpBreakTime = v);
            reader.ReadSingle(v => state.CrouchBreakTime = v);
            reader.ReadSingle(v => state.TurnLockStart = v);
            reader.ReadSingle(v => state.TurnLockStop = v);
            reader.ReadSingle(v => state.ClimaxTime = v);
            reader.ReadVector3(v => state.ClimaxOffset = v);
            reader.ReadSingle(v => state.DrainRate = v);
            reader.ReadSingle(v => state.BlurStart = v);
            reader.ReadSingle(v => state.BlurEnd = v);
            reader.ReadSingle(v => state.BlurLife = v);
            reader.ReadSingle(v => state.BlurAlpha = v);
            reader.ReadSingle(v => state.BlurFadeInTime = v);
            reader.ReadSingle(v => state.BlurFadeOutTime = v);
            reader.ReadInt16(v => state.FlashAlpha = v);
            reader.SkipPadding(2); // padding, always zero
            reader.ReadSingle(v => state.FlashTime = v);
            reader.ReadSingle(v => state.ComboBonus = v);
            reader.ReadInt16(v => state.ComboType = v);
            reader.ReadInt16(v => state.PowerBonus = v);

            return state;
        }

        private static ushort ReadEffectBone(EndianReader reader, string name, int index)
        {
            ushort bone = reader.Element(name, index).ReadUInt16();
            reader.SkipPadding(2); // padding, always zero
            reader.SkipPadding(4); // runtime-resolved xVec3* position cache, always zero
            return bone;
        }

        internal static void Write(State state, EndianWriter writer, FormatProfile profile)
        {
            writer.Write(state.StateId);
            writer.Write(state.MoveDistanceZ);
            writer.Write(state.MoveDistanceY);
            writer.Write(state.MoveTime);
            writer.Write(state.AttackStart);
            writer.Write(state.AttackEnd);
            writer.Write(state.AttackRadius);
            foreach (var hitBone in state.HitBones)
                HitBone.Write(hitBone, writer, profile);

            writer.Write(state.Damage);
            writer.Write(state.Source);
            writer.Write(state.Effect);
            writer.Write(state.HitEffect);
            writer.Write(state.EffectStart);
            writer.Write(state.EffectEnd);
            foreach (var bone in state.EffectBonesOutside) WriteEffectBone(writer, bone);
            foreach (var bone in state.EffectBonesInside) WriteEffectBone(writer, bone);
            writer.Write(0u); // runtime-resolved
            writer.Write(0u); // runtime-resolved
            writer.Write(state.RumbleStartTime);
            writer.Write(state.RumbleEmitterId);
            writer.Write(state.ShrapnelId);
            writer.Write(0u); // runtime-resolved
            writer.Write(state.ShrapnelStartTime);
            writer.Write(state.VelocityUp);
            writer.Write(state.VelocityAway);
            writer.Write(state.Flags);
            writer.Write(state.HoldTime);
            writer.Write(state.JumpBreakTime);
            writer.Write(state.CrouchBreakTime);
            writer.Write(state.TurnLockStart);
            writer.Write(state.TurnLockStop);
            writer.Write(state.ClimaxTime);
            writer.Write(state.ClimaxOffset);
            writer.Write(state.DrainRate);
            writer.Write(state.BlurStart);
            writer.Write(state.BlurEnd);
            writer.Write(state.BlurLife);
            writer.Write(state.BlurAlpha);
            writer.Write(state.BlurFadeInTime);
            writer.Write(state.BlurFadeOutTime);
            writer.Write(state.FlashAlpha);
            writer.Write((short)0); // padding
            writer.Write(state.FlashTime);
            writer.Write(state.ComboBonus);
            writer.Write(state.ComboType);
            writer.Write(state.PowerBonus);
        }

        private static void WriteEffectBone(EndianWriter writer, ushort bone)
        {
            writer.Write(bone);
            writer.Write((short)0); // padding
            writer.Write(0u); // runtime-resolved
        }
    }
}
