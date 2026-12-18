using EvilHop.Assets.Serialization;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class VolumeData
    {
        /// <summary>
        /// A <see cref="VolumeData"/> that emits from the generator's attached model (<c>volume_model</c> in the game's source).
        /// </summary>
        public sealed class Model : VolumeData
        {
            /// <summary>Unknown. Named <c>flags</c> in the game's source.</summary>
            public byte ModelFlags { get; set; }

            /// <summary>Unknown. Named <c>exclude</c> in the game's source.</summary>
            public byte Exclude { get; set; }

            /// <summary>Unknown. Named <c>expand</c> in the game's source.</summary>
            public float Expand { get; set; }

            internal override byte Type => 4;

            internal static Model Read(EndianReader reader, FormatProfile _)
            {
                var value = new Model();
                reader.ReadByte(value, static (o, v) => o.ModelFlags = v);
                reader.ReadByte(value, static (o, v) => o.Exclude = v);
                reader.SkipPadding(2);
                reader.ReadSingle(value, static (o, v) => o.Expand = v);
                return value;
            }

            internal static void Write(Model value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.ModelFlags);
                writer.Write(value.Exclude);
                writer.WriteZeros(2); // padding
                writer.Write(value.Expand);
            }
        }
    }
}
