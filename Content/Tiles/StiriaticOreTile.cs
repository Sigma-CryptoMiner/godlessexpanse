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

namespace godlessexpanse.Content.Tiles;

public class StiriaticOreTile : AbyssOreTile
{
    protected override int Power => 1200;
    protected override int Drop => ModContent.ItemType<StiriaticOre>();
    protected override Color MapColor => new(230, 130, 40);
}
