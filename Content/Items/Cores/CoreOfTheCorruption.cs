using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheCorruption : BiomeCore
    {
        protected override Color GlowColor => new Color(169, 57, 249);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.EbonstoneBlock, 250)
                .AddIngredient(ItemID.Ebonwood, 500)
                .AddIngredient(ItemID.RottenChunk, 50)
                .AddIngredient(ItemID.WormTooth, 25)
                .AddIngredient(ItemID.VileMushroom, 15)
                .AddIngredient(ItemID.Deathweed, 15)
                .AddIngredient(ItemID.DemoniteBar, 75)
                .AddIngredient(ItemID.ShadowScale, 30)
                .AddIngredient(ItemID.CursedFlame, 30)
                .AddIngredient(ItemID.CorruptFishingCrateHard, 5)
                .AddIngredient(ItemID.EaterofPlankton, 1)
                .AddIngredient(ItemID.ShadowOrb, 1)
                .AddIngredient(ItemID.Vilethorn, 1)
                .AddIngredient(ItemID.MusicBoxCorruption, 1)
                .AddIngredient(ItemID.MusicBoxUndergroundCorruption, 1)
                .AddIngredient(ItemID.CorruptionKey, 1)
                .AddIngredient(ItemID.WormFood, 1)
                .AddIngredient<CalamityMod.Items.SummonItems.Teratoma>(1)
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