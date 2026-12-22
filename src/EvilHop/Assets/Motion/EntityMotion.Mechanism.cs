using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class EntityMotion
{
    /// <summary>
    /// An <see cref="EntityMotion"/> that slides along and/or rotates around an axis, easing in and out
    /// of each movement.
    /// </summary>
    public sealed class Mechanism() : EntityMotion
    {
        /// <summary>Which movements this mechanism makes, and in what order.</summary>
        public Sequence Movement { get; set; }

        /// <summary>How this mechanism loops.</summary>
        public LoopBehavior Loop { get; set; }

        /// <summary>The axis to slide along.</summary>
        public Axis SlideAxis { get; set; }

        /// <summary>The axis to rotate around.</summary>
        public Axis RotateAxis { get; set; }

        /// <summary>
        /// Unknown. Not present in <see cref="GameVersion.N100F"/> or <see cref="GameVersion.BFBB"/>.
        /// </summary>
        public byte ScaleAxis { get; set; }

        /// <summary>The distance to slide.</summary>
        public float SlideDistance { get; set; }

        /// <summary>The time, in seconds, the slide takes.</summary>
        public float SlideTime { get; set; }

        /// <summary>The time, in seconds, to ease into the slide.</summary>
        public float SlideAccelTime { get; set; }

        /// <summary>The time, in seconds, to ease out of the slide.</summary>
        public float SlideDecelTime { get; set; }

        /// <summary>The angle, in degrees, to rotate.</summary>
        public float RotateDistance { get; set; }

        /// <summary>The time, in seconds, the rotation takes.</summary>
        public float RotateTime { get; set; }

        /// <summary>The time, in seconds, to ease into the rotation.</summary>
        public float RotateAccelTime { get; set; }

        /// <summary>The time, in seconds, to ease out of the rotation.</summary>
        public float RotateDecelTime { get; set; }

        /// <summary>The time, in seconds, to wait after moving forward.</summary>
        public float ReturnDelay { get; set; }

        /// <summary>The time, in seconds, to wait after moving back.</summary>
        public float PostReturnDelay { get; set; }

        /// <summary>
        /// Unknown. Not present in <see cref="GameVersion.N100F"/> or <see cref="GameVersion.BFBB"/>.
        /// </summary>
        public float ScaleAmount { get; set; }

        /// <summary>
        /// Unknown. Not present in <see cref="GameVersion.N100F"/> or <see cref="GameVersion.BFBB"/>.
        /// </summary>
        public float ScaleDuration { get; set; }

        private protected override Kind Type => Kind.Mechanism;

        internal static new Mechanism Read(EndianReader reader, FormatProfile profile)
        {
            var motion = new Mechanism();
            reader.ReadByte(motion, static (Mechanism o, Sequence v) => o.Movement = v);
            reader.ReadByte(motion, static (Mechanism o, LoopBehavior v) => o.Loop = v);
            reader.ReadByte(motion, static (Mechanism o, Axis v) => o.SlideAxis = v);
            reader.ReadByte(motion, static (Mechanism o, Axis v) => o.RotateAxis = v);
            if (!IsBFBBOrEarlier(profile.Game))
            {
                reader.ReadByte(motion, static (o, v) => o.ScaleAxis = v);
                reader.SkipPadding(3);
            }

            reader.ReadSingle(motion, static (o, v) => o.SlideDistance = v);
            reader.ReadSingle(motion, static (o, v) => o.SlideTime = v);
            reader.ReadSingle(motion, static (o, v) => o.SlideAccelTime = v);
            reader.ReadSingle(motion, static (o, v) => o.SlideDecelTime = v);
            reader.ReadSingle(motion, static (o, v) => o.RotateDistance = v);
            reader.ReadSingle(motion, static (o, v) => o.RotateTime = v);
            reader.ReadSingle(motion, static (o, v) => o.RotateAccelTime = v);
            reader.ReadSingle(motion, static (o, v) => o.RotateDecelTime = v);
            reader.ReadSingle(motion, static (o, v) => o.ReturnDelay = v);
            reader.ReadSingle(motion, static (o, v) => o.PostReturnDelay = v);
            if (IsBFBBOrEarlier(profile.Game)) return motion;

            reader.ReadSingle(motion, static (o, v) => o.ScaleAmount = v);
            reader.ReadSingle(motion, static (o, v) => o.ScaleDuration = v);
            return motion;
        }

        internal static void Write(Mechanism value, EndianWriter writer, FormatProfile profile)
        {
            writer.Write((byte)value.Movement);
            writer.Write((byte)value.Loop);
            writer.Write((byte)value.SlideAxis);
            writer.Write((byte)value.RotateAxis);
            if (!IsBFBBOrEarlier(profile.Game))
            {
                writer.Write(value.ScaleAxis);
                writer.WriteZeros(3); // padding
            }

            writer.Write(value.SlideDistance);
            writer.Write(value.SlideTime);
            writer.Write(value.SlideAccelTime);
            writer.Write(value.SlideDecelTime);
            writer.Write(value.RotateDistance);
            writer.Write(value.RotateTime);
            writer.Write(value.RotateAccelTime);
            writer.Write(value.RotateDecelTime);
            writer.Write(value.ReturnDelay);
            writer.Write(value.PostReturnDelay);
            if (IsBFBBOrEarlier(profile.Game)) return;

            writer.Write(value.ScaleAmount);
            writer.Write(value.ScaleDuration);
        }

        /// <summary>
        /// Defines the motion movement sequence, axis operation, and mechanical execution order for a <see cref="Mechanism"/>.
        /// </summary>
        public enum Sequence : byte
        {
            /// <summary>Slides only.</summary>
            Slide = 0,
            /// <summary>Rotates only.</summary>
            Rotate = 1,
            /// <summary>Slides and rotates at the same time.</summary>
            SlideAndRotate = 2,
            /// <summary>Slides, then rotates.</summary>
            SlideThenRotate = 3,
            /// <summary>Rotates, then slides.</summary>
            RotateThenSlide = 4,
        }

        /// <summary>
        /// Defines the motion movement axis and mechanical travel path for a <see cref="Mechanism"/>.
        /// </summary>
        public enum Axis : byte
        {
            /// <summary>The X axis.</summary>
            X = 0,
            /// <summary>The Y axis.</summary>
            Y = 1,
            /// <summary>The Z axis.</summary>
            Z = 2,
        }

        /// <summary>
        /// Flags controlling looping, repetition, and return-to-start behavior for a <see cref="Mechanism"/>.
        /// </summary>
        [Flags]
        public enum LoopBehavior : byte
        {
            /// <summary>
            /// No flags are set: the mechanism only moves forward, repeating continuously.
            /// </summary>
            Repeat = 0,
            /// <summary>
            /// Each cycle moves forward, then back to the start.
            /// </summary>
            ReturnToStart = 1 << 0,
            /// <summary>
            /// The mechanism runs one cycle, then stops.
            /// </summary>
            PlayOnce = 1 << 1,
        }
    }
}
