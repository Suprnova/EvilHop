using EvilHop.Assets;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;
using System.Numerics;
using static EvilHop.Tests.Serialization.EnemySBTestHelpers;

namespace EvilHop.Tests.Serialization;

/// <summary>
/// The fields every UI dynamic starts with, as bytes and as the values they read as.
/// </summary>
internal static class UITestHelpers
{
    internal static FormatProfile ProfileFor(GameVersion game) => Serializer.DefaultProfileFor(game).OnGameCube();

    internal static byte[] UIBody(Endianness order = Endianness.Big) =>
    [
        .. Single(320, order), .. Single(240, order), .. Single(-1, order), // Position
        .. Single(200, order),                                               // Width
        .. Single(48, order),                                                // Height
        .. UInt32(0x6000, order),                                            // UIFlags
        .. UInt32(0xFFFFFFFE, order),                                        // Color
        .. UInt32(0xC1, order),                                              // SelectedMotionId
        .. UInt32(0xC2, order),                                              // UnselectedMotionId
        0x40, 0x00, 0x00, 0x00,                                              // Brightness, padding
        .. UInt32(0xC3, order),                                              // AutoMenuUpId
        .. UInt32(0xC4, order),                                              // AutoMenuDownId
        .. UInt32(0xC5, order),                                              // AutoMenuLeftId
        .. UInt32(0xC6, order),                                              // AutoMenuRightId
        .. UInt32(0x5CC577E4, order),                                        // Custom
        .. UInt32(0xC7, order),                                              // CustomWidgetId
    ];

    internal static void AssertUI(UIDynamicAsset asset)
    {
        Assert.Equal(new Vector3(320, 240, -1), asset.Physical.Position);
        Assert.Equal(200f, asset.Physical.Width);
        Assert.Equal(48f, asset.Physical.Height);
        Assert.Equal(0x6000u, asset.Physical.UIFlags);
        Assert.Equal(0xFFFFFFFEu, asset.Physical.Color);
        Assert.Equal(new AssetId(0xC1), asset.SelectedMotionId);
        Assert.Equal(new AssetId(0xC2), asset.UnselectedMotionId);
        Assert.Equal(0x40, asset.Physical.Brightness);
        Assert.Equal(new AssetId(0xC3), asset.AutoMenuUpId);
        Assert.Equal(new AssetId(0xC4), asset.AutoMenuDownId);
        Assert.Equal(new AssetId(0xC5), asset.AutoMenuLeftId);
        Assert.Equal(new AssetId(0xC6), asset.AutoMenuRightId);
        Assert.Equal(0x5CC577E4u, asset.Physical.Custom);
        Assert.Equal(new AssetId(0xC7), asset.CustomWidgetId);
    }

    internal static void SetUI(UIDynamicAsset asset)
    {
        asset.SelectedMotionId = new AssetId(0xC1);
        asset.UnselectedMotionId = new AssetId(0xC2);
        asset.AutoMenuUpId = new AssetId(0xC3);
        asset.AutoMenuDownId = new AssetId(0xC4);
        asset.AutoMenuLeftId = new AssetId(0xC5);
        asset.AutoMenuRightId = new AssetId(0xC6);
        asset.CustomWidgetId = new AssetId(0xC7);
        asset.Physical.Position = new(320, 240, -1);
        asset.Physical.Width = 200;
        asset.Physical.Height = 48;
        asset.Physical.UIFlags = 0x6000;
        asset.Physical.Color = 0xFFFFFFFE;
        asset.Physical.Brightness = 0x40;
        asset.Physical.Custom = 0x5CC577E4;
    }
}
