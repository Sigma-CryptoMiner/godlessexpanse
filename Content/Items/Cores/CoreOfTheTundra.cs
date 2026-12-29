using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheTundra : BiomeCore
    {
        protected override Color GlowColor => new Color(57, 185, 249);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.SnowBlock, 250)
				.AddIngredient(ItemID.IceBlock, 250)
				.AddIngredient(ItemID.BorealWood, 500)
				.AddIngredient<CalamityMod.Items.Materials.EssenceofEleum>(30)
				.AddIngredient(ItemID.Shiverthorn, 15)
                .AddIngredient(ItemID.IceFeather, 5)
				.AddIngredient<CalamityMod.Items.Materials.CryonicBar>(75)
                .AddIngredient(ItemID.FrostCore, 5)
                .AddIngredient(ItemID.FrozenCrateHard, 5)
				.AddIngredient(ItemID.MutantFlinxfin, 1)
                .AddIngredient<CalamityMod.Items.Pets.FrostyBatBottle>(1)
                .AddIngredient(ItemID.MusicBoxSnow, 1)
                .AddIngredient(ItemID.MusicBoxIce, 1)
				.AddIngredient(ItemID.FrozenKey, 1)
				.AddIngredient(ItemID.DeerThing, 1)
				.AddIngredient<CalamityMod.Items.SummonItems.CryoKey>(1)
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