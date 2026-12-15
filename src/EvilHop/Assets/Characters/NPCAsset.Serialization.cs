using EvilHop.Assets.Serialization;
using EvilHop.Blocks;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

public sealed partial class NPCAsset
{
    internal static NPCAsset Read(EndianReader reader, AssetHeader header, AssetDebug debug, FormatProfile profile)
    {
        var asset = new NPCAsset();
        AssetFields.Populate(asset, header, debug);
        BaseAssetPrefix.Read(asset, reader);
        EntityAssetPrefix.Read(asset, reader, profile);

        // TODO: Partial implementation - N100F Prototype fields not yet parsed
        if (profile.NPCHasExtendedFields)
        {
            reader.ReadSingle(asset, static (o, v) => o.ActivateRadius = v);
            reader.ReadSingle(asset, static (o, v) => o.ActivateFOV = v);
            reader.ReadSingle(asset, static (o, v) => o.DetectHeight = v);
            reader.ReadSingle(asset, static (o, v) => o.DetectHeightOffset = v);
            reader.ReadSingle(asset, static (o, v) => o.SpeedMovement = v);
            reader.ReadSingle(asset, static (o, v) => o.SpeedPursue = v);
            reader.ReadSingle(asset, static (o, v) => o.SpeedTurn = v);
            reader.ReadSingle(asset, static (o, v) => o.PursuitRange = v);
            reader.ReadInt16(asset, static (o, v) => o.DazedDuration = v);
            reader.ReadInt16(asset, static (o, v) => o.GloatDuration = v);
            reader.ReadInt16(asset, static (o, v) => o.GummedDuration = v);
            reader.ReadInt16(asset, static (o, v) => o.BubbleDuration = v);
            reader.ReadByte(asset, static (o, v) => o.Hitpoints = v);
            reader.ReadByte(asset, static (o, v) => o.BehaviorState = v);
            reader.SkipPadding(2); // pad, always zero
            reader.ReadUInt32(asset, static (o, v) => o.Physical.VillFlags = v);
            reader.ReadSingle(asset, static (o, v) => o.LobSpeed = v);
            reader.ReadSingle(asset, static (o, v) => o.LobDurReload = v);
            reader.ReadSingle(asset, static (o, v) => o.LobRange = v);
            reader.ReadUInt32(asset, static (o, v) => o.LobSalvo = v);
            reader.ReadAssetId(asset, static (o, v) => o.ProjectileTypeId = v);
            reader.ReadAssetId(asset, static (o, v) => o.BullseyeId = v);
            reader.ReadSingle(asset, static (o, v) => o.LobArcness = v);
            reader.ReadSingle(asset, static (o, v) => o.LobHeavy = v);
            reader.ReadSingle(asset, static (o, v) => o.ExtenderRange = v);
            reader.ReadSingle(asset, static (o, v) => o.ExtenderWidth = v);
            reader.ReadSingle(asset, static (o, v) => o.ExtenderDuration = v);
            reader.ReadSingle(asset, static (o, v) => o.ExtenderRate = v);
            reader.ReadSingle(asset, static (o, v) => o.ExtenderReloadTime = v);
            reader.ReadAssetId(asset, static (o, v) => o.MovePointId = v);
            reader.ReadAssetId(asset, static (o, v) => o.Physical.PathAssetId = v);
            reader.ReadInt32(asset, static (o, v) => o.MinPlayerPowerups = v);
            reader.ReadInt32(asset, static (o, v) => o.MinGameDifficulty = v);

            for (var i = 0; i < asset.Physical.LinkCount; i++)
                asset.Links.Add(Link.Read(reader, profile, i));
            asset.Physical.LinkCount = (byte)asset.Links.Count;
        }

        asset.SetUnparsedTail(reader.ReadUnparsedTail());
        return asset;
    }

    internal static void Write(NPCAsset asset, EndianWriter writer, FormatProfile profile)
    {
        BaseAssetPrefix.Write(asset, writer);
        EntityAssetPrefix.Write(asset, writer, profile);

        if (profile.NPCHasExtendedFields)
        {
            writer.Write(asset.ActivateRadius);
            writer.Write(asset.ActivateFOV);
            writer.Write(asset.DetectHeight);
            writer.Write(asset.DetectHeightOffset);
            writer.Write(asset.SpeedMovement);
            writer.Write(asset.SpeedPursue);
            writer.Write(asset.SpeedTurn);
            writer.Write(asset.PursuitRange);
            writer.Write(asset.DazedDuration);
            writer.Write(asset.GloatDuration);
            writer.Write(asset.GummedDuration);
            writer.Write(asset.BubbleDuration);
            writer.Write(asset.Hitpoints);
            writer.Write(asset.BehaviorState);
            writer.Write((short)0); // pad
            writer.Write(asset.Physical.VillFlags);
            writer.Write(asset.LobSpeed);
            writer.Write(asset.LobDurReload);
            writer.Write(asset.LobRange);
            writer.Write(asset.LobSalvo);
            writer.Write(asset.ProjectileTypeId);
            writer.Write(asset.BullseyeId);
            writer.Write(asset.LobArcness);
            writer.Write(asset.LobHeavy);
            writer.Write(asset.ExtenderRange);
            writer.Write(asset.ExtenderWidth);
            writer.Write(asset.ExtenderDuration);
            writer.Write(asset.ExtenderRate);
            writer.Write(asset.ExtenderReloadTime);
            writer.Write(asset.MovePointId);
            writer.Write(asset.Physical.PathAssetId);
            writer.Write(asset.MinPlayerPowerups);
            writer.Write(asset.MinGameDifficulty);

            foreach (var link in asset.Links)
                Link.Write(link, writer, profile);
        }

        writer.Write(asset.GetUnparsedTail());
    }
}
