using EvilHop.Primitives;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// Blocks of a fixed size whose fields vary by kind, such as a motion or a volume's shape: read and
/// written in place on the asset's own stream, and the rest of the block after a kind's fields is zero.
/// </summary>
/// <remarks>
/// A block starts where the stream is, so its reader and writer note the position before its fields
/// and finish it with <c>EndBlock</c>. Both need a stream that can seek, as every asset's is.
/// </remarks>
internal static class FixedBlocks
{
    extension(EndianReader reader)
    {
        /// <summary>
        /// Reads the rest of the <paramref name="size"/>-byte block that started at <paramref name="start"/>
        /// as padding, once its fields are read.
        /// </summary>
        /// <exception cref="InvalidDataException">The fields read ran past the block's end.</exception>
        public void EndBlock(long start, int size)
        {
            long rest = start + size - reader.BaseStream.Position;
            if (rest < 0) throw new InvalidDataException($"A {size}-byte block's fields ran {-rest} bytes past its end.");
            reader.SkipPadding(rest);
        }
    }

    extension(EndianWriter writer)
    {
        /// <summary>
        /// Writes zeros up to the end of the <paramref name="size"/>-byte block that started at
        /// <paramref name="start"/>, once its fields are written.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The fields written ran past the block's end, as a field array longer than its layout holds does.
        /// </exception>
        public void EndBlock(long start, int size)
        {
            long rest = start + size - writer.Position;
            if (rest < 0) throw new InvalidOperationException($"A {size}-byte block's fields ran {-rest} bytes past its end.");
            writer.WriteZeros(rest);
        }
    }
}
