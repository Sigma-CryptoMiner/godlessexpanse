using godlessexpanse.Content.Biomes.SkyAbyss;
using godlessexpanse.Content.Bosses.Sodis;
using System;
using System.Collections.Generic;
using System.IO;
using godlessexpanse.Content.Bosses.Doomsayer;
using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Common.Systems;

public class BossChecklistSupport : ModSystem
{
    public const string DreamAnomalyClass = "DreamAnomaly";

    public static bool DoomsayerDowned;
    public static bool DreamAnomalyDowned;

    public override void ClearWorld()
    {
        DoomsayerDowned = false;
        DreamAnomalyDowned = false;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag["DoomsayerDowned"] = DoomsayerDowned;
        tag["DreamAnomalyDowned"] = DreamAnomalyDowned;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        DoomsayerDowned = tag.GetBool("DoomsayerDowned");
        DreamAnomalyDowned = tag.GetBool("DreamAnomalyDowned");
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.WriteFlags(DoomsayerDowned, DreamAnomalyDowned);
    }

    public override void NetReceive(BinaryReader reader)
    {
        reader.ReadFlags(out DoomsayerDowned, out DreamAnomalyDowned);
    }

    public override void PostSetupContent()
    {
        if (!ModLoader.TryGetMod("BossChecklist", out Mod checklist))
            return;

        // The number sets the order: higher appears later in progression.
        Log(checklist, "AncientDoomsayer", 21.5f, () => DoomsayerDowned,
            new List<int> { ModContent.NPCType<AncientDoomsayer>() },
            ModContent.ItemType<SparklyDoomsayerSigil>(), "Ancient Doomsayer",
            "Use a Sparkly Doomsayer Sigil.");

        Log(checklist, "HollowSpawn", 23.5f, () => SkyAbyssSystem.Generated,
            new List<int> { ModContent.NPCType<HollowSpawn>(), ModContent.NPCType<HollowAscended>() },
            ModContent.ItemType<EntropicSkull>(), "Hollow Spawn",
            "Use an Entropic Skull.");

        // Primordial Wyrm is a base Calamity boss that Calamity doesn't log itself.
        if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) &&
            ModContent.TryFind("CalamityMod/PrimordialWyrmHead", out ModNPC wyrm))
        {
            Log(checklist, "PrimordialWyrm", 23.6f,
                () => calamity.Call("GetBossDowned", "primordialwyrm") is true,
                new List<int> { wyrm.Type },
                null, "Primordial Wyrm",
                "Teleport while suffering Chaos State in the Abyss.");
        }

        Log(checklist, "Sodis", 23.7f, () => SodisWorld.downedSodis,
            new List<int> { ModContent.NPCType<SodisBoss>() },
            ModContent.ItemType<ReactiveCore>(), "Sodis, the Reactive Guardian",
            "Use a Reactive Core, crafted at an Esserforge.");

        // 19.63 is right after Signus (19.62), the last of the Rune of Kos bosses.
        if (Mod.TryFind(DreamAnomalyClass, out ModNPC dreamAnomaly))
        {
            Log(checklist, DreamAnomalyClass, 19.63f, () => DreamAnomalyDowned,
                new List<int> { dreamAnomaly.Type },
                null, "■■■■■ ■■■■■■■",
                "Use ■■■■ ■■ ■■■■■■■■■■ in a Hallowed Desert");
        }
    }

    private void Log(Mod checklist, string key, float order, Func<bool> downed, List<int> npcs, int? summon,
        string name, string info)
    {
        var extraInfo = new Dictionary<string, object>
        {
            ["displayName"] = Language.GetOrRegister(Mod.GetLocalizationKey($"BossChecklist.{key}.Name"), () => name),
            ["spawnInfo"] = Language.GetOrRegister(Mod.GetLocalizationKey($"BossChecklist.{key}.SpawnInfo"), () => info)
        };

        if (summon.HasValue)
            extraInfo["spawnItems"] = summon.Value;

        checklist.Call("LogBoss", Mod, key, order, downed, npcs, extraInfo);
    }
}

public class BossChecklistKillTracker : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        bool changed = false;

        if (npc.type == ModContent.NPCType<AncientDoomsayer>())
        {
            BossChecklistSupport.DoomsayerDowned = true;
            changed = true;
        }
        else if (npc.ModNPC?.Mod == Mod && npc.ModNPC.Name == BossChecklistSupport.DreamAnomalyClass)
        {
            BossChecklistSupport.DreamAnomalyDowned = true;
            changed = true;
        }

        if (changed && Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.WorldData);
    }
}
