using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// Map icons for both forms. Overwrite the two Icon PNGs to change them.
public class HollowHeadIcons : GlobalNPC
{
    private static int spawnSlot = -1, ascendedSlot = -1;

    public override void Load()
    {
        spawnSlot = Mod.AddBossHeadTexture("godlessexpanse/Content/Bosses/Noxus/HollowSpawnIcon");
        ascendedSlot = Mod.AddBossHeadTexture("godlessexpanse/Content/Bosses/Noxus/HollowAscendedIcon");
    }

    public override void BossHeadSlot(NPC npc, ref int index)
    {
        if (npc.type == ModContent.NPCType<HollowSpawn>())
            index = spawnSlot;
        else if (npc.type == ModContent.NPCType<HollowAscended>())
            index = ascendedSlot;
    }
}
