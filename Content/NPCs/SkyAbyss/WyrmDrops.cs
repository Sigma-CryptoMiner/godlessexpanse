using godlessexpanse.Common.Systems;
using godlessexpanse.Content.Items.Materials;
using System;
using System.Collections.Generic;
using godlessexpanse.Content.Bosses.Noxus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.NPCs.SkyAbyss;

public class WyrmDrops : GlobalNPC
{
    private static bool IsWyrm(NPC npc) => npc.ModNPC is { } mod && mod.Mod.Name == "CalamityMod" &&
        (mod.Name == "PrimordialWyrmHead" || mod.Name == "AdultEidolonWyrmHead");

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        if (IsWyrm(npc))
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WyrmTooth>(), 1, 12, 16));
    }

    public override void OnKill(NPC npc)
    {
        if (IsWyrm(npc))
            ExpansionSystem.WyrmDowned = true;
    }
}
