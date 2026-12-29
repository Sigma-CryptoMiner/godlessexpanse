using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheStars : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 217, 57);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.Cloud, 250)
                .AddIngredient(ItemID.RainCloud, 50)
                .AddIngredient(ItemID.FallenStar, 25)
                .AddIngredient(ItemID.SoulofFlight, 15)
                .AddIngredient<CalamityMod.Items.Placeables.Ores.AerialiteOreDisenchanted>(25)
                .AddIngredient<CalamityMod.Items.Materials.AerialiteBar>(50)
                .AddIngredient<CalamityMod.Items.Materials.EssenceofSunlight>(50)
                .AddIngredient(ItemID.Feather, 30)
                .AddIngredient(ItemID.FloatingIslandFishingCrateHard, 5)
                .AddIngredient(ItemID.Cloudfish, 1)
                .AddIngredient(ItemID.SkyMill, 1)
                .AddIngredient(ItemID.MusicBoxSpace, 1)
                .AddIngredient(ItemID.MusicBoxSpaceAlt, 1)
                .AddIngredient<CalamityMod.Items.SummonItems.MarkofProvidence>(1)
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