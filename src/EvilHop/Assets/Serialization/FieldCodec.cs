using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// One codec, as <see cref="FieldPaths"/> runs it over a <see cref="FieldInput"/>: an asset type's, or a dynamic kind's
/// in one of its layouts.
/// </summary>
internal sealed record FieldCodec(AssetType Type, DynamicKind Kind = default, short Version = 0)
{
    /// <summary>Where a dynamic stores its kind, which its codec looks ahead to, with its version after it.</summary>
    private const int DynamicKindOffset = 8;

    /// <summary>The inputs that take this codec down its branches.</summary>
    public IEnumerable<FieldInput> Inputs => Type is AssetType.Dynamic ? FieldInputs.For(Kind) : FieldInputs.For(Type);

    /// <summary>
    /// Reads <paramref name="input"/> under <paramref name="profile"/>, recording each read.
    /// </summary>
    /// <returns>The asset read, or <see langword="null"/> when the codec rejects the input, and what it read either way.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Made-up input a codec rejects has no asset, however it is rejected.")]
    public (Asset? Asset, FieldRecorder Recorder) Read(FieldInput input, FormatProfile profile)
    {
        byte[] bytes = new byte[input.Length];
        if (Type is AssetType.Dynamic && bytes.Length >= DynamicKindOffset + sizeof(uint) + sizeof(short))
        {
            var kind = bytes.AsSpan(DynamicKindOffset);
            var version = kind[sizeof(uint)..];
            if (profile.Endianness is Endianness.Big)
            {
                BinaryPrimitives.WriteUInt32BigEndian(kind, (uint)Kind);
                BinaryPrimitives.WriteInt16BigEndian(version, Version);
            }
            else
            {
                BinaryPrimitives.WriteUInt32LittleEndian(kind, (uint)Kind);
                BinaryPrimitives.WriteInt16LittleEndian(version, Version);
            }
        }

        using var stream = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
        var recorder = new FieldRecorder(stream, profile.Endianness, input);
        var header = new AssetHeader { Type = Type, Debug = new AssetDebug() };
        try
        {
            using var reader = new EndianReader(stream, profile.Endianness, leaveOpen: true) { Recorder = recorder };
            return (AssetCodecs.Read(reader, header, header.Debug, profile), recorder);
        }
        catch (Exception)
        {
            return (null, recorder);
        }
    }
}
