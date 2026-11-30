using EvilHop.Assets;
using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Tests.Serialization;

public class TaskBoxDynamicAssetTests
{
    private static (AssetHeader Header, AssetDebug Debug) HeaderFor()
    {
        var serializer = new BFBBSerializer();
        var header = serializer.CreateBlock<AssetHeader>();
        var debug = serializer.CreateBlock<AssetDebug>();

        header.Id = 0x1234;
        header.Type = AssetType.Dynamic;
        header.Debug = debug;

        return (header, debug);
    }

    private static DynamicAsset Read(byte[] data, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        var (header, debug) = HeaderFor();
        using var reader = new EndianReader(new MemoryStream(data), Endianness.Big);
        return (DynamicAsset)AssetCodecs.Read(reader, header, debug, profile);
    }

    private static byte[] Write(DynamicAsset asset, FormatProfile? profile = null)
    {
        profile ??= BFBBSerializer.DefaultProfile.OnGameCube();
        using var stream = new MemoryStream();
        using (var writer = new EndianWriter(stream, Endianness.Big, leaveOpen: true))
            AssetCodecs.Write(asset, writer, profile);
        return stream.ToArray();
    }

    private static byte[] Prefix(byte linkCount, short version = 2) =>
    [
        0x00, 0x00, 0x12, 0x34, // BaseId
        0x00,                   // BaseType
        linkCount,
        0x00, 0x1D,             // BaseFlags
        0xE9, 0xD2, 0xC1, 0xBB, // Kind (game_object:task_box)
        (byte)(version >> 8), (byte)version,
        0x00, 0x00,             // Handle
    ];

    private static readonly byte[] Body =
    [
        0x01,                   // persistent
        0x00,                   // loop
        0x01,                   // enable
        0x01,                   // retry
        0x00, 0x00, 0x00, 0xA1, // talk_box
        0x00, 0x00, 0x00, 0xA2, // next_task
        0x00, 0x00, 0x00, 0xB1, // stages[Begin]
        0x00, 0x00, 0x00, 0xB2, // stages[Description]
        0x00, 0x00, 0x00, 0xB3, // stages[Reminder]
        0x00, 0x00, 0x00, 0xB4, // stages[Success]
        0x00, 0x00, 0x00, 0xB5, // stages[Failure]
        0x00, 0x00, 0x00, 0xB6, // stages[End]
    ];

    private static byte[] LinkBytes(short sourceEvent, short destinationEvent, uint destinationAssetId) =>
    [
        (byte)(sourceEvent >> 8), (byte)sourceEvent,
        (byte)(destinationEvent >> 8), (byte)destinationEvent,
        (byte)(destinationAssetId >> 24), (byte)(destinationAssetId >> 16), (byte)(destinationAssetId >> 8), (byte)destinationAssetId,
        .. new byte[24],
    ];

    [Theory]
    [InlineData(GameVersion.BFBB)]
    [InlineData(GameVersion.Incredibles)]
    [InlineData(GameVersion.TSSM)]
    public void Read_SupportedGame_ProducesTaskBoxDynamicAsset(GameVersion game) =>
        Assert.IsType<TaskBoxDynamicAsset>(Read([.. Prefix(0), .. Body], BFBBSerializer.DefaultProfile.OnGameCube() with { Game = game }));

    [Fact]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset() =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(0, version: 1), .. Body]));

    [Fact]
    public void Read_TaskBox_PopulatesFields()
    {
        var asset = (TaskBoxDynamicAsset)Read([.. Prefix(0), .. Body]);

        Assert.True(asset.MakesPersistent);
        Assert.False(asset.Loop);
        Assert.True(asset.StartsEnabled);
        Assert.True(asset.Retry);
        Assert.Equal(new AssetId(0xA1), asset.TalkBoxId);
        Assert.Equal(new AssetId(0xA2), asset.NextTaskId);
        Assert.Equal(new AssetId(0xB1), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.Begin]);
        Assert.Equal(new AssetId(0xB2), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.Description]);
        Assert.Equal(new AssetId(0xB3), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.Reminder]);
        Assert.Equal(new AssetId(0xB4), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.Success]);
        Assert.Equal(new AssetId(0xB5), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.Failure]);
        Assert.Equal(new AssetId(0xB6), asset.Stages[(int)TaskBoxDynamicAsset.TaskStage.End]);
    }

    [Fact]
    public void Stages_WrongLength_ThrowsArgumentException()
    {
        var asset = new TaskBoxDynamicAsset();

        Assert.Throws<ArgumentException>(() => asset.Stages = [AssetId.None]);
    }

    [Fact]
    public void Read_ThenWrite_TaskBoxWithLinks_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Read_ThenWrite_TaskBoxWithUnparsedTail_ReproducesInputBytes()
    {
        byte[] data = [.. Prefix(1), .. Body, 0xDE, 0xAD, .. LinkBytes(1, 2, 0xAABBCCDD)];

        Assert.Equal(data, Write(Read(data)));
    }

    [Fact]
    public void Write_NewTaskBox_WritesItsKindAndVersion()
    {
        var asset = new TaskBoxDynamicAsset { Id = new AssetId(0x1234) };

        Assert.Equal(Prefix(0)[8..14], Write(asset)[8..14]);
    }
}
