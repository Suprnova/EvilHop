using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;
using System.Numerics;
using static EvilHop.Assets.AnimationAsset;

namespace EvilHop.Tests.Serialization;

public class AnimationAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new BFBBSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Type = AssetType.Animation;
        header.Debug = debug;

        return (header, debug);
    }

    private static Asset Read(byte[] data, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), profile.Endianness);
        return AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(Asset asset, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, profile.Endianness, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static byte[] U16(ushort value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] S16(short value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] U32(uint value) => [.. BitConverter.GetBytes(value).Reverse()];
    private static byte[] F32(float value) => [.. BitConverter.GetBytes(value).Reverse()];

    private static byte[] Header(uint flags, ushort boneCount, ushort timeCount, uint keyCount, Vector3 scale, uint magic = 0x31424B53) =>
    [
        .. U32(magic),
        .. U32(flags),
        .. U16(boneCount),
        .. U16(timeCount),
        .. U32(keyCount),
        .. F32(scale.X), .. F32(scale.Y), .. F32(scale.Z),
    ];

    private static byte[] Key(ushort timeIndex, short qx, short qy, short qz, short qw, short tx, short ty, short tz) =>
    [
        .. U16(timeIndex),
        .. S16(qx), .. S16(qy), .. S16(qz), .. S16(qw),
        .. S16(tx), .. S16(ty), .. S16(tz),
    ];

    private static byte[] OneBoneOneFrameData() =>
    [
        .. Header(flags: 0, boneCount: 1, timeCount: 2, keyCount: 1, new Vector3(1, 1, 1)),
        .. Key(0, 1, 2, 3, 4, 5, 6, 7),
        .. F32(0.0f), .. F32(0.5f), // Times
        .. U16(0),                  // Offsets: bone 0 at time 0 starts at key 0
    ];

    [Fact]
    public void Read_Animation_ProducesAnimationAsset() =>
        Assert.IsType<AnimationAsset>(Read(OneBoneOneFrameData()));

    [Fact]
    public void Read_Animation_PopulatesHeaderAndKeys()
    {
        var asset = (AnimationAsset)Read(OneBoneOneFrameData());

        Assert.Equal(0x31424B53u, asset.Physical.Magic);
        Assert.Equal(1, asset.Physical.BoneCount);
        Assert.Equal(new Vector3(1, 1, 1), asset.Scale);
        var key = Assert.Single(asset.Keys);
        Assert.Equal(0, key.TimeIndex);
        Assert.Equal(new FixedQuaternion(1, 2, 3, 4), key.Quat);
        Assert.Equal(new FixedVector3(5, 6, 7), key.Tran);
        Assert.Equal(2, asset.Times.Count);
        Assert.Equal(0.0f, asset.Times[0]);
        Assert.Equal(0.5f, asset.Times[1]);
        var offset = Assert.Single(asset.Offsets);
        Assert.Equal(0, offset);
    }

    [Fact]
    public void Read_Animation_KeyCountKeepsDerivingAfterKeysAreMutated()
    {
        var asset = (AnimationAsset)Read(OneBoneOneFrameData());
        Assert.Equal(1u, asset.Physical.KeyCount);

        asset.Keys.Add(new Key());

        Assert.Equal(2u, asset.Physical.KeyCount);
    }

    [Fact]
    public void KeyCount_DisagreeingWithKeys_IsStoredIndependently()
    {
        var asset = new AnimationAsset();
        asset.Keys.Add(new Key());

        asset.Physical.KeyCount = 5;

        Assert.Equal(5u, asset.Physical.KeyCount);
        Assert.Single(asset.Keys);
    }

    [Fact]
    public void TimeCount_DisagreeingWithTimes_IsStoredIndependently()
    {
        var asset = new AnimationAsset();
        asset.Times.Add(0.5f);

        asset.Physical.TimeCount = 4;

        Assert.Equal((ushort)4, asset.Physical.TimeCount);
        Assert.Single(asset.Times);
    }

    [Fact]
    public void Read_ThenWrite_Animation_ReproducesInputBytes()
    {
        byte[] data = OneBoneOneFrameData();

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationWithMultipleBonesAndTimes_ReproducesInputBytes()
    {
        byte[] data =
        [
            .. Header(flags: 0x1000, boneCount: 2, timeCount: 3, keyCount: 3, new Vector3(2, 2, 2)),
            .. Key(0, 1, 2, 3, 4, 5, 6, 7),
            .. Key(0, 8, 9, 10, 11, 12, 13, 14),
            .. Key(1, 15, 16, 17, 18, 19, 20, 21),
            .. F32(0.0f), .. F32(0.5f), .. F32(1.0f), // Times
            .. U16(0), .. U16(1), // Offsets @ time 0: bone0->key0, bone1->key1
            .. U16(2), .. U16(2), // Offsets @ time 1: bone0->key2, bone1->key2
        ];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationWithNoTimes_ReproducesInputBytes()
    {
        byte[] data = Header(flags: 0, boneCount: 0, timeCount: 0, keyCount: 0, Vector3.Zero);

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_AnimationWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. OneBoneOneFrameData(), 0xDE, 0xAD, 0xBE, 0xEF];

        Assert.Equal(data, Write(Read(data)));
    }

    [Theory]
    [InlineData(new byte[0], 0)]
    [InlineData(new byte[] { 0xCD }, 1)]
    [InlineData(new byte[] { 0xCD, 0xCD }, 0)]
    [InlineData(new byte[] { 0x01, 0x02 }, 0)]
    [InlineData(new byte[] { 0xCD, 0xCD, 0xAB }, 1)]
    public void Read_ThenWrite_AnimationWithAnOddNumberOfOffsets_KeepsThePaddingOutOfTheUnparsedTail(byte[] after, int tail)
    {
        byte[] data = [.. OneBoneOneFrameData(), .. after];

        var asset = (AnimationAsset)Read(data);

        Assert.Single(asset.Offsets);
        Assert.Equal(tail, asset.GetUnparsedTail().Length);
        Assert.Equal(data, Write(asset));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 0)]
    [InlineData(3, 2)]
    public void Write_NewAnimation_PadsItsOffsetsToFourBytes(int offsets, int padding)
    {
        var asset = new AnimationAsset();
        byte[] without = Write(asset);
        for (int i = 0; i < offsets; i++) asset.Offsets.Add(0);

        byte[] data = Write(asset);

        Assert.Equal(without.Length + offsets * sizeof(ushort) + padding, data.Length);
        Assert.All(data[^padding..], b => Assert.Equal(0xCD, b));
    }

    [Fact]
    public void Read_ThenWrite_AnimationUnderN100F_ReproducesInputBytes()
    {
        byte[] data = OneBoneOneFrameData();
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    /// <summary>The start of a morph sequence, whose magic is stored in the platform's byte order.</summary>
    public static TheoryData<byte[], Platform> MorphSequences => new()
    {
        { [.. "QSPM"u8, 0, 0, 0, 0, 0, 1, 0, 1, 0x3F, 0x80, 0, 0], Platform.GameCube },
        { [.. "MPSQ"u8, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0x80, 0x3F], Platform.Xbox },
        { [.. "QSPM"u8], Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(MorphSequences))]
    public void Read_ThenWrite_MorphSequence_IsUntypedAndReproducesInputBytes(byte[] data, Platform platform)
    {
        var profile = Serializer.Create(GameVersion.N100F, platform).Profile;

        var asset = Read(data, profile);

        Assert.IsNotType<AnimationAsset>(asset, exactMatch: false);
        Assert.Equal((AssetType.Animation, SupportState.Untyped), (asset.Type, asset.Support));
        Assert.Equal(data, asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Describe_MorphSequence_IsAllUnparsedTail()
    {
        byte[] data = MorphSequences.First().Data.Item1;

        var map = AssetReader.Describe(data, Range.All, AssetType.Animation, N100FSerializer.DefaultProfile.OnGameCube());

        var tail = Assert.Single(map.Fields);
        Assert.Equal((FieldMap.UnparsedTail, (uint)data.Length), (tail.Path, tail.Size));
    }

    [Fact]
    public void Read_ThenWrite_AnimationWithNonStandardMagic_ReproducesInputBytes()
    {
        byte[] data =
        [
            .. Header(flags: 0, boneCount: 1, timeCount: 2, keyCount: 1, new Vector3(1, 1, 1), magic: 0x12345678),
            .. Key(0, 1, 2, 3, 4, 5, 6, 7),
            .. F32(0.0f), .. F32(0.5f),
            .. U16(0),
        ];
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        var asset = (AnimationAsset)Read(data, profile);

        Assert.Equal(0x12345678u, asset.Physical.Magic);
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [InlineData(2u)]
    [InlineData(0x10000000u)]
    [InlineData(uint.MaxValue)]
    public void Read_KeyCountPastWhatTheAssetHolds_ThrowsEndOfStreamExceptionWithoutReservingIt(uint keyCount)
    {
        byte[] data =
        [
            .. Header(flags: 0, boneCount: 1, timeCount: 0, keyCount, new Vector3(1, 1, 1)),
            .. Key(0, 1, 2, 3, 4, 5, 6, 7),
        ];

        Allocations.AssertThrowsWithinBudget<EndOfStreamException>(() => Read(data));
    }

    /// <summary>
    /// An animation of two bones with more keys, times and offsets than one 4 KiB chunk holds of each, every
    /// value distinct and some negative or past <see cref="short.MaxValue"/>.
    /// </summary>
    private static AnimationAsset ManyElements()
    {
        var asset = new AnimationAsset { Scale = new Vector3(1, 2, 3) };
        asset.Physical.BoneCount = 2;
        for (int i = 0; i < 300; i++)
            asset.Keys.Add(new AnimationAsset.Key
            {
                TimeIndex = (ushort)(i * 211),
                Quat = new FixedQuaternion((short)i, (short)-i, (short)(i * 97), (short)(-i * 89)),
                Tran = new FixedVector3((short)(i * 7), (short)(i * -13), (short)(i * 101)),
            });
        for (int i = 0; i < 1100; i++) asset.Times.Add(i * 0.25f - 3);
        for (int i = 0; i < 2 * 1099; i++) asset.Offsets.Add((ushort)(i * 29));
        return asset;
    }

    private static object Contents(AnimationAsset asset) => (
        asset.Keys.Select(key => (key.TimeIndex, key.Quat, key.Tran)).ToArray(),
        asset.Times.ToArray(),
        asset.Offsets.ToArray());

    public static TheoryData<Platform> Platforms => [Platform.GameCube, Platform.PlayStation2];

    // GameCube is big-endian and PlayStation 2 little-endian, and each chunk of each holds part of the elements.
    [Theory]
    [MemberData(nameof(Platforms))]
    public void Write_ThenRead_AnimationOfMoreElementsThanAChunk_ReproducesThem(Platform platform)
    {
        var profile = Serializer.Create(GameVersion.BFBB, platform).Profile;
        var asset = ManyElements();

        byte[] data = Write(asset, profile);
        var read = (AnimationAsset)Read(data, profile);

        Assert.Equal(28 + 300 * 16 + 1100 * 4 + 2198 * 2, data.Length);
        Assert.Equal(Contents(asset), Contents(read));
        Assert.Equal(data, Write(read, profile));
    }

    // A field map names each element, so it's read one at a time; any other read takes them a chunk at a time.
    [Theory]
    [MemberData(nameof(Platforms))]
    public void Read_AnimationWhileMappingFields_ReadsWhatItReadsOtherwise(Platform platform)
    {
        var profile = Serializer.Create(GameVersion.BFBB, platform).Profile;
        byte[] data = Write(ManyElements(), profile);
        var (header, debug) = HeaderFor();
        using var stream = new MemoryStream(data);
        using var reader = new EndianReader(stream, profile.Endianness) { Recorder = new FieldRecorder(stream, profile.Endianness) };

        var mapped = (AnimationAsset)AssetCodecs.Read(reader, header, debug, profile);

        Assert.Equal(Contents((AnimationAsset)Read(data, profile)), Contents(mapped));
    }

    // The revised layout of ROTU and Ratatouille.

    public static TheoryData<GameVersion> RevisedGames => [GameVersion.ROTU, GameVersion.Ratatouille];

    private static FormatProfile RevisedProfile(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    private static byte[] RevisedHeader(ushort boneCount, ushort timeCount, ushort keyCount, ushort translationCount, Vector3 scale) =>
    [
        .. U32(0x31424B53),
        .. U32(0), // ExtractedData
        .. U16(boneCount),
        .. U16(timeCount),
        .. U16(keyCount),
        .. U16(translationCount),
        .. F32(scale.X), .. F32(scale.Y), .. F32(scale.Z),
    ];

    private static byte[] RevisedKey(ushort frame, ushort translationIndex, short qx, short qy, short qz) =>
        [.. U16(frame), .. U16(translationIndex), .. S16(qx), .. S16(qy), .. S16(qz)];

    private static readonly byte[] Padding = [0xCD, 0xCD];

    /// <summary>
    /// Two bones over three times at frames 0, 15 and 30, with one translation, so the times and the translations
    /// are each padded and the four offsets aren't. The second key negates W.
    /// </summary>
    private static byte[] RevisedPaddedTimesAndTranslations() =>
    [
        .. RevisedHeader(boneCount: 2, timeCount: 3, keyCount: 3, translationCount: 1, new Vector3(0.5f, 1, 2)),
        .. RevisedKey(0, 0, 1, 2, 3),
        .. RevisedKey(0x8000 | 15, 0, 4, 5, 6),
        .. RevisedKey(30, 0, 7, 8, 9),
        .. U16(0), .. U16(15), .. U16(30), .. Padding,  // Times, as frames
        .. S16(10), .. S16(-20), .. S16(30), .. Padding, // Translations
        .. U16(0), .. U16(1),                           // Offsets @ time 0
        .. U16(1), .. U16(2),                           // Offsets @ time 1
    ];

    /// <summary>One bone over two times and two translations, so only the single offset is padded.</summary>
    private static byte[] RevisedPaddedOffsets() =>
    [
        .. RevisedHeader(boneCount: 1, timeCount: 2, keyCount: 2, translationCount: 2, new Vector3(1, 1, 1)),
        .. RevisedKey(3, 1, -1, -2, -3),
        .. RevisedKey(0x8000 | 9, 0, short.MaxValue, short.MinValue, 0),
        .. U16(3), .. U16(9),                                // Times
        .. S16(1), .. S16(2), .. S16(3), .. S16(4), .. S16(5), .. S16(6), // Translations
        .. U16(0), .. Padding,                              // Offsets
    ];

    public static TheoryData<GameVersion, byte[]> RevisedData => new()
    {
        { GameVersion.ROTU, RevisedPaddedTimesAndTranslations() },
        { GameVersion.ROTU, RevisedPaddedOffsets() },
        { GameVersion.Ratatouille, RevisedPaddedTimesAndTranslations() },
        { GameVersion.Ratatouille, RevisedPaddedOffsets() },
    };

    [Theory]
    [MemberData(nameof(RevisedGames))]
    public void Read_RevisedAnimation_ProducesAnimationAsset(GameVersion game) =>
        Assert.IsType<AnimationAsset>(Read(RevisedPaddedTimesAndTranslations(), RevisedProfile(game)));

    [Theory]
    [MemberData(nameof(RevisedGames))]
    public void Read_RevisedAnimation_PopulatesHeaderAndElements(GameVersion game)
    {
        var asset = (AnimationAsset)Read(RevisedPaddedTimesAndTranslations(), RevisedProfile(game));

        Assert.Equal(0x31424B53u, asset.Physical.Magic);
        Assert.Equal(2, asset.Physical.BoneCount);
        Assert.Equal(new Vector3(0.5f, 1, 2), asset.Scale);
        Assert.Equal([0f, 0.5f, 1f], asset.Times);
        Assert.Equal([new FixedVector3(10, -20, 30)], asset.Translations);
        Assert.Equal(new ushort[] { 0, 1, 1, 2 }, asset.Offsets);
        Assert.Equal(
            [(0, false, 0, new FixedQuaternion(1, 2, 3, 0)), (1, true, 0, new FixedQuaternion(4, 5, 6, 0)), (2, false, 0, new FixedQuaternion(7, 8, 9, 0))],
            asset.Keys.Select(key => ((int)key.TimeIndex, key.NegateW, (int)key.TranslationIndex, key.Quat)));
    }

    [Theory]
    [MemberData(nameof(RevisedData))]
    public void Read_ThenWrite_RevisedAnimation_ReproducesInputBytes(GameVersion game, byte[] data)
    {
        var profile = RevisedProfile(game);

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Theory]
    [MemberData(nameof(RevisedGames))]
    public void Read_ThenWrite_RevisedAnimationWithUnparsedTail_ReproducesInputBytes(GameVersion game)
    {
        byte[] data = [.. RevisedPaddedOffsets(), 0xDE, 0xAD, 0xBE, 0xEF];
        var profile = RevisedProfile(game);

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Theory]
    [MemberData(nameof(RevisedGames))]
    public void Read_ThenWrite_RevisedAnimationWithNoTimes_ReproducesInputBytes(GameVersion game)
    {
        byte[] data = RevisedHeader(boneCount: 3, timeCount: 0, keyCount: 0, translationCount: 0, Vector3.One);
        var profile = RevisedProfile(game);

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    // Every frame a time can be stored as, as seconds and back.
    [Theory]
    [InlineData((ushort)0)]
    [InlineData((ushort)1)]
    [InlineData((ushort)29)]
    [InlineData((ushort)32767)]
    [InlineData(ushort.MaxValue)]
    public void Read_ThenWrite_RevisedTime_ReproducesItsFrame(ushort frame)
    {
        byte[] data = [.. RevisedHeader(boneCount: 0, timeCount: 1, keyCount: 0, translationCount: 0, Vector3.One), .. U16(frame), .. Padding];
        var profile = RevisedProfile(GameVersion.ROTU);

        var asset = (AnimationAsset)Read(data, profile);

        Assert.Equal(frame / FramesPerSecond, Assert.Single(asset.Times));
        Assert.Equal(data, Write(asset, profile));
    }

    [Theory]
    [InlineData(0.51f, (ushort)15)]
    [InlineData(1.49f, (ushort)45)]
    public void Write_RevisedTimeBetweenFrames_WritesTheNearestFrame(float seconds, ushort frame)
    {
        var asset = new AnimationAsset();
        asset.Times.Add(seconds);

        byte[] data = Write(asset, RevisedProfile(GameVersion.ROTU));

        Assert.Equal([.. U16(frame), .. Padding], data[28..]);
    }

    [Fact]
    public void Write_RevisedAnimationBuiltFromScratch_WritesTheRevisedLayout()
    {
        var asset = new AnimationAsset { Scale = new Vector3(0.5f, 1, 2) };
        asset.Physical.BoneCount = 2;
        foreach (float time in new[] { 0f, 0.5f, 1f }) asset.Times.Add(time);
        asset.Translations.Add(new FixedVector3(10, -20, 30));
        asset.Keys.Add(new AnimationAsset.Key { TimeIndex = 0, Quat = new FixedQuaternion(1, 2, 3, 0) });
        asset.Keys.Add(new AnimationAsset.Key { TimeIndex = 1, NegateW = true, Quat = new FixedQuaternion(4, 5, 6, 0) });
        asset.Keys.Add(new AnimationAsset.Key { TimeIndex = 2, Quat = new FixedQuaternion(7, 8, 9, 0) });
        foreach (ushort offset in new ushort[] { 0, 1, 1, 2 }) asset.Offsets.Add(offset);

        Assert.Equal(RevisedPaddedTimesAndTranslations(), Write(asset, RevisedProfile(GameVersion.Ratatouille)));
    }

    [Fact]
    public void Write_RevisedKeyWithWAndTran_WritesNeitherOfThem()
    {
        var asset = new AnimationAsset();
        asset.Times.Add(0f);
        asset.Keys.Add(new AnimationAsset.Key { Quat = new FixedQuaternion(1, 2, 3, 4), Tran = new FixedVector3(5, 6, 7) });

        byte[] data = Write(asset, RevisedProfile(GameVersion.ROTU));

        Assert.Equal(RevisedKey(0, 0, 1, 2, 3), data[28..38]);
    }

    [Fact]
    public void Read_RevisedKeyFrameNoTimeHas_ThrowsInvalidDataException()
    {
        byte[] data =
        [
            .. RevisedHeader(boneCount: 0, timeCount: 1, keyCount: 1, translationCount: 0, Vector3.One),
            .. RevisedKey(0x8000 | 7, 0, 0, 0, 0),
            .. U16(6), .. Padding,
        ];

        var ex = Assert.Throws<InvalidDataException>(() => Read(data, RevisedProfile(GameVersion.ROTU)));

        Assert.Equal("Key 0's frame 7 isn't the frame of any of the animation's 1 times.", ex.Message);
    }

    [Fact]
    public void Read_RevisedTimesOutOfOrder_StillFindsEachKeysTime()
    {
        byte[] data =
        [
            .. RevisedHeader(boneCount: 0, timeCount: 3, keyCount: 1, translationCount: 0, Vector3.One),
            .. RevisedKey(5, 0, 0, 0, 0),
            .. U16(9), .. U16(1), .. U16(5), .. Padding,
        ];
        var profile = RevisedProfile(GameVersion.ROTU);

        var asset = (AnimationAsset)Read(data, profile);

        Assert.Equal(2, Assert.Single(asset.Keys).TimeIndex);
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Read_RevisedTimesOutOfOrderWithARepeatedFrame_FindsEachKeysFirstTimeOfIt()
    {
        // A binary search for frame 5 lands on 1 and misses; frame 9 it finds at 1 and frame 1 at 0.
        byte[] data =
        [
            .. RevisedHeader(boneCount: 0, timeCount: 4, keyCount: 4, translationCount: 0, Vector3.One),
            .. RevisedKey(5, 0, 0, 0, 0),
            .. RevisedKey(9, 0, 0, 0, 0),
            .. RevisedKey(5, 0, 0, 0, 0),
            .. RevisedKey(1, 0, 0, 0, 0),
            .. U16(1), .. U16(9), .. U16(5), .. U16(5),
        ];
        var profile = RevisedProfile(GameVersion.ROTU);

        var asset = (AnimationAsset)Read(data, profile);

        Assert.Equal([2, 1, 2, 0], asset.Keys.Select(key => (int)key.TimeIndex));
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void Read_RevisedTimesOutOfOrderAndAKeyFrameNoTimeHas_ThrowsInvalidDataException()
    {
        byte[] data =
        [
            .. RevisedHeader(boneCount: 0, timeCount: 3, keyCount: 2, translationCount: 0, Vector3.One),
            .. RevisedKey(5, 0, 0, 0, 0),
            .. RevisedKey(7, 0, 0, 0, 0),
            .. U16(9), .. U16(1), .. U16(5), .. Padding,
        ];

        var ex = Assert.Throws<InvalidDataException>(() => Read(data, RevisedProfile(GameVersion.ROTU)));

        Assert.Equal("Key 1's frame 7 isn't the frame of any of the animation's 3 times.", ex.Message);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(ushort.MaxValue)]
    public void Write_RevisedKeyTimeIndexPastTheTimes_ThrowsInvalidOperationException(ushort timeIndex)
    {
        var asset = new AnimationAsset();
        asset.Times.Add(0f);
        asset.Keys.Add(new AnimationAsset.Key { TimeIndex = timeIndex });

        var ex = Assert.Throws<InvalidOperationException>(() => Write(asset, RevisedProfile(GameVersion.ROTU)));

        Assert.Equal($"Key 0's TimeIndex {timeIndex} is past the animation's 1 times.", ex.Message);
    }

    [Theory]
    [InlineData(32768f / 30)]
    [InlineData(65535f / 30)]
    public void Write_RevisedKeyAtAFrameItCantReferTo_ThrowsInvalidOperationException(float seconds)
    {
        var asset = new AnimationAsset();
        asset.Times.Add(seconds);
        asset.Keys.Add(new AnimationAsset.Key());

        Assert.Throws<InvalidOperationException>(() => Write(asset, RevisedProfile(GameVersion.ROTU)));
    }

    [Theory]
    [InlineData(-1f / 30)]
    [InlineData(65536f / 30)]
    [InlineData(float.NaN)]
    public void Write_RevisedTimeOutsideTheFramesATimeCanBe_ThrowsInvalidOperationException(float seconds)
    {
        var asset = new AnimationAsset();
        asset.Times.Add(seconds);

        Assert.Throws<InvalidOperationException>(() => Write(asset, RevisedProfile(GameVersion.ROTU)));
    }

    [Theory]
    [InlineData(65536u)]
    [InlineData(uint.MaxValue)]
    public void Write_RevisedKeyCountPastSixteenBits_ThrowsOverflowException(uint keyCount)
    {
        var asset = new AnimationAsset();
        asset.Physical.KeyCount = keyCount;

        Assert.Throws<OverflowException>(() => Write(asset, RevisedProfile(GameVersion.ROTU)));
    }

    [Fact]
    public void Read_RevisedAnimation_TranslationCountKeepsDerivingAfterTranslationsAreMutated()
    {
        var asset = (AnimationAsset)Read(RevisedPaddedTimesAndTranslations(), RevisedProfile(GameVersion.ROTU));
        Assert.Equal((ushort)1, asset.Physical.TranslationCount);

        asset.Translations.Add(new FixedVector3(1, 2, 3));

        Assert.Equal((ushort)2, asset.Physical.TranslationCount);
    }

    [Fact]
    public void TranslationCount_DisagreeingWithTranslations_IsStoredIndependently()
    {
        var asset = new AnimationAsset();
        asset.Translations.Add(new FixedVector3(1, 2, 3));

        asset.Physical.TranslationCount = 6;

        Assert.Equal((ushort)6, asset.Physical.TranslationCount);
        Assert.Single(asset.Translations);
    }

    /// <summary>
    /// A revised animation of two bones with more keys, times, translations and offsets than one 4 KiB chunk holds
    /// of each, every value distinct and some negative or past <see cref="short.MaxValue"/>.
    /// </summary>
    private static AnimationAsset ManyRevisedElements()
    {
        var asset = new AnimationAsset { Scale = new Vector3(1, 2, 3) };
        asset.Physical.BoneCount = 2;
        for (int i = 0; i < 2101; i++) asset.Times.Add(i / FramesPerSecond);
        for (int i = 0; i < 701; i++) asset.Translations.Add(new FixedVector3((short)(i * 7), (short)(i * -13), (short)(i * 101)));
        for (int i = 0; i < 500; i++)
            asset.Keys.Add(new AnimationAsset.Key
            {
                TimeIndex = (ushort)(i * 4),
                NegateW = i % 3 == 0,
                TranslationIndex = (ushort)(i % 701),
                Quat = new FixedQuaternion((short)i, (short)-i, (short)(i * 97), 0),
            });
        for (int i = 0; i < 2 * 2100; i++) asset.Offsets.Add((ushort)(i * 29));
        return asset;
    }

    private static object RevisedContents(AnimationAsset asset) => (
        asset.Keys.Select(key => (key.TimeIndex, key.NegateW, key.TranslationIndex, key.Quat)).ToArray(),
        asset.Times.ToArray(),
        asset.Translations.ToArray(),
        asset.Offsets.ToArray());

    [Theory]
    [MemberData(nameof(Platforms))]
    public void Write_ThenRead_RevisedAnimationOfMoreElementsThanAChunk_ReproducesThem(Platform platform)
    {
        var profile = Serializer.Create(GameVersion.ROTU, platform).Profile;
        var asset = ManyRevisedElements();

        byte[] data = Write(asset, profile);
        var read = (AnimationAsset)Read(data, profile);

        // An odd number of times and of translations, so each is padded; the offsets aren't.
        Assert.Equal(28 + 500 * 10 + (2101 * 2 + 2) + (701 * 6 + 2) + 4200 * 2, data.Length);
        Assert.Equal(RevisedContents(asset), RevisedContents(read));
        Assert.Equal(data, Write(read, profile));
    }

    [Theory]
    [MemberData(nameof(Platforms))]
    public void FieldMap_RevisedAnimationInAnArchive_NamesEveryFieldForItsMember(Platform platform)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.ROTU, platform));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            var asset = ManyRevisedElements();
            asset.Id = new AssetId(100);
            asset.Name = "anim";
            layer.Add(asset);
        }
        using var stream = new MemoryStream();
        archive.Save(stream);

        var view = Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.ROTU, platform).ReadAssets();

        Assert.IsType<AnimationAsset>(Assert.Single(view.Layers.SelectMany(l => l.Assets)));
        FieldMapTests.AssertNoneMisnamed(view);
    }

    [Theory]
    [MemberData(nameof(Platforms))]
    public void Read_RevisedAnimationWhileMappingFields_ReadsWhatItReadsOtherwise(Platform platform)
    {
        var profile = Serializer.Create(GameVersion.ROTU, platform).Profile;
        byte[] data = Write(ManyRevisedElements(), profile);
        var (header, debug) = HeaderFor();
        using var stream = new MemoryStream(data);
        using var reader = new EndianReader(stream, profile.Endianness) { Recorder = new FieldRecorder(stream, profile.Endianness) };

        var mapped = (AnimationAsset)AssetCodecs.Read(reader, header, debug, profile);

        Assert.Equal(RevisedContents((AnimationAsset)Read(data, profile)), RevisedContents(mapped));
    }
}
