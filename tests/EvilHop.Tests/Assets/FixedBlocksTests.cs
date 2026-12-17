using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public sealed class FixedBlocksTests : IDisposable
{
    private static readonly FormatProfile Profile = Serializer.Create(GameVersion.TSSM, Platform.GameCube).Profile;

    private readonly MemoryStream stream = new(capacity: 1024);
    private readonly EndianWriter writer;

    public FixedBlocksTests() => writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true);

    public void Dispose()
    {
        writer.Dispose();
        stream.Dispose();
    }

    // Within one chunk, a chunk exactly, one past it, and several.
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(200)]
    public void WriteZeros_Count_WritesThatManyZeros(int count)
    {
        stream.WriteByte(0xFF);

        writer.WriteZeros(count);

        Assert.Equal([0xFF, .. new byte[count]], stream.ToArray());
    }

    [Fact]
    public void WriteZeros_NegativeCount_ThrowsArgumentOutOfRangeException() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => writer.WriteZeros(-1));

    [Fact]
    public void EndBlock_FieldsShortOfTheBlock_PadsItToItsSize()
    {
        stream.WriteByte(0xFF);
        long start = writer.Position;
        writer.Write((ushort)0xABCD);

        writer.EndBlock(start, 6);

        Assert.Equal<byte>([0xFF, 0xAB, 0xCD, 0, 0, 0, 0], stream.ToArray());
    }

    [Fact]
    public void EndBlock_FieldsPastTheBlock_ThrowsInvalidOperationException()
    {
        long start = writer.Position;
        writer.Write(0u);

        var ex = Assert.Throws<InvalidOperationException>(() => writer.EndBlock(start, 3));

        Assert.Contains("ran 1 bytes past", ex.Message);
    }

    [Fact]
    public void EndBlock_ReaderFieldsPastTheBlock_ThrowsInvalidDataException()
    {
        using var reader = new EndianReader(new MemoryStream(new byte[8]), Endianness.Big);
        reader.ReadUInt32();

        Assert.Throws<InvalidDataException>(() => reader.EndBlock(0, 2));
    }

    private static readonly EntityMotion.Orbit Orbit = new() { Width = 4 };
    private static readonly PlatformMotion.ConveyorBelt Conveyor = new() { Speed = 3 };
    private static readonly VolumeAsset.Bound.Box Box = new();
    private static readonly ParticleEmitterShape.Sphere Sphere = new() { Radius = 2.5f };
    private static readonly FollowCameraAsset Camera = new() { Distance = 6 };

    // Each wrote its block to a stream of its own and copied it out, with a padding array after it.
    private static readonly Dictionary<string, Action<EndianWriter>> BlockWriters = new()
    {
        ["EntityMotion"] = w => EntityMotion.Write(Orbit, w, Profile),
        ["EntityMotion, empty"] = w => EntityMotion.WriteEmpty(w, Profile, Motion.Behavior.Stopped),
        ["PlatformMotion"] = w => PlatformMotion.Write(Conveyor, w, Profile),
        ["PlatformMotion, empty"] = w => PlatformMotion.WriteEmpty(w, Profile),
        ["VolumeAsset.Bound"] = w => VolumeAsset.Bound.Write(Box, w, Profile),
        ["ParticleEmitterShape"] = w => ParticleEmitterShape.Write(Sphere, w, Profile),
        ["CameraAsset"] = w => CameraAsset.Write(Camera, w, Profile),
    };

    public static TheoryData<string> BlockWriterNames => [.. BlockWriters.Keys];

    [Theory]
    [MemberData(nameof(BlockWriterNames))]
    public void Write_ReusedWriter_AllocatesNothing(string name)
    {
        var write = BlockWriters[name];
        write(writer);

        Assert.Equal(0, Allocations.LeastOf(() =>
        {
            stream.Position = 0;
            write(writer);
        }));
    }
}
