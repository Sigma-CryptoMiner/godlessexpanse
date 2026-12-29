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

namespace godlessexpanse.Content.Items.Materials;

public abstract class AbyssMaterial : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 20;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Purple;
    }
}
