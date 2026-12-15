using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace EvilHop.Primitives;

/// <summary>
/// Provides extension methods for reading and writing EvilEngine-formatted strings.
/// </summary>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case", Justification = "Analyzer/extension-members mismatch. https://github.com/dotnet/sdk/issues/51716")]
[SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "Analyzer/extension-members mismatch. https://github.com/dotnet/sdk/issues/51681")]
public static class EvilString
{
    extension(BinaryReader reader)
    {
        /// <summary>
        /// Reads an EvilEngine-formatted string from the stream and advances the stream
        /// past that string.
        /// </summary>
        /// <returns>A string read from the stream.</returns>
        /// <exception cref="InvalidDataException">The padding byte after an even-length string isn't 0.</exception>
        /// <exception cref="EndOfStreamException">The stream ends before the string's terminator or padding.</exception>
        public string ReadEvilString()
        {
            // The string's length is only known at its terminator, so it's read a byte at a time: onto the
            // stack, which holds every official string, and onto the heap past that.
            Span<byte> bytes = stackalloc byte[StackBufferSize];
            int count = 0;

            byte current;
            while ((current = reader.ReadByte()) != 0x00)
            {
                if (count == bytes.Length)
                {
                    byte[] grown = new byte[bytes.Length * 2];
                    bytes.CopyTo(grown);
                    bytes = grown;
                }
                bytes[count++] = current;
            }

            if (count % 2 == 0 && reader.ReadByte() != 0x00)
                throw new InvalidDataException($"Expected 2 null bytes after string of length {count}.");

            return Encoding.ASCII.GetString(bytes[..count]);
        }
    }

    // Large enough for any official string: the longest, across every game, is a 95-character AssetDebug.FileName.
    private const int StackBufferSize = 128;

    extension(BinaryWriter writer)
    {
        /// <summary>
        /// Writes a string to the stream in an EvilEngine format and
        /// advances the stream by that formatted string's length.
        /// </summary>
        /// <param name="str">The string to write to the stream.</param>
        /// <exception cref="ArgumentNullException"><paramref name="str"/> is <see langword="null"/>.</exception>
        public void WriteEvilString(string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            // The padding follows the encoded length; a character past ASCII is written as '?'.
            int length = Encoding.ASCII.GetByteCount(str);
            int total = length + (length % 2 == 0 ? 2 : 1);
            Span<byte> bytes = total <= StackBufferSize ? stackalloc byte[StackBufferSize] : new byte[total];
            bytes = bytes[..total];

            Encoding.ASCII.GetBytes(str, bytes);
            bytes[length..].Clear();
            writer.Write(bytes);
        }
    }
}
