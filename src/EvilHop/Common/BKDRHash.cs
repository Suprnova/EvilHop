using EvilHop.Assets;
using System.Text;

namespace EvilHop.Common;

/// <summary>
/// A helper class used for calculating an <see cref="Asset"/>'s BKDR hash.
/// </summary>
public static class BKDRHash
{
    /// <summary>
    /// Calculates the BKDR (modified) hash of the provided <paramref name="str"/>.
    /// </summary>
    /// <remarks>
    /// This algorithm is modified from the traditional BKDR algorithm in that characters between
    /// 0x60-0x7F are remapped to 0x40-0x5F.
    /// <para><seealso href="https://discord.com/channels/446321271635050506/469375373067550740/1540563491856064582">Related discussion</seealso></para>
    /// <para><seealso href="https://heavyironmodding.org/wiki/EvilEngine/Assets">Heavy Iron Modding documentation</seealso></para>
    /// </remarks>
    /// <param name="str">The <see langword="string"/> to calculate the hash of.</param>
    /// <returns>The calculated hash.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="str"/> is <see langword="null"/>.</exception>
    public static uint Calculate(string str)
    {
        ArgumentNullException.ThrowIfNull(str);

        // A non-ASCII character is hashed as the byte ASCII encoding gives it, so it goes through the encoder;
        // an ASCII string, nearly every name, is hashed straight from its characters.
        if (!Ascii.IsValid(str))
            return Calculate(Encoding.ASCII.GetBytes(str));

        uint hash = 0;
        foreach (char c in str)
            hash = Step(hash, (byte)c);
        return hash;
    }

    private static uint Calculate(ReadOnlySpan<byte> bytes)
    {
        uint hash = 0;
        foreach (byte b in bytes)
            hash = Step(hash, b);
        return hash;
    }

    private static uint Step(uint hash, byte b)
    {
        const uint Seed = 131;
        b = (byte)(b - (b & (b >> 1) & 0x20));
        return b == 0 ? hash : (hash * Seed) + b;
    }
}
