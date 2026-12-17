using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

public class EnemySBDynamicAssetTests
{
    [Fact]
    public void ReadAndWrite_EmbeddedHeader_RoundTripsIndependentlyOfDynamicHeader()
    {
        byte[] data =
        [
            .. Prefix(DynamicKind.EnemySBCastNCrew, linkCount: 1, version: 1, baseId: 0x1234, baseFlags: 0x1D),
            .. EntityBody(entityBaseId: 0, entityBaseType: 0x2A, entityLinkCount: 0, entityBaseFlags: 0x0D),
            .. LinkBytes(1, 2, 0x99),
        ];

        var asset = (EnemySBCastNCrewDynamicAsset)Read(data);

        Assert.Equal(new AssetId(0x1234), asset.Physical.BaseId);
        Assert.Equal((BaseAssetFlags)0x1D, asset.Physical.BaseFlags);
        Assert.Single(asset.Links);
        Assert.Equal(AssetId.None, asset.Physical.EntityBaseId);
        Assert.Equal(0x2A, asset.Physical.EntityBaseType);
        Assert.Equal(0, asset.Physical.EntityLinkCount);
        Assert.Equal((BaseAssetFlags)0x0D, asset.Physical.EntityBaseFlags);
        Assert.Equal(data, Write(asset));
    }

    [Fact]
    public void HasModel_ModelId_ReadsAndWritesPhysicalModelId()
    {
        var asset = new EnemySBCastNCrewDynamicAsset();
        IHasModel hasModel = asset;

        hasModel.ModelId = new AssetId(0xDEAD1234);

        Assert.Equal(new AssetId(0xDEAD1234), asset.Physical.ModelId);

        asset.Physical.ModelId = new AssetId(0xCAFE5678);

        Assert.Equal(new AssetId(0xCAFE5678), hasModel.ModelId);
    }

    [Fact]
    public void FieldMap_ConstructedEnemy_ResolvesEveryEntityAndTailPath()
    {
        var archive = Archive.Create(Serializer.Create(GameVersion.TSSM, Platform.Xbox));
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            var enemy = new EnemySBBucketOTronDynamicAsset
            {
                Id = new AssetId(100),
                Name = "bucket",
                EntityFlags = (EntityFlags)0x05,
                Angle = new(1, 2, 3),
                Position = new(4, 5, 6),
                Scale = new(1, 1, 1),
                ColorMultiplier = new(0.5f, 0.5f, 0.5f, 1),
                SpawnGroupId = new AssetId(200),
            };
            enemy.Physical.EntityBaseId = new AssetId(101);
            enemy.Physical.EntityBaseType = 0x1E;
            enemy.Physical.EntityLinkCount = 1;
            enemy.Physical.EntityBaseFlags = (BaseAssetFlags)0x0D;
            enemy.Physical.Subtype = 2;
            enemy.Physical.PFlags = 1;
            enemy.Physical.CollisionFlags = (CollisionFlags)0x08;
            enemy.Physical.SurfaceId = new AssetId(102);
            enemy.Physical.SeeThroughSpeed = 255f;
            enemy.Physical.ModelId = new AssetId(103);
            enemy.Physical.AnimListId = new AssetId(104);
            enemy.Physical.SpawnMode = EnemySBBucketOTronDynamicAsset.BucketSpawnMode.Waves;
            enemy.Physical.SpawnDelay = 2.5f;
            enemy.Physical.BucketFlags = 3;
            enemy.Physical.MaxSpawn = 5;
            layer.Add(enemy);
        }

        using var stream = new MemoryStream();
        archive.Save(stream);
        var view = Archive.Load(new MemoryStream(stream.ToArray()), GameVersion.TSSM, Platform.Xbox).ReadAssets();

        FieldMapTests.AssertNoneMisnamed(view);
    }
}
