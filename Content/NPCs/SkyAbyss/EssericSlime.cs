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

public class EssericSlime : AbyssSlime
{
    protected override bool Unlocked => NoxusProgress.SpawnDefeated;
    protected override int Ore => ModContent.ItemType<EssericOre>();
}
