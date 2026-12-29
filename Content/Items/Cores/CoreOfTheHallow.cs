using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheHallow : BiomeCore
    {
        protected override Color GlowColor => new Color(57, 249, 248);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.PearlstoneBlock, 250)
                .AddIngredient(ItemID.Pearlwood, 500)
				.AddIngredient(ItemID.RainbowBrick, 50)
                .AddIngredient(ItemID.PixieDust, 50)
                .AddIngredient(ItemID.UnicornHorn, 15)
				.AddIngredient(ItemID.HallowedBar, 75)
                .AddIngredient(ItemID.CrystalShard, 30)
                .AddIngredient(ItemID.HallowedFishingCrateHard, 5)
                .AddIngredient(ItemID.UnicornFish, 1)
                .AddIngredient(ItemID.FairyBell, 1)
                .AddIngredient(ItemID.EmpressBlade, 1)
				.AddIngredient(ItemID.CrystalNinjaHelmet, 1)
				.AddIngredient(ItemID.CrystalNinjaChestplate, 1)
				.AddIngredient(ItemID.CrystalNinjaLeggings, 1)
                .AddIngredient(ItemID.MusicBoxTheHallow, 1)
                .AddIngredient(ItemID.MusicBoxUndergroundHallow, 1)
                .AddIngredient(ItemID.HallowedKey, 1)
                .AddIngredient(ItemID.QueenSlimeCrystal, 1)
                .AddIngredient(ItemID.EmpressButterfly, 1)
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