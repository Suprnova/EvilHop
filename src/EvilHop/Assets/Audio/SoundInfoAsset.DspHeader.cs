using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;

namespace EvilHop.Assets;

public partial class SoundInfoAsset
{
    /// <summary>
    /// A Nintendo DSP-ADPCM sound header, describing one sound's sample rate, decoder coefficients, and
    /// loop points. Stored on <see cref="Platform.GameCube"/>.
    /// </summary>
    public sealed class DspHeader : SoundHeader
    {
        /// <summary>The number of raw (decoded) samples in the sound.</summary>
        public uint SampleCount { get; set; }

        /// <summary>The number of ADPCM nibbles in the sound, including frame headers.</summary>
        public uint NibbleCount { get; set; }

        /// <summary>Whether the sound loops.</summary>
        public bool IsLooped { get; set; }

        /// <summary>Unknown.</summary>
        public ushort Format { get; set; }

        /// <summary>The loop start offset, in nibbles.</summary>
        public uint LoopStart { get; set; }

        /// <summary>The loop end offset, in nibbles.</summary>
        public uint LoopEnd { get; set; }

        /// <summary>The decoder's initial offset value.</summary>
        public uint InitialOffset { get; set; }

        /// <summary>The sound's 16 ADPCM decoder coefficients.</summary>
        public Collection<short> Coefficients { get; } = new([.. new short[16]]);

        /// <summary>Unknown gain factor.</summary>
        public ushort Gain { get; set; }

        /// <summary>
        /// The predictor and scale value of the sound's first ADPCM frame, used to initialize the
        /// decoder.
        /// </summary>
        public ushort PredictorScale { get; set; }

        /// <summary>Decoder history data, used to maintain decoder state during sample playback.</summary>
        public short History1 { get; set; }

        /// <inheritdoc cref="History1"/>
        public short History2 { get; set; }

        /// <summary>
        /// The predictor and scale value for the loop point's ADPCM frame. Zero if <see cref="IsLooped"/>
        /// is <see langword="false"/>.
        /// </summary>
        public ushort LoopPredictorScale { get; set; }

        /// <summary>
        /// Decoder history data for the loop point. Zero if <see cref="IsLooped"/> is
        /// <see langword="false"/>.
        /// </summary>
        public short LoopHistory1 { get; set; }

        /// <inheritdoc cref="LoopHistory1"/>
        public short LoopHistory2 { get; set; }

        /// <summary>Unknown.</summary>
        public Collection<byte> Unknown { get; } = new([.. new byte[22]]);

        internal static new DspHeader Read(EndianReader reader, FormatProfile _)
        {
            var header = new DspHeader();
            reader.ReadUInt32(header, static (o, v) => o.SampleCount = v);
            reader.ReadUInt32(header, static (o, v) => o.NibbleCount = v);
            reader.ReadUInt32(header, static (o, v) => o.SampleRate = v);
            reader.ReadUInt16(header, static (o, v) => o.IsLooped = v != 0);
            reader.ReadUInt16(header, static (o, v) => o.Format = v);
            reader.ReadUInt32(header, static (o, v) => o.LoopStart = v);
            reader.ReadUInt32(header, static (o, v) => o.LoopEnd = v);
            reader.ReadUInt32(header, static (o, v) => o.InitialOffset = v);
            for (int i = 0; i < header.Coefficients.Count; i++) header.Coefficients[i] = reader.Element(nameof(header.Coefficients), i).ReadInt16();
            reader.ReadUInt16(header, static (o, v) => o.Gain = v);
            reader.ReadUInt16(header, static (o, v) => o.PredictorScale = v);
            reader.ReadInt16(header, static (o, v) => o.History1 = v);
            reader.ReadInt16(header, static (o, v) => o.History2 = v);
            reader.ReadUInt16(header, static (o, v) => o.LoopPredictorScale = v);
            reader.ReadInt16(header, static (o, v) => o.LoopHistory1 = v);
            reader.ReadInt16(header, static (o, v) => o.LoopHistory2 = v);
            for (int i = 0; i < header.Unknown.Count; i++) header.Unknown[i] = reader.Element(nameof(header.Unknown), i).ReadByte();
            reader.ReadAssetId(header, static (o, v) => o.SoundAssetId = v);
            return header;
        }

        internal static void Write(DspHeader value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.SampleCount);
            writer.Write(value.NibbleCount);
            writer.Write(value.SampleRate);
            writer.Write((ushort)(value.IsLooped ? 1 : 0));
            writer.Write(value.Format);
            writer.Write(value.LoopStart);
            writer.Write(value.LoopEnd);
            writer.Write(value.InitialOffset);
            foreach (short coefficient in value.Coefficients) writer.Write(coefficient);
            writer.Write(value.Gain);
            writer.Write(value.PredictorScale);
            writer.Write(value.History1);
            writer.Write(value.History2);
            writer.Write(value.LoopPredictorScale);
            writer.Write(value.LoopHistory1);
            writer.Write(value.LoopHistory2);
            foreach (byte b in value.Unknown) writer.Write(b);
            writer.Write(value.SoundAssetId);
        }
    }
}
