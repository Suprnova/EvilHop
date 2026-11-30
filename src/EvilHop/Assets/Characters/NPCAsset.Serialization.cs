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
            reader.ReadSingle(v => asset.ActivateRadius = v);
            reader.ReadSingle(v => asset.ActivateFOV = v);
            reader.ReadSingle(v => asset.DetectHeight = v);
            reader.ReadSingle(v => asset.DetectHeightOffset = v);
            reader.ReadSingle(v => asset.SpeedMovement = v);
            reader.ReadSingle(v => asset.SpeedPursue = v);
            reader.ReadSingle(v => asset.SpeedTurn = v);
            reader.ReadSingle(v => asset.PursuitRange = v);
            reader.ReadInt16(v => asset.DazedDuration = v);
            reader.ReadInt16(v => asset.GloatDuration = v);
            reader.ReadInt16(v => asset.GummedDuration = v);
            reader.ReadInt16(v => asset.BubbleDuration = v);
            reader.ReadByte(v => asset.Hitpoints = v);
            reader.ReadByte(v => asset.BehaviorState = v);
            reader.SkipPadding(2); // pad, always zero
            reader.ReadUInt32(v => asset.Physical.VillFlags = v);
            reader.ReadSingle(v => asset.LobSpeed = v);
            reader.ReadSingle(v => asset.LobDurReload = v);
            reader.ReadSingle(v => asset.LobRange = v);
            reader.ReadUInt32(v => asset.LobSalvo = v);
            reader.ReadAssetId(v => asset.ProjectileTypeId = v);
            reader.ReadAssetId(v => asset.BullseyeId = v);
            reader.ReadSingle(v => asset.LobArcness = v);
            reader.ReadSingle(v => asset.LobHeavy = v);
            reader.ReadSingle(v => asset.ExtenderRange = v);
            reader.ReadSingle(v => asset.ExtenderWidth = v);
            reader.ReadSingle(v => asset.ExtenderDuration = v);
            reader.ReadSingle(v => asset.ExtenderRate = v);
            reader.ReadSingle(v => asset.ExtenderReloadTime = v);
            reader.ReadAssetId(v => asset.MovePointId = v);
            reader.ReadAssetId(v => asset.Physical.PathAssetId = v);
            reader.ReadInt32(v => asset.MinPlayerPowerups = v);
            reader.ReadInt32(v => asset.MinGameDifficulty = v);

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
