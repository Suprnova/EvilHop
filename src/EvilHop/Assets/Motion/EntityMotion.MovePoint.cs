using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class EntityMotion
{
    /// <summary>
    /// An <see cref="EntityMotion"/> that travels along a path of <see cref="AssetType.MovePoint"/>s.
    /// </summary>
    public sealed class MovePoint() : EntityMotion
    {
        /// <summary>
        /// Flags controlling how this motion travels between move points.
        /// </summary>
        public PauseBehavior Pause { get; set; }

        /// <summary>
        /// The <see cref="AssetId"/> of the <see cref="AssetType.MovePoint"/> to start at.
        /// </summary>
        public AssetId MovePointId { get; set; }

        /// <summary>
        /// The speed, in units per second, to travel at.
        /// </summary>
        public float Speed { get; set; }

        /// <summary>
        /// Whether the entity banks into turns while following a curved path.
        /// </summary>
        public bool UseBanking { get; set; }

        private protected override Kind Type => Kind.MovePoint;

        /// <remarks>
        /// Not read here - <see cref="EntityMotion.Read"/> sets it from the shared Motion block header,
        /// not from this motion's own fields.
        /// </remarks>
        internal static new MovePoint Read(EndianReader reader, FormatProfile _)
        {
            var motion = new MovePoint();
            reader.ReadUInt32(motion, static (MovePoint o, PauseBehavior v) => o.Pause = v);
            reader.ReadAssetId(motion, static (o, v) => o.MovePointId = v);
            reader.ReadSingle(motion, static (o, v) => o.Speed = v);
            return motion;
        }

        internal static void Write(MovePoint value, EndianWriter writer, FormatProfile _)
        {
            writer.Write((uint)value.Pause);
            writer.Write(value.MovePointId);
            writer.Write(value.Speed);
        }

        /// <summary>
        /// Flags controlling movement pacing and stopping behavior between move points.
        /// </summary>
        [Flags]
        public enum PauseBehavior : uint
        {
            /// <summary>
            /// No flags are set.
            /// </summary>
            None = 0,
            /// <summary>
            /// The motion stops on reaching each move point, until run again.
            /// </summary>
            StopAtEachPoint = 1 << 0,
        }
    }
}
