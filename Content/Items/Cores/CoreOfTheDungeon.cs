using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheDungeon : BiomeCore
    {
        protected override Color GlowColor => new Color(57, 105, 249);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.BlueBrick, 100)
                .AddIngredient(ItemID.PinkBrick, 100)
				.AddIngredient(ItemID.GreenBrick, 100)
                .AddIngredient(ItemID.Ectoplasm, 30)
                .AddIngredient<CalamityMod.Items.Materials.Necroplasm>(30)
                .AddIngredient(ItemID.Bone, 25)
                .AddIngredient(ItemID.GoldenKey, 5)
                .AddIngredient(ItemID.SpectreBar, 75)
                .AddIngredient(ItemID.Book, 30)
                .AddIngredient(ItemID.Spike, 30)
                .AddIngredient(ItemID.DungeonFishingCrateHard, 5)
                .AddIngredient(ItemID.ShadowKey, 1)
                .AddIngredient(ItemID.PaladinsShield, 1)
                .AddIngredient(ItemID.PaladinsHammer, 1)
                .AddIngredient(ItemID.MusicBoxDungeon, 1)
                .AddIngredient(ItemID.ClothierVoodooDoll, 1)
                .AddIngredient<CalamityMod.Items.SummonItems.EidolonTablet>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.MarkofProvidence>(1)
				.AddIngredient<CalamityMod.Items.SummonItems.NecroplasmicBeacon>(1)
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