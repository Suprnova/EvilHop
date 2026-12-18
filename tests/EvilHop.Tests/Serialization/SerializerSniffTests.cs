using EvilHop.Assets;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Serialization;
using EvilHop.Serialization.Sniffing;
using System.Text;

namespace EvilHop.Tests.Serialization;

public class SerializerSniffTests
{
    private static string FourCC(AssetType type) => Encoding.ASCII.GetString(
        [(byte)((uint)type >> 24), (byte)((uint)type >> 16), (byte)((uint)type >> 8), (byte)type]);

    private static readonly string[] BFBBMarkers =
    [
        FourCC(AssetType.DestructibleObject), FourCC(AssetType.SoundFX), FourCC(AssetType.SimpleShadowTable),
        FourCC(AssetType.UI), FourCC(AssetType.UIFont), FourCC(AssetType.VillainProperties)
    ];

    private static readonly string[] IncrediblesMarkers =
    [
        FourCC(AssetType.AttackTable), FourCC(AssetType.DashTrack), FourCC(AssetType.Duplicator),
        FourCC(AssetType.GrassMesh), FourCC(AssetType.OneLiner), FourCC(AssetType.SlideProperty),
        FourCC(AssetType.SceneSettings), FourCC(AssetType.ZipLine)
    ];

    private static readonly string[] TSSMMarkers =
    [
        FourCC(AssetType.DiscoFloor), FourCC(AssetType.ElectricArcGenerator), FourCC(AssetType.JawDataTable),
        FourCC(AssetType.Pickup), FourCC(AssetType.ParticleEmitter), FourCC(AssetType.ParticleEmitterProperty),
        FourCC(AssetType.ParticleSystem)
    ];

    private static readonly string[] ROTUMarkers = [FourCC(AssetType.Hangable), FourCC(AssetType.Volume)];

    private static readonly string[] FourStringPlat = ["GC", "US", "NTSC", "Test"];
    private static readonly string[] FiveStringPlat = ["GC", "GameCube", "NTSC", "US Common", "Test"];

    [Fact]
    public void Sniff_ValidHipaAndPack_HasHipaMagicTrueRegardlessOfConfidence()
    {
        byte[] bytes = new SniffFixture().Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.True(result.Signals.HasHipaMagic);
    }

    [Fact]
    public void Sniff_N100FRelease_ResolvesN100F()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.N100FRelease,
            Created = new DateTimeOffset(2002, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.N100F, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.N100F, result.Profile!.Game);
        Assert.Equal(PlatformFieldOrder.PlatformNameRegionLanguage, result.Profile.PlatformFieldOrder);
    }

    [Fact]
    public void Sniff_Bfbb_FiveStringPlatAndMarkers_ResolvesBFBB()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FiveStringPlat,
            AssetTypes = BFBBMarkers,
            Created = new DateTimeOffset(2003, 9, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.BFBB, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.BFBB, result.Profile!.Game);
        Assert.True(result.Profile.EntityHasPadding);
    }

    [Fact]
    public void Sniff_Incredibles_FourStringPlatAndMarkers_ResolvesIncredibles()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = IncrediblesMarkers,
            Created = new DateTimeOffset(2004, 8, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.Incredibles, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.Incredibles, result.Profile!.Game);
        Assert.Equal(PlatformFieldOrder.LanguageRegion, result.Profile.PlatformFieldOrder);
    }

    [Fact]
    public void Sniff_TSSM_FourStringPlatAndMarkers_ResolvesTSSM()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = TSSMMarkers,
            Created = new DateTimeOffset(2004, 11, 15, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.TSSM, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.TSSM, result.Profile!.Game);
    }

    [Fact]
    public void Sniff_ROTU_FourStringPlatAndMarkers_ResolvesROTU()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = ROTUMarkers,
            Created = new DateTimeOffset(2005, 10, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.ROTU, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.ROTU, result.Profile!.Game);
    }

    [Fact]
    public void Sniff_Ratatouille_FourStringPlatAndOwnDateRange_ResolvesRatatouille()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            Created = new DateTimeOffset(2006, 1, 11, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.Ratatouille, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.Ratatouille, result.Profile!.Game);
    }

    [Fact]
    public void Sniff_NoMarkersAndADateOutsideEveryRange_IsAmbiguousAmongTheFourStringGames()
    {
        // A file a tool saved: a modern date and no game's marker types, so nothing tells the four games
        // with a four-string PLAT apart, and Ratatouille's lack of markers mustn't decide it.
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = [FourCC(AssetType.Counter)],
            Created = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Ambiguous, result.Confidence);
        Assert.Equal(
            [GameVersion.Incredibles, GameVersion.TSSM, GameVersion.ROTU, GameVersion.Ratatouille],
            result.Candidates.Select(c => c.Game));
    }

    [Fact]
    public void Sniff_NoMarkersAndADateInOneGamesRange_ResolvesThatGame()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = [FourCC(AssetType.Counter)],
            Created = new DateTimeOffset(2005, 10, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.ROTU, Assert.Single(result.Candidates).Game);
    }

    [Fact]
    public void Sniff_N100FPrototype_NoDpakPaddingObserved_StreamDataHasPaddingFieldIsFalse()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.N100FPrototype,
            Created = new DateTimeOffset(2001, 6, 11, 0, 0, 0, TimeSpan.Zero),
            DpakPaddingPresent = false
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Null(result.Signals.DpakPaddingObserved);
        Assert.False(result.Profile!.StreamDataHasPaddingField);
    }

    [Fact]
    public void Sniff_FourWayGenericSignals_AllFourMarkersPresent_IsAmbiguousWithEqualScores()
    {
        // Every marker from the three marker-having candidates is present at once, so each of the
        // four non-N100F/BFBB candidates scores a perfect 1.0 - Incredibles/TSSM/ROTU on a full
        // marker-fraction match, Ratatouille on having no marker dimension to fall short on at all.
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            PlatformStrings = FourStringPlat,
            AssetTypes = [.. IncrediblesMarkers, .. TSSMMarkers, .. ROTUMarkers]
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Ambiguous, result.Confidence);
        Assert.Equal(
            [GameVersion.Incredibles, GameVersion.TSSM, GameVersion.ROTU, GameVersion.Ratatouille],
            result.Candidates.Select(c => c.Game));
        Assert.All(result.Candidates, c => Assert.Equal(result.Candidates[0].Score, c.Score, precision: 9));
    }

    [Fact]
    public void Sniff_GarbageBytes_IsUnrecognized()
    {
        byte[] garbage = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

        var result = Serializer.Sniff(new MemoryStream(garbage));

        Assert.Equal(SniffConfidence.Unrecognized, result.Confidence);
        Assert.Null(result.Profile);
        Assert.Empty(result.Candidates);
        Assert.False(result.Signals.HasHipaMagic);
    }

    [Fact]
    public void Sniff_WrongMagic_IsUnrecognized()
    {
        byte[] bytes = BlockBytes.Build("HIPZ", []);

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(SniffConfidence.Unrecognized, result.Confidence);
        Assert.Null(result.Profile);
        Assert.Empty(result.Candidates);
    }

    [Fact]
    public void Sniff_TruncatedPastGate_DoesNotThrowAndScoresPartialSignals()
    {
        byte[] hipa = BlockBytes.Build("HIPA", []);
        // A PVER envelope claiming a huge declared size, with no content behind it at all - PACK's
        // own size correctly covers just the 8-byte envelope header, but reading PVER's fields hits
        // end-of-stream immediately.
        byte[] truncatedPver = [.. Encoding.ASCII.GetBytes("PVER"), 0xFF, 0xFF, 0xFF, 0xFF];
        byte[] pack = BlockBytes.Build("PACK", truncatedPver);

        SniffResult? result = null;
        var exception = Record.Exception(() => result = Serializer.Sniff(new MemoryStream([.. hipa, .. pack])));

        Assert.Null(exception);
        Assert.True(result!.Signals.HasHipaMagic);
    }

    private static SniffFixture WithPlatform(string id, PackFlags? flags = null) => new()
    {
        ClientVersion = ClientVersion.Default,
        Flags = flags,
        PlatformStrings = [id, "US", "NTSC", "Incredibles"],
        Created = new DateTimeOffset(2004, 9, 15, 0, 0, 0, TimeSpan.Zero)
    };

    [Theory]
    [InlineData("GC", Platform.GameCube)]
    [InlineData("BX", Platform.Xbox)]
    [InlineData("XB", Platform.Xbox)]
    [InlineData("PS2", Platform.PlayStation2)]
    [InlineData("P2", Platform.PlayStation2)]
    public void Sniff_PlatIdentifier_NamesThePlatform(string id, Platform expected)
    {
        var result = Serializer.Sniff(new MemoryStream(WithPlatform(id).Build()));

        Assert.Equal(expected, result.Profile!.Platform);
        Assert.Equal(PlatformSource.PlatStamp, result.PlatformSource);
    }

    [Theory]
    [InlineData(PackFlags.GameCube, Platform.GameCube)]
    [InlineData(PackFlags.Xbox, Platform.Xbox)]
    [InlineData(PackFlags.PlayStation2, Platform.PlayStation2)]
    public void Sniff_PackFlagsPlatformBitWithoutPlat_NamesThePlatform(PackFlags bit, Platform expected)
    {
        byte[] bytes = new SniffFixture { ClientVersion = ClientVersion.Default, Flags = PackFlags.Default | bit }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(expected, result.Profile!.Platform);
        Assert.Equal(PlatformSource.PackFlags, result.PlatformSource);
    }

    [Fact]
    public void Sniff_PlatAndPackFlagsDisagree_PlatWins()
    {
        byte[] bytes = WithPlatform("BX", PackFlags.Default | PackFlags.GameCube).Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(Platform.Xbox, result.Profile!.Platform);
        Assert.Equal(PlatformSource.PlatStamp, result.PlatformSource);
        Assert.Equal(PackFlags.Default | PackFlags.GameCube, result.Signals.Flags);
    }

    [Fact]
    public void Sniff_UnrecognizedPlatIdentifierWithPackFlagsBit_FallsBackToPackFlags()
    {
        byte[] bytes = WithPlatform("??", PackFlags.Default | PackFlags.PlayStation2).Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(Platform.PlayStation2, result.Profile!.Platform);
        Assert.Equal(PlatformSource.PackFlags, result.PlatformSource);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("??")]
    public void Sniff_NothingNamesThePlatform_ReportsItUnknownRatherThanGameCube(string? platId)
    {
        var fixture = platId is null
            ? new SniffFixture { ClientVersion = ClientVersion.Default, Flags = PackFlags.Default }
            : WithPlatform(platId, PackFlags.Default);

        var result = Serializer.Sniff(new MemoryStream(fixture.Build()));

        Assert.All(result.Candidates, candidate => Assert.Null(candidate.Profile.Platform));
        Assert.Equal(PlatformSource.None, result.PlatformSource);
    }

    [Fact]
    public void Sniff_PackFlagsWithSeveralPlatformBits_ReportsThePlatformUnknown()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.Default,
            Flags = PackFlags.Default | PackFlags.GameCube | PackFlags.Xbox
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes));

        Assert.Equal(PlatformSource.None, result.PlatformSource);
    }

    [Fact]
    public void Sniff_WithoutAFixedGame_IsNeverStrong()
    {
        var result = Serializer.Sniff(new MemoryStream(WithPlatform("BX").Build()));

        Assert.False(result.GameFixed);
        Assert.False(result.IsStrong);
    }

    [Fact]
    public void Sniff_FixedGameAndPlatStamp_IsStrongAndKeepsTheStatedGame()
    {
        // The date and shape fit Incredibles as well as TSSM, so scoring alone would not pick TSSM.
        var result = Serializer.Sniff(new MemoryStream(WithPlatform("BX").Build()), GameVersion.TSSM);

        Assert.True(result.GameFixed);
        Assert.True(result.IsStrong);
        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(GameVersion.TSSM, Assert.Single(result.Candidates).Game);
        Assert.Equal(GameVersion.TSSM, result.Profile!.Game);
        Assert.Equal(Platform.Xbox, result.Profile.Platform);
    }

    [Fact]
    public void Sniff_FixedGameAndPackFlagsBit_IsStrong()
    {
        byte[] bytes = new SniffFixture { ClientVersion = ClientVersion.Default, Flags = PackFlags.Default | PackFlags.Xbox }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes), GameVersion.TSSM);

        Assert.True(result.IsStrong);
        Assert.Equal(PlatformSource.PackFlags, result.PlatformSource);
    }

    [Fact]
    public void Sniff_FixedGameAndNothingNamingThePlatform_IsWeakWithAnUnknownPlatform()
    {
        byte[] bytes = new SniffFixture { ClientVersion = ClientVersion.Default, Flags = PackFlags.Default }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes), GameVersion.TSSM);

        Assert.True(result.GameFixed);
        Assert.False(result.IsStrong);
        Assert.Equal(GameVersion.TSSM, result.Profile!.Game);
        Assert.Null(result.Profile.Platform);
    }

    [Fact]
    public void Sniff_FixedN100F_NeverNamesThePlatform()
    {
        byte[] bytes = new SniffFixture
        {
            ClientVersion = ClientVersion.N100FRelease,
            Flags = 0,
            Created = new DateTimeOffset(2002, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }.Build();

        var result = Serializer.Sniff(new MemoryStream(bytes), GameVersion.N100F);

        Assert.Equal(PlatformSource.None, result.PlatformSource);
        Assert.False(result.IsStrong);
    }

    [Fact]
    public void Sniff_FixedGameOnANonHipStream_IsUnrecognizedAndWeak()
    {
        var result = Serializer.Sniff(new MemoryStream([1, 2, 3, 4, 5, 6, 7, 8]), GameVersion.TSSM);

        Assert.Equal(SniffConfidence.Unrecognized, result.Confidence);
        Assert.Null(result.Profile);
        Assert.False(result.IsStrong);
    }

    [Fact]
    public void Sniff_FixedGame_RestoresASeekableStreamsPosition()
    {
        using var stream = new MemoryStream(WithPlatform("BX").Build());

        Serializer.Sniff(stream, GameVersion.TSSM);

        Assert.Equal(0, stream.Position);
    }

    private static byte[] BigEndian(uint value) => [(byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value];

    /// <summary>A stream over <paramref name="bytes"/> that counts what is read from it, and may refuse to seek.</summary>
    private sealed class ReadCountingStream(byte[] bytes, bool seekable) : MemoryStream(bytes)
    {
        public long BytesRead { get; private set; }
        public int LengthReads { get; private set; }
        public override long Length
        {
            get
            {
                LengthReads++;
                return base.Length;
            }
        }
        public override bool CanSeek => seekable && base.CanSeek;
        // A derived MemoryStream's span reads come here too, through Stream.Read(Span<byte>).
        public override int Read(byte[] buffer, int offset, int count)
        {
            int read = base.Read(buffer, offset, count);
            BytesRead += read;
            return read;
        }
        public override int ReadByte()
        {
            int read = base.ReadByte();
            if (read >= 0) BytesRead++;
            return read;
        }
    }

    private static readonly byte[] Tssm =
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "unofficial", "tssm.hip"));

    /// <summary>Where <paramref name="archive"/>'s DPAK content starts: past its tag and size.</summary>
    private static int DpakContentStart(byte[] archive) => archive.AsSpan().IndexOf("DPAK"u8) + 8;

    /// <summary>
    /// <paramref name="archive"/> with <paramref name="extra"/> bytes appended to its DPAK, which is
    /// last, and the STRM and DPAK sizes grown to match.
    /// </summary>
    private static byte[] WithDpakGrownBy(byte[] archive, int extra)
    {
        byte[] grown = [.. archive, .. new byte[extra]];
        foreach (var tag in new[] { "STRM"u8.ToArray(), "DPAK"u8.ToArray() })
        {
            var size = grown.AsSpan(grown.AsSpan().IndexOf(tag) + 4, 4);
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(size,
                System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(size) + (uint)extra);
        }
        return grown;
    }

    [Fact]
    public void Sniff_NonSeekableRealArchive_ReadsNoFurtherThanTheDpakPeek()
    {
        using var stream = new ReadCountingStream(Tssm, seekable: false);

        var result = Serializer.Sniff(stream);

        Assert.Equal(SniffConfidence.Resolved, result.Confidence);
        Assert.Equal(DpakContentStart(Tssm) + 8, stream.BytesRead);
    }

    // A stream that can seek is sought past each block's content the scan doesn't look at.
    [Fact]
    public void Sniff_SeekableRealArchive_ReadsLessThanTheBlocksBeforeTheDpakAndSniffsTheSame()
    {
        using var nonSeekable = new ReadCountingStream(Tssm, seekable: false);
        using var seekable = new ReadCountingStream(Tssm, seekable: true);

        var expected = Serializer.Sniff(nonSeekable);
        var actual = Serializer.Sniff(seekable);

        Assert.True(seekable.BytesRead < DpakContentStart(Tssm), $"Read {seekable.BytesRead} bytes.");
        Assert.Equal(expected.Confidence, actual.Confidence);
        Assert.Equal(expected.Profile, actual.Profile);
        Assert.Equal(expected.Candidates, actual.Candidates);
        Assert.Equal(expected.Signals.AssetTypes.Order(StringComparer.Ordinal), actual.Signals.AssetTypes.Order(StringComparer.Ordinal));
    }

    // Blocks end where their content starts plus their size, wherever in the stream the archive starts.
    [Theory]
    [InlineData(1)]
    [InlineData(4096)]
    public void Sniff_SeekableArchiveStartingPastTheStreamsStart_SniffsTheSameAndRestoresThePosition(int offset)
    {
        using var stream = new MemoryStream([.. new byte[offset], .. Tssm]) { Position = offset };

        var expected = Serializer.Sniff(new MemoryStream(Tssm));
        var actual = Serializer.Sniff(stream);

        Assert.Equal(expected.Confidence, actual.Confidence);
        Assert.Equal(expected.Profile, actual.Profile);
        Assert.Equal(offset, stream.Position);
    }

    // A file's length can be a system call, and it was asked for at every block skipped.
    [Fact]
    public void Sniff_SeekableRealArchive_NeverAsksForTheLength()
    {
        using var stream = new ReadCountingStream(Tssm, seekable: true);

        Serializer.Sniff(stream);

        Assert.Equal(0, stream.LengthReads);
    }

    // 16 MB more asset data reads not a byte more, and sniffs the same.
    [Fact]
    public void Sniff_LargerAssetData_ReadsTheSameBytesAndSniffsTheSame()
    {
        using var original = new ReadCountingStream(Tssm, seekable: false);
        using var grown = new ReadCountingStream(WithDpakGrownBy(Tssm, 16 << 20), seekable: false);

        var expected = Serializer.Sniff(original);
        var actual = Serializer.Sniff(grown);

        Assert.Equal(original.BytesRead, grown.BytesRead);
        Assert.Equal(expected.Confidence, actual.Confidence);
        Assert.Equal(expected.Profile, actual.Profile);
        Assert.Equal(expected.Candidates, actual.Candidates);
    }

    // A DPAK declaring more than the stream holds sniffs as the whole archive does.
    [Theory]
    [InlineData(8)]
    [InlineData(1000)]
    public void Sniff_TruncatedInsideTheAssetData_SniffsAsTheWholeArchive(int dpakBytesKept)
    {
        byte[] truncated = Tssm[..(DpakContentStart(Tssm) + dpakBytesKept)];

        var expected = Serializer.Sniff(new MemoryStream(Tssm));
        var actual = Serializer.Sniff(new MemoryStream(truncated));

        Assert.Equal(expected.Confidence, actual.Confidence);
        Assert.Equal(expected.Profile, actual.Profile);
        Assert.Equal(expected.Candidates, actual.Candidates);
    }

    [Theory]
    [InlineData(0x08000000u)]
    [InlineData(0x7FFFFFFFu)]
    [InlineData(uint.MaxValue)]
    public void Sniff_PackChildDeclaringMoreThanTheStreamHolds_ReturnsWithoutAllocatingIt(uint size)
    {
        // HIPA, then a PACK and its one child both declaring far more than the 24 bytes there are
        byte[] bytes = [.. "HIPA"u8, .. BigEndian(0), .. "PACK"u8, .. BigEndian(size), .. "XXXX"u8, .. BigEndian(size)];
        SniffResult? result = null;

        long allocated = Allocations.Of(() => result = Sniffer.Sniff(new MemoryStream(bytes)));

        Assert.True(allocated < Allocations.Budget, $"Allocated {allocated} bytes.");
        Assert.True(result!.Signals.HasHipaMagic);
    }

    [Theory]
    [InlineData(0x02000000u)]
    [InlineData(0x7FFFFFFFu)]
    [InlineData(uint.MaxValue)]
    public void Sniff_LayerDeclaringMoreAssetsThanTheStreamHolds_ReturnsWithoutAllocatingThem(uint assetCount)
    {
        const uint Huge = 0x7FFFFFFF;
        byte[] bytes =
        [
            .. "HIPA"u8, .. BigEndian(0), .. "PACK"u8, .. BigEndian(0),
            .. "DICT"u8, .. BigEndian(Huge), .. "LTOC"u8, .. BigEndian(Huge),
            .. "LHDR"u8, .. BigEndian(Huge), .. BigEndian(7), .. BigEndian(assetCount),
        ];
        SniffResult? result = null;

        long allocated = Allocations.Of(() => result = Sniffer.Sniff(new MemoryStream(bytes)));

        Assert.True(allocated < Allocations.Budget, $"Allocated {allocated} bytes.");
        Assert.Equal([7u], result!.Signals.LayerTypeRawValues);
    }

    // A layer header cut off after its type still says the type.
    [Theory]
    [InlineData(3, new uint[0])]
    [InlineData(4, new uint[] { 7 })]
    [InlineData(7, new uint[] { 7 })]
    public void Sniff_TruncatedInsideALayerHeader_KeepsTheTypeItHolds(int headerBytesKept, uint[] expected)
    {
        byte[] header = [.. BigEndian(7), .. BigEndian(3)];
        byte[] bytes =
        [
            .. "HIPA"u8, .. BigEndian(0), .. "PACK"u8, .. BigEndian(0),
            .. "DICT"u8, .. BigEndian(100), .. "LTOC"u8, .. BigEndian(92),
            .. "LHDR"u8, .. BigEndian(84), .. header[..headerBytesKept],
        ];

        var result = Sniffer.Sniff(new MemoryStream(bytes));

        Assert.Equal(expected, result.Signals.LayerTypeRawValues);
    }
}
