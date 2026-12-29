using godlessexpanse.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

    public class NatrisodicPlating : SodisItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;
        public override void SetDefaults() => Material(120);

        public override void AddRecipes()
        {
            if (ModContent.TryFind("CalamityMod/DubiousPlating", out ModItem plating))
                CreateRecipe(5).AddIngredient<NatrisodicBar>().AddIngredient(plating.Type, 5).AddTile<EsserforgeTile>().Register();
        }
    }
