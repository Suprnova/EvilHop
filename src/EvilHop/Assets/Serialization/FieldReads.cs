using EvilHop.Common;
using EvilHop.Primitives;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Reads that name the field they read, for <see cref="FieldMap"/>. Each costs a null check when no
/// map is being built.
/// </summary>
/// <remarks>
/// A read that assigns a member takes a setter, <c>reader.ReadSingle(v => asset.Seconds = v)</c>,
/// and is named for the member it assigns: the compiler passes the setter's source text, and the
/// path is what follows its variable (<c>Physical.Loop</c> for <c>v => asset.Physical.Loop = v</c>),
/// parsed only when a map is being built. A read into a local, or into an element of a list, takes
/// its name built with <see langword="nameof"/>: a member of a <c>Physical</c> surface under
/// <see cref="PhysicalPrefix"/>. A nested type's reads are named inside a <c>Field</c> scope, which
/// prefixes the member's or element's path.
/// </remarks>
internal static class FieldReads
{
    /// <summary>The path prefix of a member of a <c>Physical</c> surface.</summary>
    public const string PhysicalPrefix = nameof(Physical) + ".";

    extension(EndianReader reader)
    {
        /// <summary>
        /// Opens the scope of the member <paramref name="name"/>: the fields read until it is
        /// disposed are named under <c>name</c>.
        /// </summary>
        public FieldScope Field(string name)
        {
            reader.Recorder?.Push(name);
            return new FieldScope(reader.Recorder);
        }

        /// <summary>
        /// Opens the scope of the element at <paramref name="index"/> of <paramref name="name"/>:
        /// the fields read until it is disposed are named under <c>name[index]</c>.
        /// </summary>
        public FieldScope Field(string name, int index)
        {
            reader.Recorder?.Push($"{name}[{index}]");
            return new FieldScope(reader.Recorder);
        }

        /// <summary>
        /// Names the next read the element at <paramref name="index"/> of <paramref name="name"/>,
        /// for a list of primitives: <c>reader.Element(nameof(Items), i).ReadAssetId()</c>.
        /// </summary>
        /// <returns>This reader.</returns>
        public EndianReader Element(string name, int index)
        {
            reader.Recorder?.Name($"{name}[{index}]");
            return reader;
        }

        /// <summary>
        /// Reads the nested value of the member <paramref name="name"/> with <paramref name="read"/>, inside its scope,
        /// where a <c>Field(name)</c> scope can't wrap the read, such as in an initializer.
        /// </summary>
        public T Field<T>(string name, Func<EndianReader, T> read)
        {
            using (reader.Field(name)) return read(reader);
        }

        /// <summary>
        /// Reads the nested element at <paramref name="index"/> of <paramref name="name"/> with <paramref name="read"/>,
        /// inside its scope, where a <c>Field(name, index)</c> scope can't wrap the read, such as in a
        /// collection expression.
        /// </summary>
        public T Element<T>(string name, int index, Func<EndianReader, T> read)
        {
            using (reader.Field(name, index)) return read(reader);
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadByte"/>.</summary>
        public byte ReadByte(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadByte();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadSByte"/>.</summary>
        public sbyte ReadSByte(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadSByte();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadInt16"/>.</summary>
        public short ReadInt16(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadInt16();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadUInt16"/>.</summary>
        public ushort ReadUInt16(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadUInt16();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadInt32"/>.</summary>
        public int ReadInt32(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadInt32();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadUInt32"/>.</summary>
        public uint ReadUInt32(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadUInt32();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadSingle"/>.</summary>
        public float ReadSingle(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadSingle();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadVector2"/>.</summary>
        public Vector2 ReadVector2(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadVector2();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadVector3"/>.</summary>
        public Vector3 ReadVector3(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadVector3();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadRgb"/>.</summary>
        public Rgb ReadRgb(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadRgb();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadRgb24"/>.</summary>
        public Rgb ReadRgb24(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadRgb24();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadRgba"/>.</summary>
        public Rgba ReadRgba(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadRgba();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadRgba32"/>.</summary>
        public Rgba ReadRgba32(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadRgba32();
        }

        /// <summary>Reads <paramref name="name"/> with <see cref="EndianReader.ReadAssetId"/>.</summary>
        public AssetId ReadAssetId(string name)
        {
            reader.Recorder?.Name(name);
            return reader.ReadAssetId();
        }

        /// <summary>Reads <paramref name="count"/> bytes as <paramref name="name"/>.</summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public byte[] ReadBytes(long count, string name)
        {
            if (count < 0) throw NegativeLength(count, name);
            reader.Recorder?.Name(name);
            return reader.ReadBytes(count);
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadByte"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadByte(Action<byte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSByte"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadSByte(Action<sbyte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadSByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt16"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadInt16(Action<short> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt16"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadUInt16(Action<ushort> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadUInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt32"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadInt32(Action<int> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadUInt32(Action<uint> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadUInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSingle"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadSingle(Action<float> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadSingle());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector2"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadVector2(Action<Vector2> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadVector2());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector3"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadVector3(Action<Vector3> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadVector3());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadRgb(Action<Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadRgb());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb24"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadRgb24(Action<Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadRgb24());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadRgba(Action<Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadRgba());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba32"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadRgba32(Action<Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadRgba32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadAssetId"/> into the member <paramref name="set"/>
        /// assigns, named for that member.
        /// </summary>
        public void ReadAssetId(Action<AssetId> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadAssetId());
        }

        /// <summary>
        /// Reads <paramref name="count"/> bytes into the member <paramref name="set"/> assigns, named
        /// for that member.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void ReadBytes(long count, Action<byte[]> set, [CallerArgumentExpression(nameof(set))] string setter = "")
        {
            if (count < 0) throw NegativeLength(count, SetterPath(setter));
            reader.Recorder?.Name(SetterPath(setter));
            set(reader.ReadBytes(count));
        }

        /// <summary>
        /// Skips <paramref name="count"/> bytes of padding, named for the field before it.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void SkipPadding(long count)
        {
            if (count < 0) throw NegativeLength(count, "Padding");
            reader.Recorder?.NamePadding();
            reader.SkipBytes(count);
        }

        /// <summary>
        /// Skips <paramref name="count"/> bytes the game fills in at load time, a pointer, handle or
        /// cache stored as zero, named <paramref name="name"/> on the <see cref="FieldSurface.Runtime"/> surface.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void SkipRuntime(long count, string name)
        {
            if (count < 0) throw NegativeLength(count, name);
            reader.Recorder?.NameRuntime(name);
            reader.SkipBytes(count);
        }

        /// <summary>
        /// Reads every remaining byte as <paramref name="name"/>, bytes no surface models.
        /// </summary>
        public byte[] ReadUnmodeled(string name)
        {
            reader.Recorder?.NameUnmodeled(name);
            return reader.ReadRemainingBytes();
        }

        /// <summary>
        /// Reads every remaining byte as the asset's <see cref="FieldMap.UnparsedTail"/>.
        /// </summary>
        public byte[] ReadUnparsedTail() => reader.ReadUnmodeled(FieldMap.UnparsedTail);

        /// <summary>
        /// Reads <paramref name="count"/> bytes as the asset's <see cref="FieldMap.UnparsedTail"/>, for a tail that
        /// something follows, such as a dynamic's body before its links.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public byte[] ReadUnparsedTail(long count)
        {
            if (count < 0) throw NegativeLength(count, FieldMap.UnparsedTail);
            reader.Recorder?.NameUnmodeled(FieldMap.UnparsedTail);
            return reader.ReadBytes(count);
        }
    }

    /// <summary>
    /// A length below zero, which a codec reads or works out from the asset's own bytes: bad data, where
    /// <see cref="EndianReader"/>'s <see cref="ArgumentOutOfRangeException"/> would blame the caller.
    /// </summary>
    private static InvalidDataException NegativeLength(long count, string name) =>
        new($"{name} has a negative length, {count}.");

    /// <summary>
    /// Each setter's path, parsed once. A setter is source text the compiler passes, so there are as
    /// many as there are reads in the codecs, and a map built reads them again for every field.
    /// </summary>
    private static readonly ConcurrentDictionary<string, string> SetterPaths = new(StringComparer.Ordinal);

    /// <summary>
    /// The path of the member a setter lambda assigns, from its source text:
    /// <c>v => asset.Physical.Loop = v != 0</c> is <c>Physical.Loop</c>.
    /// </summary>
    /// <remarks>Parsed once per setter: one that throws isn't kept, so it throws again.</remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="setter"/> isn't a lambda assigning a member of a variable, or the member is a private field.
    /// </exception>
    internal static string SetterPath(string setter) => SetterPaths.GetOrAdd(setter, ParseSetterPath);

    /// <inheritdoc cref="SetterPath"/>
    private static string ParseSetterPath(string setter)
    {
        int arrow = setter.IndexOf("=>", StringComparison.Ordinal);
        int assign = arrow < 0 ? -1 : setter.IndexOf(" = ", arrow, StringComparison.Ordinal);
        string target = assign < 0 ? "" : setter[(arrow + 2)..assign].Trim();
        int member = target.IndexOf('.', StringComparison.Ordinal);
        if (member < 0 || !target.All(c => char.IsLetterOrDigit(c) || c is '_' or '.' or '[' or ']'))
            throw new ArgumentException($"'{setter}' doesn't assign a member of a variable.", nameof(setter));
        if (target[(member + 1)..].Split('.').Any(segment => segment.StartsWith('_')))
            throw new ArgumentException($"'{setter}' assigns a private field, which has no member path.", nameof(setter));
        return target[(member + 1)..];
    }
}
