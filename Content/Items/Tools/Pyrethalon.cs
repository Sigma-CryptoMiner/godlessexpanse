using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Tiles;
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

namespace godlessexpanse.Content.Items.Tools;

public class Pyrethalon : AbyssPick
{
    public override void SetDefaults()
    {
        Setup(1200, 600, 2, 6);
        Item.tileBoost = 60;
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<WyrmTooth>(10)
        .AddIngredient<AbysscentPickaxe>()
        .AddTile<EsserforgeTile>()
        .Register();
}
