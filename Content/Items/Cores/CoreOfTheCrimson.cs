using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Noxus;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheCrimson : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 56, 57);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.CrimstoneBlock, 250)
                .AddIngredient(ItemID.Shadewood, 500)
                .AddIngredient(ItemID.Vertebrae, 50)
                .AddIngredient(ItemID.ViciousMushroom, 15)
                .AddIngredient(ItemID.Deathweed, 15)
                .AddIngredient(ItemID.CrimtaneBar, 75)
                .AddIngredient(ItemID.TissueSample, 30)
                .AddIngredient(ItemID.Ichor, 30)
                .AddIngredient(ItemID.CrimsonFishingCrateHard, 5)
                .AddIngredient(ItemID.BloodyManowar, 1)
                .AddIngredient(ItemID.CrimsonHeart, 1)
                .AddIngredient(ItemID.CrimsonRod, 1)
                .AddIngredient(ItemID.MusicBoxCrimson, 1)
                .AddIngredient(ItemID.MusicBoxUndergroundCrimson, 1)
                .AddIngredient(ItemID.CrimsonKey, 1)
                .AddIngredient(ItemID.BloodySpine, 1)
                .AddIngredient<CalamityMod.Items.SummonItems.BloodyWormFood>(1)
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