using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;

namespace EvilHop.Assets;

public sealed partial class EffectParticleGeneratorDynamicAsset
{
    public partial class AttachData
    {
        /// <summary>
        /// A <see cref="AttachData"/> that is attached to a point on an entity (<c>attach_entity_tag</c> in the game's source).
        /// </summary>
        public sealed class EntityTag : AttachData
        {
            /// <summary>The <see cref="AssetId"/> of the entity the generator is attached to.</summary>
            public AssetId EntityId { get; set; }

            /// <summary>Unknown. Named <c>tag</c> in the game's source.</summary>
            public Vector3 Tag { get; set; }

            internal override byte Type => 2;

            internal static EntityTag Read(EndianReader reader, FormatProfile _)
            {
                var value = new EntityTag();
                reader.ReadAssetId(value, static (o, v) => o.EntityId = v);
                reader.ReadVector3(value, static (o, v) => o.Tag = v);
                return value;
            }

            internal static void Write(EntityTag value, EndianWriter writer, FormatProfile _)
            {
                writer.Write(value.EntityId);
                writer.Write(value.Tag);
            }
        }
    }
}
