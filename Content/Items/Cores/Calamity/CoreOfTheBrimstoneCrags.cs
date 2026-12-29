using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores.Calamity
{
    public class CoreOfTheBrimstoneCrags : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 57, 114);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<CalamityMod.Items.Placeables.Crags.BrimstoneSlag>(250)
				.AddIngredient<CalamityMod.Items.Placeables.Crags.ScorchedRemains>(250)
				.AddIngredient<CalamityMod.Items.Placeables.Crags.ScorchedBone>(500)
				.AddIngredient<CalamityMod.Items.Materials.EssenceofHavoc>(30)
				.AddIngredient<CalamityMod.Items.Fishing.BrimstoneCragCatches.Bloodfin>(30)
                .AddIngredient<CalamityMod.Items.Materials.UnholyCore>(50)
				.AddIngredient<CalamityMod.Items.Materials.Bloodstone>(25)
				.AddIngredient<CalamityMod.Items.Weapons.Ranged.SlagfireDouser>(1)
				.AddIngredient<CalamityMod.Items.Fishing.BrimstoneCragCatches.BrimstoneCrate>(5)
				.AddIngredient<CalamityMod.Items.Fishing.BrimstoneCragCatches.Slurpfish>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.CharredIdol>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.EyeofDesolation>(1)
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