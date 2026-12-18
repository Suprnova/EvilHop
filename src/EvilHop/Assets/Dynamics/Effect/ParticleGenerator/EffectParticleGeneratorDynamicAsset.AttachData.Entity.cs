using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class AttachData
    {
        /// <summary>
        /// A <see cref="AttachData"/> that is attached to an entity (<c>attach_entity</c> in the game's source).
        /// </summary>
        public sealed class Entity : AttachData
        {
            /// <summary>The <see cref="AssetId"/> of the entity the generator is attached to.</summary>
            public AssetId EntityId { get; set; }

            /// <summary>Unknown. Named <c>bone</c> in the game's source.</summary>
            public byte Bone { get; set; }

            internal override byte Type => 1;

            internal static Entity Read(EndianReader reader, FormatProfile _)
            {
                var value = new Entity();
                reader.ReadAssetId(value, static (o, v) => o.EntityId = v);
                reader.ReadByte(value, static (o, v) => o.Bone = v);
                reader.SkipPadding(3);
                return value;
            }

            internal static void Write(Entity value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.EntityId);
                writer.Write(value.Bone);
                writer.WriteZeros(3); // padding
            }
        }
    }
}
