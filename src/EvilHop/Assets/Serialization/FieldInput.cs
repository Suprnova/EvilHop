using EvilHop.Primitives;
using System.Buffers.Binary;
using System.Globalization;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Made-up bytes for a codec to read, given as the values of the fields that matter: every other byte is zero.
/// </summary>
/// <remarks>
/// <para>
/// Written as <c>Physical.PlatformType=12 Motion.Type=6</c>, with each index in place
/// (<c>Bounds[0].Kind=2</c>) and numbers in decimal. Fields are named rather than placed at an offset, so an input means
/// the same thing under a profile that moves them.
/// </para>
/// <para>
/// Reads no codec names share the path <see cref="FieldMap.Unnamed"/>, so one after the first is given by its number:
/// <c>Entries[0].Unnamed#2=5</c>. Bytes read as they are take the number as their first four, little-endian.
/// <c>End=n</c> ends the bytes at <c>n</c>, for a codec that reads what is left.
/// </para>
/// </remarks>
internal sealed class FieldInput
{
    /// <summary>How many bytes an input holds unless it says otherwise: more than any codec needs of one.</summary>
    public const int DefaultLength = 1024;

    private const string End = nameof(End);

    private readonly Dictionary<string, uint> _values = new(StringComparer.Ordinal);

    /// <summary>The input whose every byte is zero.</summary>
    public static FieldInput Zero { get; } = new("");

    /// <exception cref="FormatException"><paramref name="text"/> isn't written as the remarks say.</exception>
    public FieldInput(string text)
    {
        Text = text;
        foreach (string setting in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (setting.Split('=') is not [var path, var number]
                || !uint.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out uint value))
                throw new FormatException($"'{setting}' isn't a field's path, '=' and a number.");

            if (path is End) Length = checked((int)value);
            else _values.Add(path, value);
        }
    }

    /// <summary>The input as written.</summary>
    public string Text { get; }

    /// <summary>The fields it gives a value.</summary>
    public IEnumerable<string> Fields => _values.Keys;

    /// <summary>How many bytes there are to read.</summary>
    public int Length { get; } = DefaultLength;

    /// <summary>
    /// Writes the value given for the field <paramref name="path"/>, if there is one, where <paramref name="stream"/> is
    /// about to read it as a <paramref name="kind"/> in <paramref name="order"/>.
    /// </summary>
    /// <param name="stream">The stream being read, left where it was.</param>
    /// <param name="path">The field's path.</param>
    /// <param name="kind">How the field is read.</param>
    /// <param name="order">The byte order it is read in.</param>
    /// <param name="reads">The reads made so far, which say how many unnamed ones share the path.</param>
    /// <exception cref="InvalidOperationException">The field is neither an integer nor bytes.</exception>
    public void Provide(Stream stream, string path, FieldKind kind, Endianness order, IReadOnlyList<FieldEntry> reads)
    {
        if (_values.Count == 0 || !_values.TryGetValue(KeyOf(path, reads), out uint value)) return;

        if (kind is FieldKind.Bytes) (kind, order) = (FieldKind.U32, Endianness.Little);
        int size = SizeOf(kind) ?? throw new InvalidOperationException($"{path} is read as a {kind}, which an input can't give a number.");
        if (stream.Length - stream.Position < size) return;

        Span<byte> bytes = stackalloc byte[sizeof(uint)];
        if (order is Endianness.Big) BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        else BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);

        stream.Write(order is Endianness.Big ? bytes[^size..] : bytes[..size]);
        stream.Position -= size;
    }

    /// <summary>
    /// What an input calls the field at <paramref name="path"/>, read after <paramref name="reads"/>: its path, and its
    /// number among the unnamed reads that share it.
    /// </summary>
    public static string KeyOf(string path, IReadOnlyList<FieldEntry> reads)
    {
        if (!path.EndsWith(FieldMap.Unnamed, StringComparison.Ordinal)) return path;
        int before = reads.Count(read => read.Path == path);
        return before == 0 ? path : string.Create(CultureInfo.InvariantCulture, $"{path}#{before + 1}");
    }

    /// <summary>The bytes an integer of <paramref name="kind"/> takes, or <see langword="null"/> for anything else.</summary>
    public static int? SizeOf(FieldKind kind) => kind switch
    {
        FieldKind.U8 or FieldKind.S8 => 1,
        FieldKind.S16 or FieldKind.U16 => 2,
        FieldKind.S32 or FieldKind.U32 => 4,
        _ => null,
    };
}
