using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class PlatformMotion
{
    /// <summary>
    /// A <see cref="PlatformMotion"/> with no known behavior.
    /// </summary>
    public sealed class ForwardReturn() : PlatformMotion
    {
        /// <summary>Unknown.</summary>
        public float ForwardSpeed { get; set; }

        /// <summary>Unknown.</summary>
        public float ReturnSpeed { get; set; }

        /// <summary>Unknown.</summary>
        public float ReturnDelay { get; set; }

        /// <summary>Unknown.</summary>
        public float PostReturnDelay { get; set; }

        internal override PlatformType PlatformType => PlatformType.ForwardReturn;

        internal static ForwardReturn Read(EndianReader reader, FormatProfile _)
        {
            var motion = new ForwardReturn();
            reader.ReadSingle(motion, static (o, v) => o.ForwardSpeed = v);
            reader.ReadSingle(motion, static (o, v) => o.ReturnSpeed = v);
            reader.ReadSingle(motion, static (o, v) => o.ReturnDelay = v);
            reader.ReadSingle(motion, static (o, v) => o.PostReturnDelay = v);
            return motion;
        }

        internal static void Write(ForwardReturn value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.ForwardSpeed);
            writer.Write(value.ReturnSpeed);
            writer.Write(value.ReturnDelay);
            writer.Write(value.PostReturnDelay);
        }
    }
}
