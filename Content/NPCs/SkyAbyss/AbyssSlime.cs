using godlessexpanse.Content.Biomes.SkyAbyss;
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

public abstract class AbyssSlime : ModNPC
{
    protected abstract bool Unlocked { get; }
    protected abstract int Ore { get; }

    public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

    public override void SetDefaults()
    {
        NPC.width = 56;
        NPC.height = 36;
        NPC.lifeMax = 40000;
        NPC.damage = 150;
        NPC.defense = 60;
        NPC.aiStyle = NPCAIStyleID.Slime;
        NPC.knockBackResist = 0.3f;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        AnimationType = NPCID.BlueSlime;
    }

    // Sky height counts too, so they appear before the islands exist.
    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
        Unlocked && (spawnInfo.Player.InModBiome<SkyAbyssBiome>() || spawnInfo.Player.ZoneSkyHeight) ? 0.3f : 0f;

    public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(Ore, 1, 5, 12));
}
