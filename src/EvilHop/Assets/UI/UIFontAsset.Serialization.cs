using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class UIFontAsset
{
    internal static UIFontAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new UIFontAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        reader.ReadUInt32(v => asset.Flags = (UIFlags)v);
        reader.ReadUInt16(v => asset.Width = v);
        reader.ReadUInt16(v => asset.Height = v);
        reader.ReadAssetId(v => asset.TextureId = v);
        reader.ReadVector2(v => asset.TopLeftUV = v);
        reader.ReadVector2(v => asset.TopRightUV = v);
        reader.ReadVector2(v => asset.BottomRightUV = v);
        reader.ReadVector2(v => asset.BottomLeftUV = v);

        reader.ReadUInt16(v => asset.FontFlags = (Behavior)v);
        reader.ReadByte(v => asset.Mode = (FormattingMode)v);
        reader.ReadByte(v => asset.FontId = v);
        reader.ReadAssetId(v => asset.TextId = v);
        reader.ReadRgba32(v => asset.BackdropColor = v);
        reader.ReadRgba32(v => asset.Color = v);
        reader.ReadInt16(v => asset.InsetTop = v);
        reader.ReadInt16(v => asset.InsetBottom = v);
        reader.ReadInt16(v => asset.InsetLeft = v);
        reader.ReadInt16(v => asset.InsetRight = v);
        reader.ReadInt16(v => asset.SpaceX = v);
        reader.ReadInt16(v => asset.SpaceY = v);
        reader.ReadInt16(v => asset.CharacterWidth = v);
        reader.ReadInt16(v => asset.CharacterHeight = v);

        if (profile.Game == GameVersion.BFBB)
            reader.ReadUInt32(v => asset.MaxHeight = v);

        for (var i = 0; i < asset.Physical.LinkCount; i++)
            asset.Links.Add(Link.Read(reader, profile, i));
        asset.Physical.LinkCount = (byte)asset.Links.Count;
        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(UIFontAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        writer.Write((uint)asset.Flags);
        writer.Write(asset.Width);
        writer.Write(asset.Height);
        writer.Write(asset.TextureId);
        writer.Write(asset.TopLeftUV);
        writer.Write(asset.TopRightUV);
        writer.Write(asset.BottomRightUV);
        writer.Write(asset.BottomLeftUV);

        writer.Write((ushort)asset.FontFlags);
        writer.Write((byte)asset.Mode);
        writer.Write(asset.FontId);
        writer.Write(asset.TextId);
        writer.WriteRgba32(asset.BackdropColor);
        writer.WriteRgba32(asset.Color);
        writer.Write(asset.InsetTop);
        writer.Write(asset.InsetBottom);
        writer.Write(asset.InsetLeft);
        writer.Write(asset.InsetRight);
        writer.Write(asset.SpaceX);
        writer.Write(asset.SpaceY);
        writer.Write(asset.CharacterWidth);
        writer.Write(asset.CharacterHeight);

        if (profile.Game == GameVersion.BFBB)
            writer.Write(asset.MaxHeight);

        foreach (var link in asset.Links)
            Link.Write(link, writer, profile);
        writer.Write(asset.GetUnparsedTail());
    }
}
