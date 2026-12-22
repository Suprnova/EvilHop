using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using static EvilHop.Assets.Serialization.FieldReads;
using static EvilHop.Assets.SoundInfoAsset.Sound;

namespace EvilHop.Assets;

public sealed partial class SoundInfoAsset
{
    internal static SoundInfoAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new SoundInfoAsset();
        AssetFields.Populate(asset, header, debug);

        if (HasSoundBanks(profile))
            ReadFsb3(asset, reader, profile);
        else
            ReadHeaderTable(asset, reader, profile);

        return asset;
    }

    internal static void Write(SoundInfoAsset asset, EndianWriter writer, FormatProfile profile)
    {
        if (HasSoundBanks(profile))
            WriteFsb3(asset, writer, profile);
        else
            WriteHeaderTable(asset, writer, profile);
    }

    private static bool HasSoundBanks(FormatProfile profile) =>
        profile.Platform is Platform.GameCube && profile.Game is not (GameVersion.N100F or GameVersion.BFBB);

    private static bool HasSoundInfoId(FormatProfile profile) =>
        profile.Platform is Platform.PlayStation2 && profile.Game is GameVersion.Incredibles or GameVersion.ROTU;

    private static bool HasCutscenes(FormatProfile profile) =>
        profile.Platform is Platform.Xbox || (profile.Platform is Platform.GameCube && profile.Game is GameVersion.BFBB);

    private static void ReadHeaderTable(SoundInfoAsset asset, EndianReader reader, FormatProfile profile)
    {
        if (HasSoundInfoId(profile)) reader.ReadAssetId(asset, static (o, v) => o.Physical.SoundInfoId = v);
        int effectCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.EffectCount));
        if (profile.Platform is Platform.GameCube) reader.SkipPadding(4); // padding, always 0xCDCDCDCD
        int streamCount = reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.StreamCount));
        int cutsceneCount = HasCutscenes(profile) ? reader.ReadInt32(PhysicalPrefix + nameof(asset.Physical.CutsceneCount)) : 0;

        for (int i = 0; i < effectCount; i++) using (reader.Field(nameof(asset.Effects), asset.Effects.Count)) asset.Effects.Add(SoundHeader.Read(reader, profile));
        for (int i = 0; i < streamCount; i++) using (reader.Field(nameof(asset.Streams), asset.Streams.Count)) asset.Streams.Add(SoundHeader.Read(reader, profile));
        for (int i = 0; i < cutsceneCount; i++) using (reader.Field(nameof(asset.Cutscenes), asset.Cutscenes.Count)) asset.Cutscenes.Add(SoundHeader.Read(reader, profile));

        asset.Physical.EffectCount = asset.Effects.Count;
        asset.Physical.StreamCount = asset.Streams.Count;
        asset.Physical.CutsceneCount = asset.Cutscenes.Count;

        asset.SetUnparsedTail(reader.ReadUnparsedTail());
    }

    private static void WriteHeaderTable(SoundInfoAsset asset, EndianWriter writer, FormatProfile profile)
    {
        if (HasSoundInfoId(profile)) writer.Write(asset.Physical.SoundInfoId);
        writer.Write(asset.Physical.EffectCount);
        if (profile.Platform is Platform.GameCube) writer.Write(unchecked((int)0xCDCDCDCD)); // padding
        writer.Write(asset.Physical.StreamCount);
        if (HasCutscenes(profile)) writer.Write(asset.Physical.CutsceneCount);

        foreach (var effect in asset.Effects) SoundHeader.Write(effect, writer, profile);
        foreach (var stream in asset.Streams) SoundHeader.Write(stream, writer, profile);
        foreach (var cutscene in asset.Cutscenes) SoundHeader.Write(cutscene, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }

    private static void ReadFsb3(SoundInfoAsset asset, EndianReader reader, FormatProfile profile)
    {
        reader.ReadAssetId(asset, static (o, v) => o.Physical.SoundInfoId = v);
        uint footerOffset = reader.ReadUInt32(PhysicalPrefix + "FooterOffset"); // relative to the end of this header
        reader.SkipRuntime(4, "FMusicMod");
        reader.SkipRuntime(4, "FSBFileArray");
        reader.SkipRuntime(4, "WavInfoArray");
        reader.SkipRuntime(4, "CutsceneAudioHeaders");
        int soundCount = reader.ReadUInt16(PhysicalPrefix + nameof(asset.Physical.SoundCount));
        reader.ReadUInt16(PhysicalPrefix + "NonStreamingSoundCount"); // nSounds, a subset count of Sounds recomputed from Flags on write
        reader.ReadUInt16(PhysicalPrefix + "StreamingSoundCount"); // nStreams, ditto
        int soundBankCount = reader.ReadByte(PhysicalPrefix + nameof(asset.Physical.SoundBankCount));
        int cutsceneCount = reader.ReadByte(PhysicalPrefix + nameof(asset.Physical.CutsceneCount));

        long headerEnd = reader.BaseStream.Position;

        // The FSB3 offsets array, gcWavInfo array, and cutscene headers all live in the footer, at
        // the end of the asset - jump there before the FSB3 banks they describe, which come right
        // after this header.
        reader.BaseStream.Position = headerEnd + footerOffset;

        var bankOffsets = new uint[soundBankCount];
        for (int i = 0; i < soundBankCount; i++) bankOffsets[i] = reader.Element(PhysicalPrefix + "SoundBankOffsets", i).ReadUInt32();

        for (int i = 0; i < soundCount; i++) using (reader.Field(nameof(asset.Sounds), asset.Sounds.Count)) asset.Sounds.Add(Sound.Read(reader, profile));

        for (int i = 0; i < cutsceneCount; i++) using (reader.Field(nameof(asset.Cutscenes), asset.Cutscenes.Count)) asset.Cutscenes.Add(SoundHeader.Read(reader, profile));

        long footerEnd = reader.BaseStream.Position;

        for (int i = 0; i < soundBankCount; i++)
        {
            uint end = i + 1 < soundBankCount ? bankOffsets[i + 1] : footerOffset;
            long size = (long)end - bankOffsets[i];
            if (size < 0) throw new InvalidDataException($"Sound bank {i} ends at {end}, before it starts at {bankOffsets[i]}.");
            long bankStart = headerEnd + bankOffsets[i];
            reader.BaseStream.Position = bankStart;
            reader.SkipBytes(size); // maps the bank as one field, and checks the asset holds it
            asset.SoundBanks.Add(ReadPaddedBank(reader.BaseStream, bankStart, size));
        }

        asset.Physical.SoundBankCount = asset.SoundBanks.Count;
        asset.Physical.SoundCount = asset.Sounds.Count;
        asset.Physical.CutsceneCount = asset.Cutscenes.Count;

        reader.BaseStream.Position = footerEnd;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
    }

    /// <summary>
    /// The bank in the <paramref name="size"/> bytes of <paramref name="stream"/> from
    /// <paramref name="start"/>, with the bytes after it to <paramref name="size"/> as its padding.
    /// </summary>
    /// <remarks>
    /// Read in place through a window over those bytes, which keeps the bank's reads inside them as a
    /// copy of them would: a bank holds an asset's audio, often most of its megabytes.
    /// </remarks>
    private static SoundBank ReadPaddedBank(Stream stream, long start, long size)
    {
        using var window = new StreamWindow(stream, start, size);
        using var reader = new EndianReader(window, Endianness.Little, leaveOpen: true);
        var bank = SoundBank.Read(reader);
        bank.Padding = ImmutableCollectionsMarshal.AsImmutableArray(reader.ReadRemainingBytes());
        return bank;
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Thin, non-owning wrapper over the caller's own stream.")]
    private static void WriteFsb3(SoundInfoAsset asset, EndianWriter writer, FormatProfile profile)
    {
        // Each bank's length follows from its samples, so the offsets the header needs are known before
        // any bank is written, and each is written straight out rather than buffered first.
        var bankOffsets = new uint[asset.SoundBanks.Count];
        uint footerOffset = 0;
        for (int i = 0; i < bankOffsets.Length; i++)
        {
            bankOffsets[i] = footerOffset;
            footerOffset += (uint)SoundBank.PaddedLength(asset.SoundBanks[i]);
        }

        writer.Write(asset.Physical.SoundInfoId);
        writer.Write(footerOffset);
        writer.WriteZeros(16); // runtime-resolved
        writer.Write((ushort)asset.Physical.SoundCount);
        writer.Write((ushort)asset.Sounds.Count(sound => !sound.Flags.HasFlag(Identity.Streaming))); // nSounds
        writer.Write((ushort)asset.Sounds.Count(sound => sound.Flags.HasFlag(Identity.Streaming))); // nStreams
        writer.Write((byte)asset.Physical.SoundBankCount);
        writer.Write((byte)asset.Physical.CutsceneCount);

        var littleEndian = new EndianWriter(writer.BaseStream, Endianness.Little, leaveOpen: true);
        foreach (var bank in asset.SoundBanks) SoundBank.WritePadded(bank, littleEndian);

        foreach (uint offset in bankOffsets) writer.Write(offset);
        foreach (var sound in asset.Sounds) Sound.Write(sound, writer, profile);
        foreach (var cutscene in asset.Cutscenes) SoundHeader.Write(cutscene, writer, profile);

        writer.Write(asset.GetUnparsedTail());
    }
}
