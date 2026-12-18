using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemyRATSDynamicAssetTests
{
    private static FormatProfile RatProfile(Platform platform) => RatatouilleSerializer.DefaultProfile.OnGameCube() with { Platform = platform };

    /// <summary>Every kind of the family, its class, and the version it's read at.</summary>
    public static TheoryData<DynamicKind, Type, short> Kinds => new()
    {
        { DynamicKind.EnemyRATSLeftArm, typeof(EnemyRATSLeftArmDynamicAsset), 1 },
        { DynamicKind.EnemyRATSRightArm, typeof(EnemyRATSRightArmDynamicAsset), 1 },
        { DynamicKind.EnemyRATSSwarmBug, typeof(EnemyRATSSwarmBugDynamicAsset), 1 },
        { DynamicKind.EnemyRATSSwarmOwl, typeof(EnemyRATSSwarmOwlDynamicAsset), 1 },
        { DynamicKind.EnemyRATSThief, typeof(EnemyRATSThiefDynamicAsset), 4 },
        { DynamicKind.EnemyRATSWaiter, typeof(EnemyRATSWaiterDynamicAsset), 2 },
    };

    public static TheoryData<Platform> Platforms => [Platform.GameCube, Platform.Xbox];

    private static byte[] EnemyBody(Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness),       // LightKitId
        .. UInt32(0xD2, endianness),       // NPCWallsId
        .. UInt32(0x00000007, endianness), // NPCPerception
        .. Single(25.5f, endianness),      // UpdateDistance
        .. UInt32(0x00000009, endianness), // NPCFlags
    ];

    private static byte[] OwnBody(DynamicKind kind, Endianness endianness = Endianness.Big) => kind switch
    {
        DynamicKind.EnemyRATSWaiter => UInt32(0xE1, endianness), // MovePointId
        DynamicKind.EnemyRATSThief =>
        [
            .. UInt32(0xE1, endianness), // MovePointId
            .. UInt32(0xE2, endianness), // AttractorId
            .. UInt32(0xE3, endianness), // HideCirclesGroupId
        ],
        DynamicKind.EnemyRATSSwarmBug or DynamicKind.EnemyRATSSwarmOwl =>
        [
            .. Int32(12, endianness),          // MemberCount
            .. Single(3.5f, endianness),       // SpawnRadius
            .. UInt32(0xE2, endianness),       // AttractorId
            .. UInt32(0xE4, endianness),       // RepellerId
            .. UInt32(0x00000006, endianness), // SwarmFlags
            .. UInt32(0xE5, endianness),       // LoopSoundId
            .. UInt32(0xE6, endianness),       // OneShotSoundId
            .. Single(1.25f, endianness),      // OneShotSoundMinTime
            .. Single(4.75f, endianness),      // OneShotSoundMaxTime
        ],
        _ => [],
    };

    private static byte[] Data(DynamicKind kind, short version, Endianness endianness = Endianness.Big) =>
        [.. Prefix(kind, 0, version, endianness), .. EnemyBody(endianness), .. OwnBody(kind, endianness)];

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_SupportedLayout_ProducesTheKindsClass(DynamicKind kind, Type type, short version) =>
        Assert.IsType(type, Read(Data(kind, version), RatProfile(Platform.GameCube)));

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset(DynamicKind kind, Type _, short version) =>
        Assert.IsType<GenericDynamicAsset>(Read(Data(kind, (short)(version + 1)), RatProfile(Platform.GameCube)));

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_UnderAnotherGame_ProducesGenericDynamicAsset(DynamicKind kind, Type _, short version) =>
        Assert.IsType<GenericDynamicAsset>(Read(Data(kind, version), ROTUSerializer.DefaultProfile.OnGameCube()));

    [Theory]
    [MemberData(nameof(Platforms))]
    public void Read_LeftArm_PopulatesEntityAndEnemyFields(Platform platform)
    {
        var profile = RatProfile(platform);

        var asset = (EnemyRATSLeftArmDynamicAsset)Read(Data(DynamicKind.EnemyRATSLeftArm, 1, profile.Endianness), profile);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.LightKitId);
        Assert.Equal(new AssetId(0xD2), asset.NPCWallsId);
        Assert.Equal(7u, asset.Physical.NPCPerception);
        Assert.Equal(25.5f, asset.Physical.UpdateDistance);
        Assert.Equal(9u, asset.Physical.NPCFlags);
    }

    [Fact]
    public void Read_Waiter_PopulatesItsOwnField()
    {
        var asset = (EnemyRATSWaiterDynamicAsset)Read(Data(DynamicKind.EnemyRATSWaiter, 2), RatProfile(Platform.GameCube));

        Assert.Equal(new AssetId(0xE1), asset.MovePointId);
    }

    [Fact]
    public void Read_Thief_PopulatesItsOwnFields()
    {
        var asset = (EnemyRATSThiefDynamicAsset)Read(Data(DynamicKind.EnemyRATSThief, 4), RatProfile(Platform.GameCube));

        Assert.Equal(new AssetId(0xE1), asset.MovePointId);
        Assert.Equal(new AssetId(0xE2), asset.AttractorId);
        Assert.Equal(new AssetId(0xE3), asset.HideCirclesGroupId);
    }

    [Theory]
    [InlineData(DynamicKind.EnemyRATSSwarmBug)]
    [InlineData(DynamicKind.EnemyRATSSwarmOwl)]
    public void Read_Swarm_PopulatesTheSwarmFields(DynamicKind kind)
    {
        var asset = (EnemyRATSSwarmDynamicAsset)Read(Data(kind, 1), RatProfile(Platform.GameCube));

        Assert.Equal(12, asset.Physical.MemberCount);
        Assert.Equal(3.5f, asset.Physical.SpawnRadius);
        Assert.Equal(new AssetId(0xE2), asset.AttractorId);
        Assert.Equal(new AssetId(0xE4), asset.RepellerId);
        Assert.Equal(6u, asset.Physical.SwarmFlags);
        Assert.Equal(new AssetId(0xE5), asset.LoopSoundId);
        Assert.Equal(new AssetId(0xE6), asset.OneShotSoundId);
        Assert.Equal(1.25f, asset.Physical.OneShotSoundMinTime);
        Assert.Equal(4.75f, asset.Physical.OneShotSoundMaxTime);
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void ReadAndWrite_EveryKind_RoundTripsBytesInBothByteOrders(DynamicKind kind, Type _, short version)
    {
        foreach (var platform in new[] { Platform.GameCube, Platform.Xbox })
        {
            var profile = RatProfile(platform);
            byte[] data = Data(kind, version, profile.Endianness);

            Assert.Equal(data, Write(Read(data, profile), profile));
        }
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        var profile = RatProfile(Platform.GameCube);
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemyRATSWaiter, 1, 2),
            .. EnemyBody(),
            .. OwnBody(DynamicKind.EnemyRATSWaiter),
            0xCA, 0xFE, 0xBA, 0xBE,
            .. LinkBytes(3, 4, 0x77),
        ];

        var asset = Read(data, profile);

        Assert.Single(asset.Links);
        Assert.Equal([0xCA, 0xFE, 0xBA, 0xBE], asset.GetUnparsedTail().ToArray());
        Assert.Equal(data, Write(asset, profile));
    }

    [Fact]
    public void HasModel_ModelId_ReadsAndWritesPhysicalModelId()
    {
        var asset = new EnemyRATSThiefDynamicAsset();
        IHasModel hasModel = asset;

        hasModel.ModelId = new AssetId(0xDEAD1234);

        Assert.Equal(new AssetId(0xDEAD1234), asset.Physical.ModelId);
    }

    [Theory]
    [MemberData(nameof(Platforms))]
    public void FieldMap_EveryKindInAnArchive_NamesEveryFieldForItsMember(Platform platform)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.Ratatouille, platform));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            uint id = 100;
            foreach (var row in Kinds)
            {
                var enemy = (EnemyRATSDynamicAsset)Activator.CreateInstance(row.Data.Item2)!;
                enemy.Id = new AssetId(id);
                enemy.Name = $"enemy{id++}";
                enemy.Position = new(4, 5, 6);
                enemy.LightKitId = new AssetId(0xD1);
                enemy.NPCWallsId = new AssetId(0xD2);
                enemy.Physical.EntityBaseType = 0x1D;
                enemy.Physical.NPCPerception = 7;
                enemy.Physical.UpdateDistance = 25.5f;
                enemy.Physical.NPCFlags = 9;
                switch (enemy)
                {
                    case EnemyRATSWaiterDynamicAsset waiter:
                        waiter.MovePointId = new AssetId(0xE1);
                        break;
                    case EnemyRATSThiefDynamicAsset thief:
                        thief.MovePointId = new AssetId(0xE1);
                        thief.AttractorId = new AssetId(0xE2);
                        thief.HideCirclesGroupId = new AssetId(0xE3);
                        break;
                    case EnemyRATSSwarmDynamicAsset swarm:
                        swarm.Physical.MemberCount = 12;
                        swarm.Physical.SpawnRadius = 3.5f;
                        swarm.AttractorId = new AssetId(0xE2);
                        swarm.RepellerId = new AssetId(0xE4);
                        swarm.Physical.SwarmFlags = 6;
                        swarm.LoopSoundId = new AssetId(0xE5);
                        swarm.OneShotSoundId = new AssetId(0xE6);
                        swarm.Physical.OneShotSoundMinTime = 1.25f;
                        swarm.Physical.OneShotSoundMaxTime = 4.75f;
                        break;
                }
                layer.Add(enemy);
            }
        }
        using var stream = new MemoryStream();
        archive.Save(stream);

        var view = Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.Ratatouille, platform).ReadAssets();

        Assert.All(view.Layers.SelectMany(l => l.Assets), asset => Assert.IsType<EnemyRATSDynamicAsset>(asset, exactMatch: false));
        FieldMapTests.AssertNoneMisnamed(view);
    }
}
