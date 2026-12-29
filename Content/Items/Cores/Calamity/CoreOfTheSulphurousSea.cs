using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores.Calamity
{
    public class CoreOfTheSulphurousSea : BiomeCore
    {
        protected override Color GlowColor => new Color(179, 249, 57);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<CalamityMod.Items.Placeables.Abyss.SulphurousSand>(250)
				.AddIngredient<CalamityMod.Items.Placeables.Abyss.SulphurousSandstone>(250)
				.AddIngredient<CalamityMod.Items.Placeables.FurnitureAcidwood.Acidwood>(500)
				.AddIngredient<CalamityMod.Items.Materials.SulphuricScale>(30)
				.AddIngredient<CalamityMod.Items.Materials.CorrodedFossil>(30)
                .AddIngredient<CalamityMod.Items.Weapons.Summon.GammaHeart>(1)
				.AddIngredient<CalamityMod.Items.Weapons.Ranged.FetidEmesis>(1)
				.AddIngredient<CalamityMod.Items.Accessories.AlluringBait>(1)
				.AddIngredient<CalamityMod.Items.Fishing.SulphurCatches.HydrothermalCrate>(5)
				.AddIngredient<CalamityMod.Items.SummonItems.Seafood>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.BloodwormItem>(1)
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