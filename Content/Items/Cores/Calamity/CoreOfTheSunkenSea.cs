using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores.Calamity
{
    public class CoreOfTheSunkenSea : BiomeCore
    {
        protected override Color GlowColor => new Color(57, 211, 249);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<CalamityMod.Items.Placeables.SunkenSea.Navystone>(250)
				.AddIngredient<CalamityMod.Items.Placeables.SunkenSea.EutrophicSand>(250)
				.AddIngredient<CalamityMod.Items.Placeables.FurnitureDriftwood.Driftwood>(500)
				.AddIngredient<CalamityMod.Items.Materials.MolluskHusk>(30)
				.AddIngredient<CalamityMod.Items.Placeables.SunkenSea.PrismShard>(30)
                .AddIngredient<CalamityMod.Items.Placeables.SunkenSea.SeaPrism>(75)
				.AddIngredient<CalamityMod.Items.Accessories.GiantPearl>(1)
				.AddIngredient<CalamityMod.Items.Fishing.SunkenSeaCatches.PrismCrate>(5)
				.AddIngredient<CalamityMod.Items.Fishing.SunkenSeaCatches.Serpentuna>(1)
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