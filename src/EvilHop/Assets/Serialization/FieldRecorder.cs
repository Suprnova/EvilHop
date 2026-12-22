using EvilHop.Primitives;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Records each read an <see cref="EndianReader"/> makes from <paramref name="stream"/> as a
/// <see cref="FieldEntry"/>, to build an asset's <see cref="FieldMap"/>, with the bytes no read names in
/// <paramref name="endianness"/>. Given an <paramref name="input"/>, each read finds the value it holds for its field,
/// written to <paramref name="stream"/> just before the read.
/// </summary>
/// <remarks>
/// Only the outermost read is a field: a <see cref="EndianReader.ReadVector3"/> is one
/// <see cref="FieldKind.Vector3"/>, not three <see cref="FieldKind.F32"/>s. A field's path is the
/// open scopes joined with its name, and a path through <c>Physical</c> is on the
/// <see cref="FieldSurface.Physical"/> surface.
/// </remarks>
internal sealed class FieldRecorder(Stream stream, Endianness endianness, FieldInput? input = null)
{
    private const string Padding = nameof(Padding);

    /// <summary>The stream being read: the asset's, or a copy of its bytes from <see cref="_origin"/> on.</summary>
    private Stream _stream = stream;
    private long _origin;

    private readonly List<FieldEntry> _reads = [];
    private bool _inOrder = true;
    /// <summary>Each open scope's path, the scopes before it joined in: a field's path is the innermost's and its name.</summary>
    private readonly List<string> _scopes = [];
    private int _depth;
    private Naming? _next;
    private string? _lastPath;

    /// <summary>What the next read's field is.</summary>
    private readonly record struct Naming(string Path, FieldSurface Surface, Type? EnumType = null, bool IsBaseType = false);

    /// <summary>
    /// Names the next read's field <paramref name="name"/>, under the open scopes, which stores a value of
    /// <paramref name="enumType"/> if it is given.
    /// </summary>
    public void Name(string name, Type? enumType = null)
    {
        string path = PathOf(name);
        _next = new Naming(path, SurfaceOf(path), enumType);
    }

    /// <summary>Names the next read's field <paramref name="name"/>, under the open scopes, as a runtime base type.</summary>
    public void NameBaseType(string name)
    {
        string path = PathOf(name);
        _next = new Naming(path, SurfaceOf(path), IsBaseType: true);
    }

    /// <summary>Names the next read's field <paramref name="name"/>, under the open scopes, as bytes no surface models.</summary>
    public void NameUnmodeled(string name) => _next = new Naming(PathOf(name), FieldSurface.Unmodeled);

    /// <summary>Names the next read's field <paramref name="name"/>, under the open scopes, as a slot the game fills at runtime.</summary>
    public void NameRuntime(string name) => _next = new Naming(PathOf(name), FieldSurface.Runtime);

    /// <summary>Names the next read's field as padding after the last field read.</summary>
    public void NamePadding() =>
        _next = new Naming(_lastPath is null ? PathOf(Padding) : $"{_lastPath}.{Padding}", FieldSurface.Unmodeled);

    /// <summary>Opens the scope <paramref name="segment"/>: a member, or an element <c>name[index]</c>.</summary>
    public void Push(string segment) => _scopes.Add(PathOf(segment));

    /// <summary>Closes the innermost scope.</summary>
    public void Pop() => _scopes.RemoveAt(_scopes.Count - 1);

    /// <summary>
    /// Records the reads from here on, made from <paramref name="copy"/>, as reads of the bytes it was decoded from:
    /// the asset's from <paramref name="origin"/> on.
    /// </summary>
    public void Follow(Stream copy, long origin) => (_stream, _origin) = (copy, origin);

    /// <summary>Every read recorded, in the order made, including those a later read of the same bytes replaces.</summary>
    public IReadOnlyList<FieldEntry> Reads => _reads;

    /// <summary>
    /// Starts a read of a <paramref name="kind"/> in <paramref name="order"/>, returning the position it starts at.
    /// An outermost read finds the value <c>input</c> gives its field, if it gives one.
    /// </summary>
    public long Enter(FieldKind kind, Endianness order)
    {
        if (_depth++ == 0) input?.Provide(_stream, _next?.Path ?? PathOf(FieldMap.Unnamed), kind, order, _reads);
        return Position;
    }

    private long Position => _origin + _stream.Position;

    /// <summary>
    /// Ends the read that started at <paramref name="start"/> in <paramref name="order"/>, recording it if it is outermost.
    /// </summary>
    public void Exit(long start, FieldKind kind, Endianness order)
    {
        if (--_depth > 0) return;

        var named = _next ?? new Naming(PathOf(FieldMap.Unnamed), FieldSurface.Logical);
        _next = null;
        if (Position <= start) return;

        var field = new FieldEntry((uint)start, (uint)(Position - start), named.Path, named.Surface, kind, order)
        {
            EnumType = named.EnumType,
            IsBaseType = named.IsBaseType,
        };
        if (_reads.Count > 0 && field.Offset < _reads[^1].End) _inOrder = false;
        _reads.Add(field);
        _lastPath = named.Path;
    }

    /// <summary>
    /// The map of a <paramref name="length"/>-byte asset from the reads recorded so far, with the
    /// bytes between them <see cref="FieldMap.Unread"/> and the bytes after them
    /// <see cref="FieldMap.UnparsedTail"/>.
    /// </summary>
    public FieldMap Build(uint length)
    {
        var read = _inOrder ? _reads : LastReadOfEachByte();
        var fields = new List<FieldEntry>(read.Count + 1);
        uint end = 0;
        foreach (var field in read)
        {
            if (field.Offset > end) fields.Add(Unmodeled(end, field.Offset, FieldMap.Unread));
            fields.Add(field);
            end = field.End;
        }
        if (length > end) fields.Add(Unmodeled(end, length, FieldMap.UnparsedTail));
        return new FieldMap(fields, length);
    }

    private string PathOf(string name) => _scopes.Count == 0 ? name : $"{_scopes[^1]}.{name}";

    /// <summary>Physical when a segment of <paramref name="path"/> is <c>Physical</c> exactly, logical otherwise.</summary>
    private static FieldSurface SurfaceOf(string path)
    {
        var span = path.AsSpan();
        foreach (var segment in span.Split('.'))
            if (span[segment].SequenceEqual(nameof(Physical))) return FieldSurface.Physical;
        return FieldSurface.Logical;
    }

    /// <summary>
    /// The reads no later read overlaps, in offset order: a read of bytes already read replaces every
    /// field it overlaps, whole.
    /// </summary>
    /// <remarks>
    /// A read is replaced exactly when a later read overlaps it, whether or not that one is replaced in
    /// turn, so the reads are walked from the last back, each claiming the bytes no later read has.
    /// A read survives when it claims all of its own. Its bytes are cut at every read's start and end
    /// into segments, and each segment is claimed once, skipped past after, so a codec reading back
    /// to front costs n log n, not the n squared of keeping the fields sorted as each read arrives.
    /// </remarks>
    private List<FieldEntry> LastReadOfEachByte()
    {
        uint[] cuts = [.. _reads.SelectMany(read => new[] { read.Offset, read.End }).Distinct().Order()];

        // nextUnclaimed[s] leads, through the segments claimed since, to the first unclaimed segment
        // from s; the last cut stands for "none left".
        int[] nextUnclaimed = new int[cuts.Length];
        for (int s = 0; s < nextUnclaimed.Length; s++) nextUnclaimed[s] = s;

        var survivors = new List<FieldEntry>();
        for (int i = _reads.Count - 1; i >= 0; i--)
        {
            var read = _reads[i];
            int first = Array.BinarySearch(cuts, read.Offset);
            int last = Array.BinarySearch(cuts, read.End);

            int claimed = 0;
            for (int s = FirstUnclaimed(nextUnclaimed, first); s < last; s = FirstUnclaimed(nextUnclaimed, s + 1))
            {
                nextUnclaimed[s] = s + 1;
                claimed++;
            }
            if (claimed == last - first) survivors.Add(read);
        }

        survivors.Sort((a, b) => a.Offset.CompareTo(b.Offset));
        return survivors;
    }

    private static int FirstUnclaimed(int[] nextUnclaimed, int segment)
    {
        int root = segment;
        while (nextUnclaimed[root] != root) root = nextUnclaimed[root];

        // Point every segment passed straight at the answer, so the next walk through them is one step.
        while (segment != root)
        {
            int next = nextUnclaimed[segment];
            nextUnclaimed[segment] = root;
            segment = next;
        }
        return root;
    }

    private FieldEntry Unmodeled(uint start, uint end, string path) =>
        new(start, end - start, path, FieldSurface.Unmodeled, FieldKind.Bytes, endianness);
}

/// <summary>
/// One read in progress on a recorded <see cref="EndianReader"/>; a no-op when none is recorded.
/// </summary>
internal readonly ref struct FieldRead(FieldRecorder? recorder, FieldKind kind, Endianness endianness)
{
    private readonly long _start = recorder?.Enter(kind, endianness) ?? 0;

    public void Dispose() => recorder?.Exit(_start, kind, endianness);
}

/// <summary>
/// A scope opened by a <c>Field</c> read of <see cref="FieldReads"/>, closed on dispose; a no-op when none is recorded.
/// </summary>
internal readonly ref struct FieldScope(FieldRecorder? recorder)
{
    public void Dispose() => recorder?.Pop();
}
