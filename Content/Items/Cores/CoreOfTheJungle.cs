using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheJungle : BiomeCore
    {
        protected override Color GlowColor => new Color(57, 249, 56);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.MudBlock, 250)
				.AddIngredient(ItemID.LihzahrdBrick, 50)
				.AddIngredient(ItemID.RichMahogany, 500)
				.AddIngredient<CalamityMod.Items.Materials.PlagueCellCanister>(30)
				.AddIngredient(ItemID.Moonglow, 15)
                .AddIngredient<CalamityMod.Items.Materials.EffulgentFeather>(15)
				.AddIngredient(ItemID.ChlorophyteBar, 25)
				.AddIngredient<CalamityMod.Items.Materials.PerennialBar>(25)
				.AddIngredient<CalamityMod.Items.Materials.UelibloomBar>(25)
                .AddIngredient(ItemID.JungleSpores, 20)
                .AddIngredient(ItemID.JungleFishingCrateHard, 5)
				.AddIngredient(ItemID.Catfish, 1)
				.AddIngredient(ItemID.MusicBoxJungle, 1)
                .AddIngredient(ItemID.MusicBoxUndergroundJungle, 1)
				.AddIngredient(ItemID.JungleKey, 1)
				.AddIngredient<CalamityMod.Items.SummonItems.Portabulb>(1)
				.AddIngredient(ItemID.LihzahrdPowerCell, 1)
				.AddIngredient<CalamityMod.Items.SummonItems.Abombination>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.ExoticPheromones>(1)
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