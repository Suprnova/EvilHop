using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemyIN2DynamicAssetTests
{
    private static FormatProfile ROTUProfile(Platform platform) => ROTUSerializer.DefaultProfile.OnGameCube() with { Platform = platform };

    /// <summary>Every kind of the family, its class, and the bytes its own fields take after the family's.</summary>
    public static TheoryData<DynamicKind, Type, int> Kinds => new()
    {
        { DynamicKind.EnemyIN2Bomber, typeof(EnemyIN2BomberDynamicAsset), 0 },
        { DynamicKind.EnemyIN2BossUnderminerDrill, typeof(EnemyIN2BossUnderminerDrillDynamicAsset), 0 },
        { DynamicKind.EnemyIN2BossUnderminerUM, typeof(EnemyIN2BossUnderminerUMDynamicAsset), 0 },
        { DynamicKind.EnemyIN2Chicken, typeof(EnemyIN2ChickenDynamicAsset), 0 },
        { DynamicKind.EnemyIN2Driller, typeof(EnemyIN2DrillerDynamicAsset), 0 },
        { DynamicKind.EnemyIN2Enforcer, typeof(EnemyIN2EnforcerDynamicAsset), 0 },
        { DynamicKind.EnemyIN2Humanoid, typeof(EnemyIN2HumanoidDynamicAsset), 0 },
        { DynamicKind.EnemyIN2RobotTank, typeof(EnemyIN2RobotTankDynamicAsset), 4 },
        { DynamicKind.EnemyIN2Scientist, typeof(EnemyIN2ScientistDynamicAsset), 0 },
        { DynamicKind.EnemyIN2Shooter, typeof(EnemyIN2ShooterDynamicAsset), 4 },
    };

    public static TheoryData<Platform> Platforms => [Platform.GameCube, Platform.Xbox];

    private static byte[] Body(int ownBytes, Endianness endianness = Endianness.Big) =>
    [
        .. EntityBody(endianness),
        .. UInt32(0xD1, endianness),       // NavigationMeshId
        .. UInt32(0x00000005, endianness), // NPCFlags
        .. UInt32(0xD2, endianness),       // RespawnCounterId
        .. UInt32(0xD3, endianness),       // SettingsId
        .. UInt32(0xD4, endianness),       // InterestPointerGroupId
        .. UInt32(0xD5, endianness),       // LightKitId
        .. (ownBytes == 4 ? UInt32(0x00000003, endianness) : []), // Unknown
    ];

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_SupportedLayout_ProducesTheKindsClass(DynamicKind kind, Type type, int ownBytes)
    {
        var profile = ROTUProfile(Platform.GameCube);

        var asset = Read([.. Prefix(kind, 0, 1), .. Body(ownBytes)], profile);

        Assert.IsType(type, asset);
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_UnsupportedVersion_ProducesGenericDynamicAsset(DynamicKind kind, Type _, int ownBytes) =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(kind, 0, 2), .. Body(ownBytes)], ROTUProfile(Platform.GameCube)));

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Read_UnderAnotherGame_ProducesGenericDynamicAsset(DynamicKind kind, Type _, int ownBytes) =>
        Assert.IsType<GenericDynamicAsset>(Read([.. Prefix(kind, 0, 1), .. Body(ownBytes)], GameCubeProfile));

    [Theory]
    [MemberData(nameof(Platforms))]
    public void Read_Humanoid_PopulatesEntityAndEnemyFields(Platform platform)
    {
        var profile = ROTUProfile(platform);

        var asset = (EnemyIN2HumanoidDynamicAsset)Read(
            [.. Prefix(DynamicKind.EnemyIN2Humanoid, 0, 1, profile.Endianness), .. Body(0, profile.Endianness)], profile);

        AssertPopulatedEntity(asset);
        Assert.Equal(new AssetId(0xD1), asset.NavigationMeshId);
        Assert.Equal(0x00000005u, asset.Physical.NPCFlags);
        Assert.Equal(new AssetId(0xD2), asset.RespawnCounterId);
        Assert.Equal(new AssetId(0xD3), asset.SettingsId);
        Assert.Equal(new AssetId(0xD4), asset.InterestPointerGroupId);
        Assert.Equal(new AssetId(0xD5), asset.LightKitId);
    }

    [Fact]
    public void Read_Shooter_PopulatesItsOwnField()
    {
        var asset = (EnemyIN2ShooterDynamicAsset)Read([.. Prefix(DynamicKind.EnemyIN2Shooter, 0, 1), .. Body(4)], ROTUProfile(Platform.GameCube));

        Assert.Equal(3u, asset.Physical.Unknown);
    }

    [Fact]
    public void Read_RobotTank_PopulatesItsOwnField()
    {
        var asset = (EnemyIN2RobotTankDynamicAsset)Read([.. Prefix(DynamicKind.EnemyIN2RobotTank, 0, 1), .. Body(4)], ROTUProfile(Platform.GameCube));

        Assert.Equal(3u, asset.Physical.Unknown);
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void ReadAndWrite_EveryKind_RoundTripsBytesInBothByteOrders(DynamicKind kind, Type _, int ownBytes)
    {
        foreach (var platform in new[] { Platform.GameCube, Platform.Xbox })
        {
            var profile = ROTUProfile(platform);
            byte[] data = [.. Prefix(kind, 0, 1, profile.Endianness), .. Body(ownBytes, profile.Endianness)];

            Assert.Equal(data, Write(Read(data, profile), profile));
        }
    }

    [Fact]
    public void ReadAndWrite_WithLinksAndUnparsedTail_RoundTripsBytes()
    {
        var profile = ROTUProfile(Platform.GameCube);
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemyIN2Driller, 1, 1),
            .. Body(0),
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
        var asset = new EnemyIN2HumanoidDynamicAsset();
        IHasModel hasModel = asset;

        hasModel.ModelId = new AssetId(0xDEAD1234);

        Assert.Equal(new AssetId(0xDEAD1234), asset.Physical.ModelId);
    }

    [Theory]
    [MemberData(nameof(Platforms))]
    public void FieldMap_EveryKindInAnArchive_NamesEveryFieldForItsMember(Platform platform)
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.ROTU, platform));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            uint id = 100;
            foreach (var row in Kinds)
            {
                var enemy = (EnemyIN2DynamicAsset)Activator.CreateInstance(row.Data.Item2)!;
                enemy.Id = new AssetId(id);
                enemy.Name = $"enemy{id++}";
                enemy.Position = new(4, 5, 6);
                enemy.NavigationMeshId = new AssetId(0xD1);
                enemy.RespawnCounterId = new AssetId(0xD2);
                enemy.SettingsId = new AssetId(0xD3);
                enemy.InterestPointerGroupId = new AssetId(0xD4);
                enemy.LightKitId = new AssetId(0xD5);
                enemy.Physical.EntityBaseType = 0x1C;
                enemy.Physical.NPCFlags = 1;
                enemy.Physical.ModelId = new AssetId(0xB1);
                if (enemy is EnemyIN2ShooterDynamicAsset shooter) shooter.Physical.Unknown = 2;
                if (enemy is EnemyIN2RobotTankDynamicAsset tank) tank.Physical.Unknown = 3;
                layer.Add(enemy);
            }
        }
        using var stream = new MemoryStream();
        archive.Save(stream);

        var view = Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.ROTU, platform).ReadAssets();

        Assert.All(view.Layers.SelectMany(l => l.Assets), asset => Assert.IsType<EnemyIN2DynamicAsset>(asset, exactMatch: false));
        FieldMapTests.AssertNoneMisnamed(view);
    }
}
