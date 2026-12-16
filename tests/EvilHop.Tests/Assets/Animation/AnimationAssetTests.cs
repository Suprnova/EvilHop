using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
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

    [Fact]
    public void Read_ThenWrite_AnimationUnderN100F_ReproducesInputBytes()
    {
        byte[] data = OneBoneOneFrameData();
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        Assert.Equal(data, Write(Read(data, profile), profile));
    }

    [Fact]
    public void Read_ThenWrite_AnimationWithNonStandardMagic_ReproducesInputBytes()
    {
        // Real N100F archives carry a magic other than the SKB1-derived constant every other
        // supported game writes; it must round-trip as read rather than being normalized.
        byte[] data =
        [
            .. Header(flags: 0, boneCount: 1, timeCount: 2, keyCount: 1, new Vector3(1, 1, 1), magic: 0x5153504D),
            .. Key(0, 1, 2, 3, 4, 5, 6, 7),
            .. F32(0.0f), .. F32(0.5f),
            .. U16(0),
        ];
        var profile = N100FSerializer.DefaultProfile.OnGameCube();

        var asset = (AnimationAsset)Read(data, profile);

        Assert.Equal(0x5153504Du, asset.Physical.Magic);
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

    [Fact]
    public void Read_Animation_UnderROTU_DegradesToGenericAsset()
    {
        byte[] data = OneBoneOneFrameData();

        var asset = Read(data, ROTUSerializer.DefaultProfile.OnGameCube());

        Assert.IsNotType<AnimationAsset>(asset);
        Assert.Equal(data, asset.GetUnparsedTail().ToArray());
    }

}
