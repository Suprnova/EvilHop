using EvilHop.Common;
using EvilHop.Primitives;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace EvilHop.Assets.Serialization;

/// <summary>Assigns <paramref name="value"/> to a member of the struct <paramref name="target"/>.</summary>
internal delegate void RefAction<TTarget, in T>(ref TTarget target, T value) where TTarget : struct;

/// <summary>
/// Reads that name the field they read, for <see cref="FieldMap"/>. Each costs a null check when no
/// map is being built, and allocates nothing more than the read it names.
/// </summary>
/// <remarks>
/// A read that assigns a member takes the object and a static setter,
/// <c>reader.ReadSingle(asset, static (o, v) => o.Seconds = v)</c>, and is named for the member it
/// assigns: the compiler passes the setter's source text, and the path is what follows its first
/// parameter (<c>Physical.Loop</c> for <c>static (o, v) => o.Physical.Loop = v</c>), parsed only when a
/// map is being built. The setter is static so that it captures nothing: the compiler makes its delegate
/// once, where a setter capturing the object would allocate one at every read. A struct is passed
/// <see langword="ref"/>, <c>static (ref o, v) => o.Seconds = v</c>. A read into a local, or into an element of a list, takes
/// its name built with <see langword="nameof"/>: a member of a <c>Physical</c> surface under
/// <see cref="PhysicalPrefix"/>. A number no member holds, such as a size the codec works out again on write, is
/// named for what it is under the same prefix, <c>PhysicalPrefix + "FooterOffset"</c>. A nested type's reads are
/// named inside a <c>Field</c> scope, which prefixes the member's or element's path.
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
        /// Reads the nested value of the member <paramref name="name"/> with <paramref name="read"/>, passing it
        /// <paramref name="arg"/>, inside its scope, where a <c>Field(name)</c> scope can't wrap the read, such
        /// as in an initializer. <paramref name="arg"/> keeps <paramref name="read"/> from capturing it.
        /// </summary>
        public T Field<T, TArg>(string name, TArg arg, Func<EndianReader, TArg, T> read)
        {
            using (reader.Field(name)) return read(reader, arg);
        }

        /// <summary>
        /// Reads the nested element at <paramref name="index"/> of <paramref name="name"/> with <paramref name="read"/>,
        /// passing it <paramref name="arg"/>, inside its scope, where a <c>Field(name, index)</c> scope can't wrap
        /// the read, such as in a collection expression. <paramref name="arg"/> keeps <paramref name="read"/> from
        /// capturing it.
        /// </summary>
        public T Element<T, TArg>(string name, int index, TArg arg, Func<EndianReader, TArg, T> read)
        {
            using (reader.Field(name, index)) return read(reader, arg);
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
        /// Reads with <see cref="EndianReader.ReadByte"/> as the field <paramref name="name"/>, which stores a
        /// <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public TEnum ReadByte<TEnum>(string name) where TEnum : struct, Enum
        {
            reader.Recorder?.Name(name, typeof(TEnum));
            return ToEnum<TEnum>(reader.ReadByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt16"/> as the field <paramref name="name"/>, which stores a
        /// <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public TEnum ReadInt16<TEnum>(string name) where TEnum : struct, Enum
        {
            reader.Recorder?.Name(name, typeof(TEnum));
            return ToEnum<TEnum>(reader.ReadInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt16"/> as the field <paramref name="name"/>, which stores a
        /// <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public TEnum ReadUInt16<TEnum>(string name) where TEnum : struct, Enum
        {
            reader.Recorder?.Name(name, typeof(TEnum));
            return ToEnum<TEnum>(reader.ReadUInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt32"/> as the field <paramref name="name"/>, which stores a
        /// <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public TEnum ReadInt32<TEnum>(string name) where TEnum : struct, Enum
        {
            reader.Recorder?.Name(name, typeof(TEnum));
            return ToEnum<TEnum>(reader.ReadInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> as the field <paramref name="name"/>, which stores a
        /// <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public TEnum ReadUInt32<TEnum>(string name) where TEnum : struct, Enum
        {
            reader.Recorder?.Name(name, typeof(TEnum));
            return ToEnum<TEnum>(reader.ReadUInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadByte"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadByte<TTarget, TEnum>(TTarget target, Action<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(target, ToEnum<TEnum>(reader.ReadByte()));
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt16"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadInt16<TTarget, TEnum>(TTarget target, Action<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(target, ToEnum<TEnum>(reader.ReadInt16()));
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt16"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadUInt16<TTarget, TEnum>(TTarget target, Action<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(target, ToEnum<TEnum>(reader.ReadUInt16()));
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt32"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadInt32<TTarget, TEnum>(TTarget target, Action<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(target, ToEnum<TEnum>(reader.ReadInt32()));
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadUInt32<TTarget, TEnum>(TTarget target, Action<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(target, ToEnum<TEnum>(reader.ReadUInt32()));
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member, which stores a <typeparamref name="TEnum"/>'s own value.
        /// </summary>
        public void ReadUInt32<TTarget, TEnum>(ref TTarget target, RefAction<TTarget, TEnum> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
            where TEnum : struct, Enum
        {
            reader.Recorder?.Name(SetterPath(setter), typeof(TEnum));
            set(ref target, ToEnum<TEnum>(reader.ReadUInt32()));
        }

        /// <summary>
        /// Reads a runtime base type, the byte the game knows an object's class by, as the field <paramref name="name"/>.
        /// </summary>
        public byte ReadBaseType(string name)
        {
            reader.Recorder?.NameBaseType(name);
            return reader.ReadByte();
        }

        /// <summary>
        /// Reads a runtime base type, the byte the game knows an object's class by, into the member of
        /// <paramref name="target"/> that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadBaseType<TTarget>(TTarget target, Action<TTarget, byte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.NameBaseType(SetterPath(setter));
            set(target, reader.ReadByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadByte"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadByte<TTarget>(TTarget target, Action<TTarget, byte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadByte"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadByte<TTarget>(ref TTarget target, RefAction<TTarget, byte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSByte"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadSByte<TTarget>(TTarget target, Action<TTarget, sbyte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadSByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSByte"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadSByte<TTarget>(ref TTarget target, RefAction<TTarget, sbyte> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadSByte());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt16"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadInt16<TTarget>(TTarget target, Action<TTarget, short> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt16"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadInt16<TTarget>(ref TTarget target, RefAction<TTarget, short> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt16"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadUInt16<TTarget>(TTarget target, Action<TTarget, ushort> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadUInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt16"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadUInt16<TTarget>(ref TTarget target, RefAction<TTarget, ushort> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadUInt16());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt32"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadInt32<TTarget>(TTarget target, Action<TTarget, int> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadInt32"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadInt32<TTarget>(ref TTarget target, RefAction<TTarget, int> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadUInt32<TTarget>(TTarget target, Action<TTarget, uint> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadUInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadUInt32"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadUInt32<TTarget>(ref TTarget target, RefAction<TTarget, uint> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadUInt32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSingle"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadSingle<TTarget>(TTarget target, Action<TTarget, float> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadSingle());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadSingle"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadSingle<TTarget>(ref TTarget target, RefAction<TTarget, float> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadSingle());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector2"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadVector2<TTarget>(TTarget target, Action<TTarget, Vector2> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadVector2());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector2"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadVector2<TTarget>(ref TTarget target, RefAction<TTarget, Vector2> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadVector2());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector3"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadVector3<TTarget>(TTarget target, Action<TTarget, Vector3> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadVector3());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadVector3"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadVector3<TTarget>(ref TTarget target, RefAction<TTarget, Vector3> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadVector3());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgb<TTarget>(TTarget target, Action<TTarget, Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadRgb());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgb<TTarget>(ref TTarget target, RefAction<TTarget, Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadRgb());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb24"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgb24<TTarget>(TTarget target, Action<TTarget, Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadRgb24());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgb24"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgb24<TTarget>(ref TTarget target, RefAction<TTarget, Rgb> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadRgb24());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgba<TTarget>(TTarget target, Action<TTarget, Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadRgba());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgba<TTarget>(ref TTarget target, RefAction<TTarget, Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadRgba());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba32"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgba32<TTarget>(TTarget target, Action<TTarget, Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadRgba32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadRgba32"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadRgba32<TTarget>(ref TTarget target, RefAction<TTarget, Rgba> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadRgba32());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadAssetId"/> into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadAssetId<TTarget>(TTarget target, Action<TTarget, AssetId> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadAssetId());
        }

        /// <summary>
        /// Reads with <see cref="EndianReader.ReadAssetId"/> into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        public void ReadAssetId<TTarget>(ref TTarget target, RefAction<TTarget, AssetId> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadAssetId());
        }

        /// <summary>
        /// Reads <paramref name="count"/> bytes into the member of <paramref name="target"/> that
        /// <paramref name="set"/> assigns, named for that member.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void ReadBytes<TTarget>(long count, TTarget target, Action<TTarget, byte[]> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : class
        {
            if (count < 0) throw NegativeLength(count, SetterPath(setter));
            reader.Recorder?.Name(SetterPath(setter));
            set(target, reader.ReadBytes(count));
        }

        /// <summary>
        /// Reads <paramref name="count"/> bytes into the member of the struct <paramref name="target"/>
        /// that <paramref name="set"/> assigns, named for that member.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void ReadBytes<TTarget>(long count, ref TTarget target, RefAction<TTarget, byte[]> set, [CallerArgumentExpression(nameof(set))] string setter = "")
            where TTarget : struct
        {
            if (count < 0) throw NegativeLength(count, SetterPath(setter));
            reader.Recorder?.Name(SetterPath(setter));
            set(ref target, reader.ReadBytes(count));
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
        /// Reads every remaining byte as <paramref name="name"/>, as <see cref="ReadUnmodeled"/> does,
        /// sliced rather than copied when the stream allows it (see <see cref="EndianReader.ReadRemainingMemory"/>).
        /// </summary>
        public ReadOnlyMemory<byte> ReadUnmodeledMemory(string name)
        {
            reader.Recorder?.NameUnmodeled(name);
            return reader.ReadRemainingMemory();
        }

        /// <summary>
        /// Reads <paramref name="count"/> bytes of padding that a codec keeps, to write back what was there.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public byte[] ReadPadding(long count)
        {
            if (count < 0) throw NegativeLength(count, "Padding");
            reader.Recorder?.NamePadding();
            return reader.ReadBytes(count);
        }

        /// <summary>
        /// Passes over <paramref name="count"/> bytes the codec has already decoded, as the field <paramref name="name"/>.
        /// </summary>
        /// <exception cref="InvalidDataException"><paramref name="count"/> is negative.</exception>
        public void SkipDecoded(long count, string name)
        {
            if (count < 0) throw NegativeLength(count, name);
            reader.Recorder?.Name(name);
            reader.SkipBytes(count);
        }

        /// <summary>
        /// A reader over <paramref name="copy"/>, the bytes from <paramref name="start"/> on decoded, whose reads are
        /// recorded as reads of those bytes. This reader records nothing more.
        /// </summary>
        public EndianReader Decoded(byte[] copy, long start)
        {
            var stream = new MemoryStream(copy);
            reader.Recorder?.Follow(stream, start);
            return new EndianReader(stream, reader.Endianness) { Recorder = reader.Recorder };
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
    /// <summary>
    /// The <typeparamref name="TEnum"/> a stored number is, cut to the enum's size as a cast would.
    /// </summary>
    private static TEnum ToEnum<TEnum>(long stored) where TEnum : struct, Enum => Unsafe.SizeOf<TEnum>() switch
    {
        sizeof(byte) => Unsafe.BitCast<byte, TEnum>((byte)stored),
        sizeof(ushort) => Unsafe.BitCast<ushort, TEnum>((ushort)stored),
        sizeof(uint) => Unsafe.BitCast<uint, TEnum>((uint)stored),
        _ => Unsafe.BitCast<long, TEnum>(stored),
    };

    private static readonly ConcurrentDictionary<string, string> SetterPaths = new(StringComparer.Ordinal);

    /// <summary>
    /// The path of the member a setter lambda assigns, from its source text:
    /// <c>static (o, v) => o.Physical.Loop = v != 0</c> is <c>Physical.Loop</c>.
    /// </summary>
    /// <remarks>Parsed once per setter: one that throws isn't kept, so it throws again.</remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="setter"/> isn't a static lambda assigning a member of a variable, or the member is a
    /// private field.
    /// </exception>
    internal static string SetterPath(string setter) => SetterPaths.GetOrAdd(setter, ParseSetterPath);

    /// <inheritdoc cref="SetterPath"/>
    private static string ParseSetterPath(string setter)
    {
        // A lambda that captures nothing is cached whether or not it says so, but one that says so can't
        // start capturing without failing to compile.
        if (!setter.StartsWith("static ", StringComparison.Ordinal))
            throw new ArgumentException($"'{setter}' isn't static, so it can capture and allocate at every read.", nameof(setter));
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
