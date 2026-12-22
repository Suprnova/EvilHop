using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Collections.ObjectModel;
using static EvilHop.Assets.Serialization.FieldReads;

namespace EvilHop.Assets;

/// <summary>
/// A table of interchangeable <see cref="AssetType.Sound"/>s or <see cref="AssetType.StreamingSound"/>s
/// - referenced by an <see cref="AssetType.SoundEffect"/>, <see cref="AssetType.OneLiner"/> entry, or
/// similar - one of which is chosen to play at a time.
/// </summary>
/// <remarks>
/// <para>
/// The game never reads a sound group's <see cref="BaseAsset.Links"/>. Some declare a link in
/// <see cref="Physical.IBaseAsset.LinkCount"/> that they don't store; those read with no
/// <see cref="BaseAsset.Links"/> and keep the count as read.
/// </para>
/// <seealso href="https://heavyironmodding.org/wiki/SGRP">Heavy Iron Modding documentation</seealso>
/// </remarks>
public sealed class SoundGroupAsset() : BaseAsset(AssetType.SoundGroup, baseType: 0x4A), Physical.ISoundGroupAsset
{
    /// <summary>This group's entries, one of which is chosen to play at a time.</summary>
    public Collection<Entry> Entries { get; } = [];

    /// <summary>The maximum number of plays permitted for this group, passed directly to the sound engine.</summary>
    public sbyte MaxPlays { get; set; }

    /// <summary>This group's playback priority, passed directly to the sound engine.</summary>
    public byte Priority { get; set; }

    /// <summary>The radius inside which this group plays at maximum volume.</summary>
    public float InnerRadius { get; set; }

    /// <summary>The radius beyond which this group stops playing.</summary>
    public float OuterRadius { get; set; }

    /// <inheritdoc cref="Asset.Physical"/>
    public override Physical.ISoundGroupAsset Physical => this;

    private byte? _overriddenEntryCount;
    byte Physical.ISoundGroupAsset.EntryCount
    {
        get => _overriddenEntryCount ?? (byte)Entries.Count;
        set => _overriddenEntryCount = value == (byte)Entries.Count ? null : value;
    }

    private uint _playedMask;
    uint Physical.ISoundGroupAsset.PlayedMask { get => _playedMask; set => _playedMask = value; }

    private byte _setBits;
    byte Physical.ISoundGroupAsset.SetBits { get => _setBits; set => _setBits = value; }

    private byte _soundGroupFlags;
    byte Physical.ISoundGroupAsset.SoundGroupFlags { get => _soundGroupFlags; set => _soundGroupFlags = value; }

    private byte _soundCategory;
    byte Physical.ISoundGroupAsset.SoundCategory { get => _soundCategory; set => _soundCategory = value; }

    private byte _playRule;
    byte Physical.ISoundGroupAsset.PlayRule { get => _playRule; set => _playRule = value; }

    private byte _infoPad0;
    byte Physical.ISoundGroupAsset.InfoPad0 { get => _infoPad0; set => _infoPad0 = value; }

    private uint _groupNamePointer;
    uint Physical.ISoundGroupAsset.GroupNamePointer { get => _groupNamePointer; set => _groupNamePointer = value; }

    /// <summary>
    /// The <see cref="GameVersion"/>s <see cref="AssetType.SoundGroup"/> is known to be read by.
    /// </summary>
    internal static IReadOnlySet<GameVersion> SupportedGames { get; } = new HashSet<GameVersion>
    {
        GameVersion.TSSM,
        GameVersion.Incredibles,
        GameVersion.ROTU,
        GameVersion.Ratatouille,
    };

    internal static SoundGroupAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new SoundGroupAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);

        reader.ReadUInt32(asset, static (o, v) => o.Physical.PlayedMask = v);
        byte entryCount = reader.ReadByte(PhysicalPrefix + nameof(asset.Physical.EntryCount));
        reader.ReadByte(asset, static (o, v) => o.Physical.SetBits = v);
        reader.ReadSByte(asset, static (o, v) => o.MaxPlays = v);
        reader.ReadByte(asset, static (o, v) => o.Priority = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.SoundGroupFlags = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.SoundCategory = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.PlayRule = v);
        reader.ReadByte(asset, static (o, v) => o.Physical.InfoPad0 = v);
        reader.ReadSingle(asset, static (o, v) => o.InnerRadius = v);
        reader.ReadSingle(asset, static (o, v) => o.OuterRadius = v);
        reader.ReadUInt32(asset, static (o, v) => o.Physical.GroupNamePointer = v);

        for (int i = 0; i < entryCount; i++)
            using (reader.Field(nameof(asset.Entries), asset.Entries.Count)) asset.Entries.Add(Entry.Read(reader, profile));

        // Some declare a link they don't store: leave LinkCount as read rather than read past the asset.
        if (reader.BaseStream.Length - reader.BaseStream.Position >= (long)Link.SizeOf(profile) * asset.Physical.LinkCount)
        {
            for (var i = 0; i < asset.Physical.LinkCount; i++)
                asset.Links.Add(Link.Read(reader, profile, i));
            asset.Physical.LinkCount = (byte)asset.Links.Count;
        }
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(SoundGroupAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);

        writer.Write(asset.Physical.PlayedMask);
        writer.Write(asset.Physical.EntryCount);
        writer.Write(asset.Physical.SetBits);
        writer.Write(asset.MaxPlays);
        writer.Write(asset.Priority);
        writer.Write(asset.Physical.SoundGroupFlags);
        writer.Write(asset.Physical.SoundCategory);
        writer.Write(asset.Physical.PlayRule);
        writer.Write(asset.Physical.InfoPad0);
        writer.Write(asset.InnerRadius);
        writer.Write(asset.OuterRadius);
        writer.Write(asset.Physical.GroupNamePointer);

        foreach (var entry in asset.Entries)
            Entry.Write(entry, writer, profile);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }

    /// <summary>
    /// One <see cref="SoundGroupAsset"/> entry - <see cref="SoundId"/>, played at <see cref="Volume"/>
    /// with a random pitch offset between <see cref="MinPitchMultiplier"/> and <see cref="MaxPitchMultiplier"/>.
    /// </summary>
    public sealed class Entry
    {
        /// <summary>The <see cref="AssetType.Sound"/> or <see cref="AssetType.StreamingSound"/> this entry plays.</summary>
        public AssetId SoundId { get; set; }

        /// <summary>This entry's playback volume, from 0 to 1.</summary>
        public float Volume { get; set; }

        /// <summary>The minimum pitch offset applied when this entry plays, chosen at random up to <see cref="MaxPitchMultiplier"/>.</summary>
        public float MinPitchMultiplier { get; set; }

        /// <summary>The maximum pitch offset applied when this entry plays, chosen at random down to <see cref="MinPitchMultiplier"/>.</summary>
        public float MaxPitchMultiplier { get; set; }

        internal static Entry Read(EndianReader reader, FormatProfile _)
        {
            var value = new Entry();
            reader.ReadAssetId(value, static (o, v) => o.SoundId = v);
            reader.ReadSingle(value, static (o, v) => o.Volume = v);
            reader.ReadSingle(value, static (o, v) => o.MinPitchMultiplier = v);
            reader.ReadSingle(value, static (o, v) => o.MaxPitchMultiplier = v);
            return value;
        }

        internal static void Write(Entry value, EndianWriter writer, FormatProfile _)
        {
            writer.Write(value.SoundId);
            writer.Write(value.Volume);
            writer.Write(value.MinPitchMultiplier);
            writer.Write(value.MaxPitchMultiplier);
        }
    }
}

public static partial class Physical
{
    /// <summary>
    /// An explicit interface used to interact with <see cref="SoundGroupAsset"/>'s underlying values.
    /// </summary>
    public interface ISoundGroupAsset : IBaseAsset
    {
        /// <summary>
        /// The number of <see cref="SoundGroupAsset.Entries"/> stored for this asset, read directly from
        /// its leading count field.
        /// </summary>
        /// <remarks>
        /// When disagreements with <see cref="SoundGroupAsset.Entries"/>.Count exist, this field wins during serialization.
        /// </remarks>
        byte EntryCount { get; set; }

        /// <summary>A runtime bitmask tracking which entries have already played.</summary>
        uint PlayedMask { get; set; }

        /// <summary>Unknown.</summary>
        byte SetBits { get; set; }

        /// <summary>The group's raw flags byte, read directly from disk.</summary>
        byte SoundGroupFlags { get; set; }

        /// <summary>The sound's playback category.</summary>
        byte SoundCategory { get; set; }

        /// <summary>Unknown.</summary>
        byte PlayRule { get; set; }

        /// <summary>Unknown.</summary>
        byte InfoPad0 { get; set; }

        /// <summary>Unknown.</summary>
        /// <remarks>
        /// Per decompiled source, a runtime pointer to this group's name string, resolved after loading.
        /// Every archive checked so far has this zero.
        /// </remarks>
        uint GroupNamePointer { get; set; }
    }
}
