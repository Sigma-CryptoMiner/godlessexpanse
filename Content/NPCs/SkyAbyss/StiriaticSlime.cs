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

public class StiriaticSlime : AbyssSlime
{
    protected override bool Unlocked => ExpansionSystem.WyrmDowned;
    protected override int Ore => ModContent.ItemType<StiriaticOre>();
}
