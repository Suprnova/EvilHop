using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

/// <summary>
/// <see cref="Serializer"/> behavior that's independent of any specific game - exercised directly
/// through <see cref="TestSerializer"/> rather than <see cref="SerializerContractTests"/>'s
/// per-game subclasses.
/// </summary>
public class SerializerTests
{
    private sealed class NonSeekableStream : MemoryStream
    {
        public override bool CanSeek => false;
    }

    private sealed class UnregisteredBlock : Block
    {
        protected internal override string Tag => "ZZZZ";
    }

    [Fact]
    public void Write_NonSeekableStream_ThrowsArgumentException()
    {
        using var stream = new NonSeekableStream();

        var ex = Assert.Throws<ArgumentException>(() => new TestSerializer().Write(stream, []));
        Assert.Contains("seeking", ex.Message);
    }

    [Fact]
    public void WriteBlock_UnregisteredTag_ThrowsFormatException()
    {
        using var stream = new MemoryStream();
        using var writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true);

        var ex = Assert.Throws<FormatException>(() => new TestSerializer().WriteBlockPublic(writer, new UnregisteredBlock()));
        Assert.Contains("ZZZZ", ex.Message);
    }

    public static TheoryData<GameVersion, Type> GameSerializers => new()
    {
        { GameVersion.N100F, typeof(N100FSerializer) },
        { GameVersion.BFBB, typeof(BFBBSerializer) },
        { GameVersion.Incredibles, typeof(IncrediblesSerializer) },
        { GameVersion.TSSM, typeof(TSSMSerializer) },
        { GameVersion.ROTU, typeof(ROTUSerializer) },
        { GameVersion.Ratatouille, typeof(RatatouilleSerializer) }
    };

    [Theory]
    [MemberData(nameof(GameSerializers))]
    public void Create_GameOnly_ReturnsThatGamesSerializerWithNoPlatform(GameVersion game, Type serializerType)
    {
        var serializer = Serializer.Create(game);

        Assert.IsType(serializerType, serializer);
        Assert.Equal(game, serializer.Profile.Game);
        Assert.Null(serializer.Profile.Platform);
    }

    [Theory]
    [MemberData(nameof(GameSerializers))]
    public void Create_GameAndPlatform_ReturnsThatGamesSerializerStatingThePlatform(GameVersion game, Type serializerType)
    {
        var serializer = Serializer.Create(game, Platform.Xbox);

        Assert.IsType(serializerType, serializer);
        Assert.Equal(game, serializer.Profile.Game);
        Assert.Equal(Platform.Xbox, serializer.Profile.Platform);
    }

    [Fact]
    public void Create_GameAndPlatform_KeepsTheGamesOtherSwitches()
    {
        var withPlatform = Serializer.Create(GameVersion.BFBB, Platform.PlayStation2).Profile;

        Assert.Equal(Serializer.Create(GameVersion.BFBB).Profile with { Platform = Platform.PlayStation2 }, withPlatform);
    }

    [Fact]
    public void Create_UnknownGame_ThrowsNotSupportedException() =>
        Assert.Throws<NotSupportedException>(() => Serializer.Create((GameVersion)999, Platform.GameCube));

    /// <summary><paramref name="depth"/> <c>PACK</c> headers, each holding the next and nothing else.</summary>
    private static byte[] NestedPacks(int depth)
    {
        byte[] bytes = new byte[depth * 8];
        for (int i = 0; i < depth; i++)
        {
            "PACK"u8.CopyTo(bytes.AsSpan(i * 8));
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(i * 8 + 4), (uint)((depth - 1 - i) * 8));
        }
        return bytes;
    }

    private static int DepthOf(Block block)
    {
        int depth = 1;
        for (; block.Children.Count > 0; depth++) block = Assert.Single(block.Children);
        return depth;
    }

    [Fact]
    public void Read_BlocksNestedToTheMaximum_ReadsEveryLevel()
    {
        var roots = new TestSerializer().Read(new MemoryStream(NestedPacks(Serializer.MaxBlockDepth)));

        Assert.Equal(Serializer.MaxBlockDepth, DepthOf(Assert.Single(roots)));
    }

    // One past the limit, and the 80 KB file that overflowed a Windows main thread's stack and ended
    // the process before reading was bounded.
    [Theory]
    [InlineData(Serializer.MaxBlockDepth + 1)]
    [InlineData(10_000)]
    [InlineData(100_000)]
    public void Read_BlocksNestedPastTheMaximum_ThrowsFormatException(int depth)
    {
        var ex = Assert.Throws<FormatException>(() => new TestSerializer().Read(new MemoryStream(NestedPacks(depth))));

        Assert.Contains($"{Serializer.MaxBlockDepth + 1} deep", ex.Message);
    }

    // A byte past ASCII is named as '?', as decoding the tag always named it.
    [Theory]
    [InlineData(new byte[] { 0x5A, 0x5A, 0x5A, 0x5A }, "ZZZZ")]
    [InlineData(new byte[] { 0x50, 0x41, 0xC3, 0x4B }, "PA?K")]
    [InlineData(new byte[] { 0x70, 0x61, 0x63, 0x6B }, "pack")]
    public void Read_UnknownTag_ThrowsFormatExceptionNamingIt(byte[] tag, string named)
    {
        var ex = Assert.Throws<FormatException>(() => new TestSerializer().Read(new MemoryStream([.. tag, 0, 0, 0, 0])));

        Assert.Equal($"Unknown block tag '{named}'.", ex.Message);
    }

    // The tag itself, and an unknown tag's size, cut short: the stream's end is reported before the tag.
    [Theory]
    [InlineData(new byte[] { 0x50, 0x41 })]
    [InlineData(new byte[] { 0x5A, 0x5A, 0x5A, 0x5A, 0x00, 0x00 })]
    public void Read_TagOrSizeCutShort_ThrowsEndOfStreamException(byte[] data) =>
        Assert.Throws<EndOfStreamException>(() => new TestSerializer().Read(new MemoryStream(data)));

    [Fact]
    public void Archive_LoadBlocksNestedPastTheMaximum_ThrowsFormatException() =>
        Assert.Throws<FormatException>(() => Archive.Load(new MemoryStream(NestedPacks(10_000)), GameVersion.BFBB));

    // Writing doesn't hold a tree to MaxBlockDepth, but a tree too deep for the thread's stack throws
    // rather than ending the process. A 256 KB thread keeps the depth that takes small and fixed.
    [Fact]
    public void Write_TreeTooDeepForTheStack_ThrowsInsufficientExecutionStackException()
    {
        var serializer = new TestSerializer();
        Block root = serializer.CreateBlock<Package>();
        var deepest = root;
        for (int i = 1; i < 20_000; i++)
        {
            var child = serializer.CreateBlock<Package>();
            deepest.Children.Add(child);
            deepest = child;
        }

        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() => serializer.Write(new MemoryStream(), [root])),
            maxStackSize: 256 * 1024);
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
    }

    [Fact]
    public void Write_TreeNestedPastTheMaximumButWithinTheStack_WritesIt()
    {
        var serializer = new TestSerializer();
        Block root = serializer.CreateBlock<Package>();
        var deepest = root;
        for (int i = 1; i <= Serializer.MaxBlockDepth; i++)
        {
            var child = serializer.CreateBlock<Package>();
            deepest.Children.Add(child);
            deepest = child;
        }
        using var stream = new MemoryStream();

        serializer.Write(stream, [root]);

        Assert.Equal(NestedPacks(Serializer.MaxBlockDepth + 1), stream.ToArray());
    }
}
