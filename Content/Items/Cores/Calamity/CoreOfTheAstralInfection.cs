using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores.Calamity
{
    public class CoreOfTheAstralInfection : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 57, 217);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<CalamityMod.Items.Placeables.Astral.AstralStone>(250)
				.AddIngredient<CalamityMod.Items.Placeables.Astral.AstralDirt>(250)
				.AddIngredient<CalamityMod.Items.Placeables.FurnitureMonolith.AstralMonolith>(500)
				.AddIngredient<CalamityMod.Items.Materials.StarblightSoot>(30)
				.AddIngredient<CalamityMod.Items.Placeables.Astral.CelestialRemains>(30)
				.AddIngredient<CalamityMod.Items.Potions.AureusCell>(30)
                .AddIngredient<CalamityMod.Items.Materials.AstralBar>(75)
				.AddIngredient<CalamityMod.Items.Materials.TitanHeart>(5)	
				.AddIngredient<CalamityMod.Items.Weapons.Magic.GloriousEnd>(1)
				.AddIngredient<CalamityMod.Items.Fishing.AstralCatches.AstralCrate>(5)
				.AddIngredient<CalamityMod.Items.Placeables.Furniture.AstralBeaconItem>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.AstralChunk>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.Starcore>(1)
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