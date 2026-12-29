using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

    public abstract class SodisItem : ModItem
    {
        protected void Material(int silver)
        {
            Item.width = Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: silver);
            Item.rare = ItemRarityID.Purple;
        }
    }
