using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Serialization;
using EvilHop.Tests.Assets;

namespace EvilHop.Tests.Serialization;

/// <summary>
/// Field maps of typed dynamics in a saved archive, one archive per game holding every kind typed for it.
/// </summary>
public class DynamicFieldMapTests
{
    private static IEnumerable<DynamicAsset> KindsOf(GameVersion game)
    {
        var vent = new VentDynamicAsset { VentTypeId = new AssetId(0xD1) };
        vent.Physical.Location = new(1, 2, 3);
        vent.Physical.Direction = new(4, 5, 6);
        vent.Physical.LowerLeft = new(-1, -2, -3);
        vent.Physical.UpperRight = new(7, 8, 9);
        vent.Physical.BoulderInfluence = 0.5f;
        vent.Physical.VentFlags = 2;
        vent.Physical.IdleTime = 10;
        vent.Physical.WarnTime = 1.5f;
        vent.Physical.DamageTime = 2.5f;
        if (game != GameVersion.TSSM) vent.Physical.DamagePoints = 1000;

        var pickup = new INPickupDynamicAsset();
        pickup.Physical.TypeHash = 0x66BFB803;
        pickup.Physical.Position = new(-174.5f, 20.25f, 31.5f);

        switch (game)
        {
            case GameVersion.TSSM:
                yield return vent;
                break;
            case GameVersion.Incredibles:
                yield return pickup;
                var preset = new CameraPresetDynamicAsset { CheckpointId = new AssetId(0xD2) };
                preset.Physical.PresetFlags = 7;
                preset.Physical.Location = new(55.25f, -2.75f, 60.5f);
                preset.Physical.Yaw = 2.5f;
                preset.Physical.Pitch = 0.375f;
                preset.Physical.Roll = -0.125f;
                yield return preset;
                break;
            case GameVersion.ROTU:
                yield return vent;
                yield return pickup;
                var freezable = new FreezableObjectDynamicAsset
                {
                    ShrapnelId = new AssetId(0xD3),
                    KilledTargetId = new AssetId(0xD4),
                    DriverId = new AssetId(0xD5),
                };
                freezable.Physical.Position = new(20.5f, -1.25f, 62f);
                freezable.Physical.ModelId = new AssetId(0xD6);
                freezable.Physical.FreezeFlags = 1;
                freezable.Physical.TimeToFreeze = 4;
                freezable.Physical.IceScaleMin = 0.5f;
                yield return freezable;
                var lever = new InteractionSwitchLeverDynamicAsset
                {
                    TriggerId = new AssetId(0xD7),
                    LightId = new AssetId(0xD8),
                    SparkOffId = new AssetId(0xD9),
                    SparkOnId = new AssetId(0xDA),
                };
                lever.Physical.InitiallyActive = 1;
                lever.Physical.Position = new(8.5f, 17.25f, 31.75f);
                lever.Physical.Yaw = 1.5f;
                lever.Physical.ModelId = new AssetId(0xDB);
                lever.Physical.OffIdleAnimation = 0x1C8A2904;
                lever.Physical.OnIdleAnimation = 0xF7815B53;
                lever.Physical.SwitchOffAnimation = 0x6B126904;
                lever.Physical.SwitchOnAnimation = 0x92DA7FA3;
                lever.Physical.InitiallyOn = 1;
                yield return lever;
                var pointer = new InterestPointerDynamicAsset();
                pointer.Physical.Position = new(123.5f, -1.75f, 48.5f);
                pointer.Physical.Yaw = 230;
                pointer.Physical.Pitch = 15;
                pointer.Physical.Roll = -5;
                pointer.Physical.InterestType = 1;
                yield return pointer;
                break;
            case GameVersion.Ratatouille:
                yield return vent;
                yield return pickup;
                var springboard = new ContextObjectSpringboardDynamicAsset();
                springboard.Physical.Position = new(38.5f, 14.75f, 33.25f);
                springboard.Physical.Yaw = 3.125f;
                springboard.Physical.Roll = 6;
                springboard.Physical.ModelId = new AssetId(0xB39AC50E);
                springboard.Physical.Adjustment = 0.25f;
                springboard.Physical.Top = 1;
                springboard.Physical.SpringboardType = 2;
                springboard.Physical.Size = 2;
                yield return springboard;
                break;
        }
    }

    public static TheoryData<GameVersion, Platform> Archives => new()
    {
        { GameVersion.TSSM, Platform.GameCube },
        { GameVersion.Incredibles, Platform.PlayStation2 },
        { GameVersion.ROTU, Platform.GameCube },
        { GameVersion.ROTU, Platform.Xbox },
        { GameVersion.Ratatouille, Platform.GameCube },
    };

    [Theory]
    [MemberData(nameof(Archives))]
    public void FieldMap_EveryKindTypedForTheGame_NamesEveryFieldForItsMember(GameVersion game, Platform platform)
    {
        var archive = Archive.Create(Serializer.Create(game, platform));
        var kinds = KindsOf(game).ToArray();
        using (var session = archive.OpenAssets())
        {
            var layer = session.CreateLayer(LayerType.Default);
            uint id = 100;
            foreach (var asset in kinds)
            {
                asset.Id = new AssetId(id);
                asset.Name = $"dynamic{id++}";
                layer.Add(asset);
            }
        }
        using var stream = new MemoryStream();
        archive.Save(stream);

        var view = Archive.Load(new MemoryStream(stream.ToArray()), game, platform).ReadAssets();

        Assert.Equal(kinds.Select(asset => asset.GetType()), view.Layers.SelectMany(l => l.Assets).Select(asset => asset.GetType()));
        FieldMapTests.AssertNoneMisnamed(view);
    }
}
