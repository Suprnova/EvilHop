using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class PlatformMotion
{
    /// <summary>
    /// A <see cref="PlatformMotion"/> that carries the player along while they stand on it.
    /// </summary>
    public sealed class ConveyorBelt() : PlatformMotion
    {
        /// <summary>
        /// The speed, in units per second, the player is carried along the platform's X axis.
        /// </summary>
        public float Speed { get; set; }

        internal override PlatformType PlatformType => PlatformType.ConveyorBelt;

        internal static ConveyorBelt Read(EndianReader reader, FormatProfile _)
        {
            var motion = new ConveyorBelt();
            reader.ReadSingle(motion, static (o, v) => o.Speed = v);
            return motion;
        }

        internal static void Write(ConveyorBelt value, EndianWriter writer, FormatProfile _) =>
            writer.Write(value.Speed);
    }
}
