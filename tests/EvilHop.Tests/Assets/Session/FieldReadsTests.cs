using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Assets;

public class FieldReadsTests
{
    [Theory]
    [InlineData("static (o, v) => o.Seconds = v", "Seconds")]
    [InlineData("static (o, v) => o.Physical.Loop = v", "Physical.Loop")]
    [InlineData("static (Paddle o, PaddleBehavior v) => o.PaddleFlags = v", "PaddleFlags")]
    [InlineData("static (ref CutsceneAsset.Entry o, ModelKind v) => o.ModelKind = v", "ModelKind")]
    [InlineData("static (ref o, v) => o.Enabled = v != 0", "Enabled")]
    public void SetterPath_LambdaAssigningAMember_IsTheMembersPath(string setter, string path) =>
        Assert.Equal(path, FieldReads.SetterPath(setter));

    [Theory]
    [InlineData("setSeconds")]
    [InlineData("static (o, v) => seconds = v")]
    [InlineData("static (o, v) => { o.Seconds = v; }")]
    [InlineData("static (o, v) => o._exitCount = v")]
    public void SetterPath_NotALambdaAssigningAMember_ThrowsArgumentException(string setter) =>
        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));

    private enum Narrow : byte { Last = 0xFF }

    private enum Signed : int { MinusTwo = -2 }

    private enum Wide : long { MinusTwo = -2 }

    // The conversion a cast makes: cut to a smaller enum, a signed number's sign kept in a larger one.
    [Fact]
    public void Read_IntoAnEnumOfAnotherSize_ConvertsAsACastDoes()
    {
        using var reader = new EndianReader(new MemoryStream([0x12, 0x34, 0x56, 0xFF, 0xFF, 0xFE, 0xFF, 0xFE, 0x80]), Endianness.Big);

        Assert.Equal(Narrow.Last, reader.ReadUInt32<Narrow>("Value"));
        Assert.Equal(Signed.MinusTwo, reader.ReadInt16<Signed>("Value"));
        Assert.Equal(Wide.MinusTwo, reader.ReadInt16<Wide>("Value"));
        Assert.Equal((Signed)0x80, reader.ReadByte<Signed>("Value"));
    }

    // A setter that isn't static can capture, and a lambda that captures allocates at every read.
    [Theory]
    [InlineData("v => asset.Seconds = v")]
    [InlineData("(o, v) => o.Seconds = v")]
    [InlineData("(ref o, v) => o.Seconds = v")]
    public void SetterPath_SetterNotStatic_ThrowsArgumentException(string setter)
    {
        var ex = Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));

        Assert.Contains("isn't static", ex.Message);
    }

    // A setter that throws isn't kept as parsed, so it can't pass the second time.
    [Theory]
    [InlineData("static (o, v) => seconds = v")]
    [InlineData("static (o, v) => o._exitCount = v")]
    [InlineData("v => asset.Seconds = v")]
    public void SetterPath_NotALambdaAssigningAMemberAgain_ThrowsAgain(string setter)
    {
        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));

        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));
    }

    // A map built reads every setter again for every field, so each is parsed once.
    [Theory]
    [InlineData("static (o, v) => o.Physical.Loop = v")]
    [InlineData("static (ref o, v) => o.Enabled = v != 0")]
    public void SetterPath_SetterSeenBefore_AllocatesNothing(string setter)
    {
        FieldReads.SetterPath(setter);

        Assert.Equal(0, Allocations.LeastOf(() => FieldReads.SetterPath(setter)));
    }

    private static readonly FormatProfile Profile = Serializer.Create(GameVersion.TSSM, Platform.GameCube).Profile;
    private static readonly CounterAsset Counter = new();
    private static readonly SimpleObjectAsset SimpleObject = new();
    private static readonly BusStopDynamicAsset BusStop = new();

    // Readers that assign members of an object and of a struct, each into an object made beforehand so
    // only the reads are measured. A setter capturing its object allocated a delegate at every read, and
    // one capturing a struct moved the struct to the heap.
    private static readonly Dictionary<string, Action<EndianReader>> Readers = new()
    {
        ["BaseAssetPrefix"] = r => BaseAssetPrefix.Read(Counter, r),
        ["EntityAssetPrefix"] = r => EntityAssetPrefix.Read(SimpleObject, r, Profile),
        ["DynamicAssetPrefix"] = r => DynamicAssetPrefix.Read(BusStop, r),
        ["GrassMeshAsset.Vertex"] = r => GrassMeshAsset.Vertex.Read(r, Profile),
        ["GrassMeshAsset.Face"] = r => GrassMeshAsset.Face.Read(r, Profile),
    };

    public static TheoryData<string> ReaderNames => [.. Readers.Keys];

    [Theory]
    [MemberData(nameof(ReaderNames))]
    public void Read_NoMapBeingBuilt_AllocatesNothing(string readerName)
    {
        var read = Readers[readerName];
        using var stream = new MemoryStream(new byte[256]);
        using var reader = new EndianReader(stream, Endianness.Big);
        read(reader);

        Assert.Equal(0, Allocations.LeastOf(() =>
        {
            stream.Position = 0;
            read(reader);
        }));
    }
}
