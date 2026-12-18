using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from a line (<c>volume_line</c> in the game's source).
        /// </summary>
        public sealed class Line : VolumeData
        {
            /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
            public byte LineFlags { get; set; }

            /// <summary>Unknown. Named <c>radius</c> in the game's source.</summary>
            public float Radius { get; set; }

            /// <summary>Unknown. Named <c>length</c> in the game's source.</summary>
            public float Length { get; set; }

            internal override byte Type => 3;

            internal static Line Read(EndianReader reader, FormatProfile _)
            {
                var value = new Line();
                reader.ReadByte(value, static (o, v) => o.LineFlags = v);
                reader.SkipPadding(3);
                reader.ReadSingle(value, static (o, v) => o.Radius = v);
                reader.ReadSingle(value, static (o, v) => o.Length = v);
                return value;
            }

            internal static void Write(Line value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.LineFlags);
                writer.WriteZeros(3); // padding
                writer.Write(value.Radius);
                writer.Write(value.Length);
            }
        }
    }
}
