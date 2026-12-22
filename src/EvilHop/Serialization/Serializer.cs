using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization.Sniffing;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace EvilHop.Serialization;

/// <summary>
/// Reads and writes HIP archives.
/// </summary>
/// <remarks>
/// Every game agrees on the same block envelope - tag, size, fields, then children until the
/// declared size is consumed - and a <see cref="FormatProfile"/> carries the handful of quirks
/// that envelope alone doesn't resolve.
/// </remarks>
public abstract partial class Serializer
{
    private readonly record struct BlockHandler(
        Func<Block> Create,
        Action<EndianReader, Block, uint>? ReadFields,
        Action<EndianWriter, Block>? WriteFields
    );

    private readonly Dictionary<string, BlockHandler> _handlers = [];
    private readonly Dictionary<Type, Func<Block>> _creators = [];

    /// <summary>The length of a block's tag on disk, in bytes.</summary>
    private const int TagSize = 4;

    /// <summary>The length of the tag and size each block starts with, read and written at once.</summary>
    private const int EnvelopeSize = TagSize + sizeof(uint);

    /// <summary>
    /// The format quirks and game identity this serializer reads with.
    /// </summary>
    public FormatProfile Profile { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="Serializer"/>, registering all twenty official base
    /// <see cref="Block"/> types plus the unofficial <see cref="HIPB"/> compatibility block.
    /// </summary>
    /// <param name="profile">The format quirks and game identity this serializer reads with.</param>
    protected Serializer(FormatProfile profile)
    {
        Profile = profile;

        RegisterBlock(static () => new HIPA());

        RegisterBlock(static () => new Package());
        RegisterBlock(static () => new PackageVersion(), ReadPackageVersion, WritePackageVersion);
        RegisterBlock(static () => new PackageFlags(), ReadPackageFlags, WritePackageFlags);
        RegisterBlock(static () => new PackageCount(), ReadPackageCount, WritePackageCount);
        RegisterBlock(static () => new PackageCreated(), ReadPackageCreated, WritePackageCreated);
        RegisterBlock(static () => new PackageModified(), ReadPackageModified, WritePackageModified);
        RegisterBlock(static () => new PackagePlatform(), ReadPackagePlatform, WritePackagePlatform);

        RegisterBlock(static () => new Dictionary());
        RegisterBlock(static () => new AssetTable());
        RegisterBlock(static () => new AssetInf(), ReadAssetInf, WriteAssetInf);
        RegisterBlock(static () => new AssetHeader(), ReadAssetHeader, WriteAssetHeader);
        RegisterBlock(static () => new AssetDebug(), ReadAssetDebug, WriteAssetDebug);
        RegisterBlock(static () => new LayerTable());
        RegisterBlock(static () => new LayerInf(), ReadLayerInf, WriteLayerInf);
        RegisterBlock(static () => new LayerHeader(), ReadLayerHeader, WriteLayerHeader);
        RegisterBlock(static () => new LayerDebug(), ReadLayerDebug, WriteLayerDebug);

        RegisterBlock(static () => new AssetStream());
        RegisterBlock(static () => new StreamHeader(), ReadStreamHeader, WriteStreamHeader);
        RegisterBlock(static () => new StreamData(), ReadStreamData, WriteStreamData);

        // Unofficial: appended after every other root block by HipHopFile, a community tool - never
        // part of the official format, but any game's archive can carry one.
        RegisterBlock(static () => new HIPB(), ReadHIPB, WriteHIPB);
    }

    /// <summary>
    /// Registers a <typeparamref name="T"/> <see cref="Block"/>'s creation, read, and write
    /// handlers to its <see cref="Block.Tag"/>, replacing whatever was there.
    /// </summary>
    /// <remarks>
    /// Blocks are made by <paramref name="create"/> rather than by reflection, so reading works when the
    /// consumer is trimmed or compiled ahead of time.
    /// </remarks>
    /// <typeparam name="T">The <see cref="Block"/> type to register.</typeparam>
    /// <param name="create">Creates an empty <typeparamref name="T"/>, for reading one and for <see cref="CreateBlock{T}"/>.</param>
    /// <param name="readFields">Reads the block's type-specific fields, if any.</param>
    /// <param name="writeFields">Writes the block's type-specific fields, if any.</param>
    protected void RegisterBlock<T>(
        Func<T> create,
        Action<EndianReader, T, uint>? readFields = null,
        Action<EndianWriter, T>? writeFields = null) where T : Block
    {
        ArgumentNullException.ThrowIfNull(create);

        _creators[typeof(T)] = create;
        _handlers[create().Tag] = new BlockHandler(
            create,
            readFields != null ? (r, b, s) => readFields(r, (T)b, s) : null,
            writeFields != null ? (w, b) => writeFields(w, (T)b) : null
        );
    }

    /// <summary>
    /// Creates a standalone block of type <typeparamref name="T"/>. Consumers populate its fields
    /// via property assignment.
    /// </summary>
    /// <typeparam name="T">The <see cref="Block"/> type to create.</typeparam>
    /// <returns>A new instance of <typeparamref name="T"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no block of type <typeparamref name="T"/> is registered.</exception>
    public T CreateBlock<T>() where T : Block =>
        _creators.TryGetValue(typeof(T), out var create)
            ? (T)create()
            : throw new InvalidOperationException($"No block of type {typeof(T).Name} is registered.");

    /// <summary>
    /// Reads a HIP archive from <paramref name="stream"/>, producing an ordered list of root
    /// blocks (typically four: HIPA, PACK, DICT, STRM). Closes <paramref name="stream"/> before
    /// returning.
    /// </summary>
    /// <param name="stream">The stream to read the archive from.</param>
    /// <returns>The ordered list of root <see cref="Block"/>s read from the stream.</returns>
    /// <exception cref="FormatException">
    /// Thrown when a block has an unrecognized tag, a block's content doesn't consume exactly
    /// the number of bytes its Size field declares, or blocks nest deeper than <see cref="MaxBlockDepth"/>.
    /// </exception>
    public Collection<Block> Read(Stream stream)
    {
        using var reader = new EndianReader(stream, Endianness.Big);

        var roots = new Collection<Block>();
        while (reader.BaseStream.Position < reader.BaseStream.Length)
            roots.Add(ReadBlock(reader));

        return roots;
    }

    /// <summary>
    /// Reads one block, including its children, from the current position of <paramref name="reader"/>.
    /// </summary>
    /// <param name="reader">The reader to read the block from.</param>
    /// <returns>The <see cref="Block"/> read from the stream, including its children.</returns>
    /// <exception cref="FormatException">
    /// Thrown when the block's tag has no registered handler, its content doesn't consume exactly
    /// the number of bytes its Size field declares, or its blocks nest deeper than <see cref="MaxBlockDepth"/>.
    /// </exception>
    [SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Dispatch internal; only ever called by Read/Write with values they just built.")]
    protected Block ReadBlock(EndianReader reader) => ReadBlock(reader, depth: 1);

    /// <summary>
    /// The deepest a block may nest when read, counting a root block as 1. Official archives nest at
    /// most 4 deep (<c>DICT</c>, <c>ATOC</c>, <c>AHDR</c>, <c>ADBG</c>).
    /// </summary>
    /// <remarks>
    /// Reading recurses once per level, so a file of nested headers alone, 8 bytes a level, would
    /// otherwise decide how deep the stack goes: 10,000 levels overflow the 1 MB stack of a Windows
    /// main thread and end the process.
    /// </remarks>
    public const int MaxBlockDepth = 32;

    private Block ReadBlock(EndianReader reader, int depth)
    {
        // The tag is looked up from the stack, and named by the registered key, so reading a block
        // allocates no tag; only an unknown one is made a string, for its error.
        Span<byte> envelope = stackalloc byte[EnvelopeSize];
        reader.ReadBytes(envelope);
        Span<char> tagChars = stackalloc char[TagSize];
        Encoding.ASCII.GetChars(envelope[..TagSize], tagChars);
        uint size = reader.Endianness == Endianness.Big
            ? BinaryPrimitives.ReadUInt32BigEndian(envelope[TagSize..])
            : BinaryPrimitives.ReadUInt32LittleEndian(envelope[TagSize..]);
        long contentStart = reader.BaseStream.Position;

        if (!_handlers.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(tagChars, out string? tag, out var handler))
            throw new FormatException($"Unknown block tag '{new string(tagChars)}'.");
        if (depth > MaxBlockDepth)
            throw new FormatException(
                $"Block '{tag}' at offset {contentStart} nests {depth} deep, past the {MaxBlockDepth} a block may.");

        Block block = handler.Create();
        handler.ReadFields?.Invoke(reader, block, size);

        while ((reader.BaseStream.Position - contentStart) < size)
            block.Children.Add(ReadBlock(reader, depth + 1));

        if ((reader.BaseStream.Position - contentStart) != size)
            throw new FormatException(
                $"Block '{tag}' at offset {contentStart}: consumed {reader.BaseStream.Position - contentStart} content bytes, expected {size}.");

        return block;
    }

    /// <summary>
    /// Reads a block's 4-byte ASCII tag from the current position of <paramref name="reader"/>.
    /// </summary>
    /// <param name="reader">The reader to read the tag from.</param>
    /// <returns>The 4-character tag.</returns>
    [SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Dispatch internal; only ever called by Read/Write with values they just built.")]
    protected internal static string ReadTag(BinaryReader reader) => Encoding.ASCII.GetString(reader.ReadBytes(4));

    /// <summary>
    /// Writes an ordered list of root blocks to <paramref name="stream"/> as a HIP archive. Closes
    /// <paramref name="stream"/> before returning.
    /// </summary>
    /// <param name="stream">
    /// The stream to write the archive to. It is written from start to end, never sought, so it need
    /// not support seeking.
    /// </param>
    /// <param name="roots">The ordered list of root <see cref="Block"/>s to write.</param>
    /// <exception cref="FormatException">
    /// Thrown when a block has no registered handler. The roots before its own are already written.
    /// </exception>
    /// <exception cref="InsufficientExecutionStackException">
    /// Thrown when blocks nest too deep to write on this thread's stack. The roots before its own are
    /// already written.
    /// </exception>
    public void Write(Stream stream, IEnumerable<Block> roots)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(roots);

        using var writer = new EndianWriter(stream, Endianness.Big);
        foreach (var root in roots)
            WriteBlock(writer, root);
    }

    /// <summary>
    /// The length of <paramref name="roots"/> as <see cref="Write"/> writes them, through
    /// <paramref name="last"/>; <paramref name="last"/> is counted after them all if it isn't one.
    /// </summary>
    internal long MeasureThrough(IReadOnlyList<Block> roots, Block last)
    {
        using var counter = new LengthCounter();
        using var writer = new EndianWriter(counter, Endianness.Big);
        uint[] sizes = ArrayPool<uint>.Shared.Rent(InitialBlockCount);
        try
        {
            for (int i = 0; i < roots.Count && !ReferenceEquals(roots[i], last); i++)
            {
                int count = 0;
                Measure(roots[i], writer, counter, ref sizes, ref count);
            }
            int lastCount = 0;
            Measure(last, writer, counter, ref sizes, ref lastCount);
            return counter.Length;
        }
        finally
        {
            ArrayPool<uint>.Shared.Return(sizes);
        }
    }

    /// <summary>
    /// Writes one block, including its children, to the current position of <paramref name="writer"/>.
    /// </summary>
    /// <remarks>
    /// Each block's <c>Size</c> comes before its content, so the tree is measured first and then written
    /// straight through. Writing a placeholder and seeking back to fill it in would flush the stream at
    /// every block: <see cref="BinaryWriter.BaseStream"/> flushes when read, and a seek flushes a
    /// buffered stream, so a <see cref="FileStream"/> wrote each block on its own.
    /// </remarks>
    /// <param name="writer">The writer to write the block to.</param>
    /// <param name="block">The <see cref="Block"/> to write, including its children.</param>
    /// <exception cref="FormatException">
    /// Thrown when a block's tag has no registered handler. Nothing is written.
    /// </exception>
    /// <exception cref="InsufficientExecutionStackException">
    /// Thrown when <paramref name="block"/>'s children nest too deep to write on this thread's stack.
    /// Nothing is written. Writing doesn't hold a tree to <see cref="MaxBlockDepth"/>; this stops a tree
    /// built tens of thousands of levels deep from ending the process.
    /// </exception>
    [SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Dispatch internal; only ever called by Read/Write with values they just built.")]
    protected void WriteBlock(EndianWriter writer, Block block)
    {
        using var counter = new LengthCounter();
        using var measurer = new EndianWriter(counter, writer.Endianness);
        uint[] sizes = ArrayPool<uint>.Shared.Rent(InitialBlockCount);
        try
        {
            int count = 0;
            Measure(block, measurer, counter, ref sizes, ref count);
            int next = 0;
            WriteMeasured(writer, block, sizes, ref next);
        }
        finally
        {
            ArrayPool<uint>.Shared.Return(sizes);
        }
    }

    /// <summary>The blocks the first array of sizes holds: more than an archive's roots have, short of a big one's.</summary>
    private const int InitialBlockCount = 256;

    /// <summary>
    /// Writes <paramref name="block"/> and its children to <paramref name="writer"/> over
    /// <paramref name="counter"/>, recording each one's content size in <paramref name="sizes"/> in the
    /// order <see cref="WriteMeasured"/> writes them, from <paramref name="count"/>.
    /// </summary>
    private void Measure(Block block, EndianWriter writer, LengthCounter counter, ref uint[] sizes, ref int count)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var handler = HandlerFor(block);

        WriteEnvelope(writer, block.Tag, size: 0);
        long contentStart = counter.Length;

        int index = count++;
        if (index == sizes.Length)
        {
            uint[] grown = ArrayPool<uint>.Shared.Rent(sizes.Length * 2);
            sizes.CopyTo(grown, 0);
            ArrayPool<uint>.Shared.Return(sizes);
            sizes = grown;
        }

        handler.WriteFields?.Invoke(writer, block);
        // By index: BlockChildren's enumerator is an interface, so a foreach would allocate one per block.
        var children = block.Children;
        for (int i = 0; i < children.Count; i++)
            Measure(children[i], writer, counter, ref sizes, ref count);

        sizes[index] = (uint)(counter.Length - contentStart);
    }

    /// <summary>Writes <paramref name="block"/> and its children with the sizes <see cref="Measure"/> recorded, from <paramref name="next"/>.</summary>
    private void WriteMeasured(EndianWriter writer, Block block, uint[] sizes, ref int next)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var handler = HandlerFor(block);

        WriteEnvelope(writer, block.Tag, sizes[next++]);

        handler.WriteFields?.Invoke(writer, block);
        var children = block.Children;
        for (int i = 0; i < children.Count; i++)
            WriteMeasured(writer, children[i], sizes, ref next);
    }

    private BlockHandler HandlerFor(Block block) =>
        _handlers.TryGetValue(block.Tag, out var handler) ? handler : throw new FormatException($"Unknown block tag '{block.Tag}'.");

    private static void WriteEnvelope(EndianWriter writer, string tag, uint size)
    {
        // A registered tag is a block type's own, and so ASCII; one of another length is written as it encodes.
        Span<byte> envelope = stackalloc byte[EnvelopeSize];
        if (tag.Length == TagSize && Encoding.ASCII.TryGetBytes(tag, envelope, out _))
        {
            if (writer.Endianness == Endianness.Big) BinaryPrimitives.WriteUInt32BigEndian(envelope[TagSize..], size);
            else BinaryPrimitives.WriteUInt32LittleEndian(envelope[TagSize..], size);
            writer.Write(envelope);
        }
        else
        {
            writer.Write(Encoding.ASCII.GetBytes(tag));
            writer.Write(size);
        }
    }

    /// <summary>A write-only <see cref="Stream"/> that counts the bytes written to it without keeping them.</summary>
    private sealed class LengthCounter : Stream
    {
        private long _length;

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _length;

        public override long Position
        {
            get => _length;
            set => throw new NotSupportedException();
        }

        public override void Write(byte[] buffer, int offset, int count) => _length += count;
        public override void Write(ReadOnlySpan<byte> buffer) => _length += buffer.Length;
        public override void WriteByte(byte value) => _length++;
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }

    /// <summary>
    /// Maps each registered block tag to its <c>ReadFields</c> and <c>WriteFields</c> delegates'
    /// <see cref="MethodInfo"/>s (<see langword="null"/> where a tag has no field reader or writer).
    /// Used by the contract test suite to detect when a serializer has replaced a base registration
    /// without declaring it.
    /// </summary>
    internal IReadOnlyDictionary<string, (MethodInfo? Read, MethodInfo? Write)> HandlerFingerprint() =>
        _handlers.ToDictionary(kv => kv.Key, kv => (kv.Value.ReadFields?.Method, kv.Value.WriteFields?.Method));

    /// <summary>
    /// Creates the concrete <see cref="Serializer"/> subclass for <paramref name="profile"/>'s
    /// <see cref="FormatProfile.Game"/>.
    /// </summary>
    /// <param name="profile">The profile to construct a serializer for.</param>
    /// <returns>A new serializer reading and writing with <paramref name="profile"/>.</returns>
    /// <exception cref="NotSupportedException">Thrown when no serializer exists for that game.</exception>
    public static Serializer Create(FormatProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        return profile.Game switch
        {
            GameVersion.N100F => new N100FSerializer(profile),
            GameVersion.BFBB => new BFBBSerializer(profile),
            GameVersion.Incredibles => new IncrediblesSerializer(profile),
            GameVersion.TSSM => new TSSMSerializer(profile),
            GameVersion.ROTU => new ROTUSerializer(profile),
            GameVersion.Ratatouille => new RatatouilleSerializer(profile),
            _ => throw new NotSupportedException($"No serializer exists for {profile.Game} yet.")
        };
    }

    /// <summary>
    /// Creates a block-only <see cref="Serializer"/> for <paramref name="game"/>, with no platform
    /// stated. It reads and writes blocks, but <see cref="Archive.OpenAssets()"/> refuses it.
    /// </summary>
    /// <param name="game">The game to create a serializer for.</param>
    /// <returns>A new serializer for <paramref name="game"/> that states no platform.</returns>
    /// <exception cref="NotSupportedException">Thrown when no serializer exists for that game.</exception>
    public static Serializer Create(GameVersion game) => Create(DefaultProfileFor(game));

    /// <summary>
    /// Creates a <see cref="Serializer"/> for <paramref name="game"/> built for <paramref name="platform"/>.
    /// </summary>
    /// <param name="game">The game to create a serializer for.</param>
    /// <param name="platform">The console the archives were built for.</param>
    /// <returns>A new serializer for <paramref name="game"/> that states <paramref name="platform"/>.</returns>
    /// <exception cref="NotSupportedException">Thrown when no serializer exists for that game.</exception>
    public static Serializer Create(GameVersion game, Platform platform) =>
        Create(DefaultProfileFor(game) with { Platform = platform });

    /// <summary>Returns <paramref name="game"/>'s <c>DefaultProfile</c>, which states no platform.</summary>
    /// <exception cref="NotSupportedException">Thrown when no serializer exists for that game.</exception>
    internal static FormatProfile DefaultProfileFor(GameVersion game) => game switch
    {
        GameVersion.N100F => N100FSerializer.DefaultProfile,
        GameVersion.BFBB => BFBBSerializer.DefaultProfile,
        GameVersion.Incredibles => IncrediblesSerializer.DefaultProfile,
        GameVersion.TSSM => TSSMSerializer.DefaultProfile,
        GameVersion.ROTU => ROTUSerializer.DefaultProfile,
        GameVersion.Ratatouille => RatatouilleSerializer.DefaultProfile,
        _ => throw new NotSupportedException($"No serializer exists for {game} yet.")
    };

    /// <summary>
    /// Best-effort inference of the <see cref="GameVersion"/>/<see cref="FormatProfile"/> a HIP/HOP
    /// stream needs, from its bytes alone - no serializer required up front. See
    /// <see cref="Sniffer.Sniff(Stream)"/> for the full scanning/scoring behavior.
    /// </summary>
    /// <param name="stream">
    /// The stream to sniff. Its <see cref="Stream.Position"/> is restored afterward when
    /// <see cref="Stream.CanSeek"/> is <see langword="true"/>; a non-seekable stream is left part-read,
    /// just past the start of its asset data, since those bytes can't be un-read from the real source.
    /// </param>
    /// <returns>The inferred <see cref="SniffResult"/>.</returns>
    public static SniffResult Sniff(Stream stream) => Sniffer.Sniff(stream);

    /// <summary>
    /// Infers a HIP/HOP stream's platform for a game the caller states. See
    /// <see cref="Sniffer.Sniff(Stream, GameVersion)"/>.
    /// </summary>
    /// <param name="stream"><inheritdoc cref="Sniff(Stream)" path="/param[@name='stream']"/></param>
    /// <param name="game">The game the caller states the stream was built for.</param>
    /// <returns>The inferred <see cref="SniffResult"/>.</returns>
    public static SniffResult Sniff(Stream stream, GameVersion game) => Sniffer.Sniff(stream, game);
}
