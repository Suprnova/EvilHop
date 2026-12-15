using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public partial class PickupTypesAsset
{
    /// <summary>
    /// One <see cref="PickupTypesAsset"/> entry, defining information for a single pickup type.
    /// </summary>
    public sealed class Entry
    {
        /// <summary>
        /// The identifier or hash used by dynamic pickups to identify this pickup type.
        /// </summary>
        public AssetId TypeHash { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used for this pickup.
        /// </summary>
        public AssetId ModelId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.Model"/> used when the pickup pulses.
        /// </summary>
        /// <remarks>
        /// Not present when <see cref="FormatProfile.PickupTypesHasPulseFields"/> is <see langword="false"/>.
        /// </remarks>
        public AssetId PulseModelId { get; set; }

        /// <summary>
        /// The duration or rate of the pickup's pulsing effect.
        /// </summary>
        /// <remarks>
        /// Not present when <see cref="FormatProfile.PickupTypesHasPulseFields"/> is <see langword="false"/>.
        /// </remarks>
        public float PulseTime { get; set; }

        /// <summary>
        /// The additional scale applied during pulsing.
        /// </summary>
        /// <remarks>
        /// Not present when <see cref="FormatProfile.PickupTypesHasPulseFields"/> is <see langword="false"/>.
        /// </remarks>
        public float PulseAddScale { get; set; }

        /// <summary>
        /// The vertical offset downwards applied during pulsing.
        /// </summary>
        /// <remarks>
        /// Not present when <see cref="FormatProfile.PickupTypesHasPulseFields"/> is <see langword="false"/>.
        /// </remarks>
        public float PulseMoveDown { get; set; }

        /// <summary>
        /// The color multiplier or tint applied to the pickup's model.
        /// </summary>
        /// <remarks>
        /// Not present when <see cref="FormatProfile.PickupTypesHasPulseFields"/> is <see langword="false"/>.
        /// </remarks>
        public Rgb ColorMultiplier { get; set; }

        /// <summary>
        /// The packed color of the pickup.
        /// </summary>
        public uint Color { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played while the pickup flies towards the player.
        /// </summary>
        public AssetId FlyingSoundGroupId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played when the pickup is collected.
        /// </summary>
        public AssetId UsedSoundGroupId { get; set; }

        /// <summary>
        /// The <see cref="AssetType.SoundGroup"/> played when the pickup cannot be collected.
        /// </summary>
        public AssetId CantUseSoundGroupId { get; set; }

        /// <summary>
        /// The amount of health restored when collected.
        /// </summary>
        public byte HealthGain { get; set; }

        /// <summary>
        /// The amount of power restored when collected.
        /// </summary>
        public byte PowerGain { get; set; }

        /// <summary>
        /// The save state flag associated with this pickup.
        /// </summary>
        public byte SaveFlag { get; set; }

        /// <summary>
        /// Runtime initialization flag, typically 0 on disk.
        /// </summary>
        public sbyte Initialized { get; set; }

        internal static Entry Read(EndianReader reader, FormatProfile profile)
        {
            var entry = new Entry();
            reader.ReadAssetId(entry, static (o, v) => o.TypeHash = v);
            reader.ReadAssetId(entry, static (o, v) => o.ModelId = v);

            if (profile.PickupTypesHasPulseFields)
            {
                reader.ReadAssetId(entry, static (o, v) => o.PulseModelId = v);
                reader.ReadSingle(entry, static (o, v) => o.PulseTime = v);
                reader.ReadSingle(entry, static (o, v) => o.PulseAddScale = v);
                reader.ReadSingle(entry, static (o, v) => o.PulseMoveDown = v);
                reader.ReadRgb(entry, static (o, v) => o.ColorMultiplier = v);
            }

            reader.ReadUInt32(entry, static (o, v) => o.Color = v);
            reader.ReadAssetId(entry, static (o, v) => o.FlyingSoundGroupId = v);
            reader.ReadAssetId(entry, static (o, v) => o.UsedSoundGroupId = v);
            reader.ReadAssetId(entry, static (o, v) => o.CantUseSoundGroupId = v);
            reader.ReadByte(entry, static (o, v) => o.HealthGain = v);
            reader.ReadByte(entry, static (o, v) => o.PowerGain = v);
            reader.ReadByte(entry, static (o, v) => o.SaveFlag = v);
            reader.ReadSByte(entry, static (o, v) => o.Initialized = v);

            return entry;
        }

        internal static void Write(Entry value, EndianWriter writer, FormatProfile profile)
        {
            writer.Write(value.TypeHash);
            writer.Write(value.ModelId);

            if (profile.PickupTypesHasPulseFields)
            {
                writer.Write(value.PulseModelId);
                writer.Write(value.PulseTime);
                writer.Write(value.PulseAddScale);
                writer.Write(value.PulseMoveDown);
                writer.Write(value.ColorMultiplier);
            }

            writer.Write(value.Color);
            writer.Write(value.FlyingSoundGroupId);
            writer.Write(value.UsedSoundGroupId);
            writer.Write(value.CantUseSoundGroupId);
            writer.Write(value.HealthGain);
            writer.Write(value.PowerGain);
            writer.Write(value.SaveFlag);
            writer.Write(value.Initialized);
        }
    }
}
