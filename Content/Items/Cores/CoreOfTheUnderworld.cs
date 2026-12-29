using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheUnderworld : BiomeCore
    {
        protected override Color GlowColor => new Color(249, 121, 57);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.AshBlock, 250)
                .AddIngredient(ItemID.AshWood, 500)
                .AddIngredient(ItemID.Obsidian, 30)
                .AddIngredient<CalamityMod.Items.Materials.UnholyEssence>(30)
                .AddIngredient(ItemID.LivingFireBlock, 25)
                .AddIngredient(ItemID.ShadowChest, 5)
                .AddIngredient(ItemID.HellstoneBar, 75)
                .AddIngredient(ItemID.Fireblossom, 15)
                .AddIngredient(ItemID.LavaCrateHard, 5)
                .AddIngredient(ItemID.DemonScythe, 1)
                .AddIngredient(ItemID.LavaBucket, 1)
                .AddIngredient(ItemID.MusicBoxHell, 1)
                .AddIngredient(ItemID.GuideVoodooDoll, 1)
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