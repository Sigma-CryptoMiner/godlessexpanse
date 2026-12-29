using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheGlowingMushrooms : BiomeCore
    {
        protected override Color GlowColor => new Color(143, 168, 214);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.MudBlock, 250)
				.AddIngredient(ItemID.GlowingMushroom, 500)
                .AddIngredient(ItemID.MushroomGrassSeeds, 50)
				.AddIngredient(ItemID.ShroomiteBar, 75)
                .AddIngredient(ItemID.Autohammer, 1)
                .AddIngredient(ItemID.AmanitaFungifin, 1)
                .AddIngredient(ItemID.MushroomSpear, 1)
				.AddIngredient(ItemID.Hammush, 1)
				.AddIngredient(ItemID.MySon, 1)
				.AddIngredient<CalamityMod.Items.Potions.Alcohol.OddMushroom>(1)
                .AddIngredient(ItemID.MusicBoxMushrooms, 1)
				.AddIngredient<CalamityMod.Items.SummonItems.DecapoditaSprout>(1)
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