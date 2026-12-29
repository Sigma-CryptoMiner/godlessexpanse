using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheDesert : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 173, 57);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.SandBlock, 250)
				.AddIngredient(ItemID.Sandstone, 250)
				.AddIngredient(ItemID.PalmWood, 500)
                .AddIngredient(ItemID.Cactus, 50)
				.AddIngredient(ItemID.AncientCloth, 30)
                .AddIngredient(ItemID.Waterleaf, 15)
				.AddIngredient(ItemID.FossilOre, 75)
                .AddIngredient(ItemID.AntlionMandible, 30)
                .AddIngredient(ItemID.OasisCrateHard, 5)
                .AddIngredient(ItemID.ScorpioFish, 1)
                .AddIngredient(ItemID.AncientHorn, 1)
                .AddIngredient(ItemID.MusicBoxDesert, 1)
                .AddIngredient(ItemID.MusicBoxUndergroundDesert, 1)
				.AddIngredient(ItemID.DungeonDesertKey, 1)
				.AddIngredient<CalamityMod.Items.SummonItems.DesertMedallion>(1)    
				.AddIngredient<MaskShard>(5);

            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind<ModTile>("CosmicAnvil", out ModTile cosmicAnvil))
            {
                recipe.AddTile(cosmicAnvil.Type);
            }

            recipe.Register();
		 Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
        }
    }
}