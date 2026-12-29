using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheForest : BiomeCore
    {
        protected override Color GlowColor => new Color(217, 155, 82);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.StoneBlock, 250)
                .AddIngredient(ItemID.Wood, 500)
				.AddIngredient(ItemID.DirtBlock, 50)
                .AddIngredient(ItemID.Gel, 50)
                .AddIngredient(ItemID.Lens, 15)
				.AddIngredient(ItemID.CopperBar, 75)
                .AddIngredient(ItemID.Acorn, 30)
                .AddIngredient(ItemID.WoodenCrateHard, 5)
                .AddIngredient(ItemID.Slimefish, 1)
                .AddIngredient(ItemID.GoldWorm, 1)
                .AddIngredient(ItemID.SlimeStaff, 1)
				.AddIngredient(ItemID.NinjaHood, 1)
				.AddIngredient(ItemID.NinjaShirt, 1)
				.AddIngredient(ItemID.NinjaPants, 1)
                .AddIngredient(ItemID.MusicBoxOverworldDay, 1)
                .AddIngredient(ItemID.MusicBoxAltOverworldDay, 1)
				.AddIngredient(ItemID.SlimeCrown, 1)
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