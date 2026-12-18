using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace EvilHop.Primitives;

/// <summary>
/// Provides extension methods for reading and writing EvilEngine-formatted strings.
/// </summary>
/// <remarks>
/// Each byte is the character of the same value (Latin-1), so any string read is written back as the same
/// bytes. The games copy and hash the bytes without giving them an encoding, and no official archive has
/// one past 0x7F: which characters such bytes stood for is up to the tool that wrote them.
/// <para>
/// A string and its terminator take an even number of bytes, so an even-length string is followed by one
/// byte of padding. Every game reads that byte and ignores its value, so any value is read and 0 is
/// written: a file with another value there loads in the game, and is written back with 0.
/// </para>
/// </remarks>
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

            // The games read the padding without looking at it (HIPLReadString).
            if (count % 2 == 0)
                reader.ReadByte();

            return Encoding.Latin1.GetString(bytes[..count]);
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
        /// <param name="str">
        /// The string to write to the stream. A character past U+00FF has no byte of its own, and is written as
        /// the closest Latin-1 character where there is one (<c>a</c> for <c>ā</c>), or as <c>?</c>.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="str"/> is <see langword="null"/>.</exception>
        public void WriteEvilString(string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            // The padding follows the encoded length.
            int length = Encoding.Latin1.GetByteCount(str);
            int total = length + (length % 2 == 0 ? 2 : 1);
            Span<byte> bytes = total <= StackBufferSize ? stackalloc byte[StackBufferSize] : new byte[total];
            bytes = bytes[..total];

            Encoding.Latin1.GetBytes(str, bytes);
            bytes[length..].Clear();
            writer.Write(bytes);
        }
    }
}
