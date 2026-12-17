using EvilHop.Common;

namespace EvilHop.Tests.Common;

public class BKDRHashTests
{
    [Theory]
    [InlineData("_PRJ_VWEP_WITCHDOCTOR", 0x001422B9u)]
    [InlineData("PARSYS_SD_LAND_WOOD", 0x003FB436u)]
    [InlineData("csd_jumpspring_00.anm", 0x00769287u)]
    [InlineData("PARSYS_PLAT_BREAKAWAY", 0x007D1398u)]
    [InlineData("white", 0x00E211F1u)]
    [InlineData("PAREMIT_PLAT_TREMBLE", 0x014DAF70u)]
    [InlineData("scooby_one_03b", 0x01761D12u)]
    [InlineData("scooby_one_06b", 0x01761E9Bu)]
    [InlineData("CAULDRON 1`0", 0x0571CD67u)]
    public void Calculate_RealAssetName_ExpectedValue(string name, uint expected)
    {
        uint hash = BKDRHash.Calculate(name);

        Assert.Equal(expected, hash);
    }

    [Theory]
    [InlineData("foo", "foo\0")]
    [InlineData("foo", "\0foo")]
    [InlineData("foobar", "foo\0bar")]
    [InlineData("foobar", "foo\0\0bar\0")]
    public void Calculate_StrayNullTerminators_DoesNotAffectHash(string name, string nameWithNulls) =>
        Assert.Equal(BKDRHash.Calculate(name), BKDRHash.Calculate(nameWithNulls));

    [Fact]
    public void Calculate_Empty_ReturnsZero() =>
        Assert.Equal(0u, BKDRHash.Calculate(""));

    [Fact]
    public void Calculate_Null_ThrowsArgumentNullException() =>
        Assert.Throws<ArgumentNullException>(() => BKDRHash.Calculate(null!));

    /// <summary>The hash as it was first written: over the bytes the string is written as.</summary>
    private static uint EncodedHash(string str)
    {
        uint hash = 0;
        foreach (byte encoded in System.Text.Encoding.Latin1.GetBytes(str))
        {
            byte b = (byte)(encoded - (encoded & (encoded >> 1) & 0x20));
            hash = b == 0 ? hash : (hash * 131) + b;
        }
        return hash;
    }

    // Latin-1 hashed from its characters, the rest through the encoder: each must match the encoded bytes.
    [Theory]
    [InlineData("\u007F")]
    [InlineData("~`{|}_@^")]
    [InlineData("café_01")]
    [InlineData("\u0080")]
    [InlineData("ÿ")]
    [InlineData("caféā_01")]
    [InlineData("中文")]
    [InlineData("a😀b")]
    [InlineData("a\uD83Db")]
    [InlineData("a\uDE00b\0")]
    public void Calculate_AnyCharacters_MatchesTheHashOfTheBytesWritten(string str) =>
        Assert.Equal(EncodedHash(str), BKDRHash.Calculate(str));

    // Worked by hand from the games' xStrHash: each byte is masked to 8 bits and loses 0x20 when bit 6 is set.
    [Theory]
    [InlineData("é", 0xC9u)]
    [InlineData("É", 0xC9u)]
    [InlineData("\u0080", 0x80u)]
    [InlineData("\u00A0", 0xA0u)]
    [InlineData("aé", (0x41u * 131) + 0xC9u)]
    public void Calculate_Latin1Character_HashesItsByte(string str, uint expected) =>
        Assert.Equal(expected, BKDRHash.Calculate(str));
}
