using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfTheOcean : BiomeCore
    {
        protected override Color GlowColor => new Color(56, 249, 191);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.SandBlock, 250)
                .AddIngredient(ItemID.PalmWood, 500)
                .AddIngredient(ItemID.ShellPileBlock, 50)
                .AddIngredient(ItemID.BlackInk, 15)
                .AddIngredient(ItemID.SharkFin, 15)
                .AddIngredient(ItemID.Glowstick, 30)
                .AddIngredient(ItemID.PurpleMucos, 5)
                .AddIngredient(ItemID.OceanCrateHard, 5)
                .AddIngredient(ItemID.CapnTunabeard, 1)
				.AddIngredient(ItemID.ReaverShark, 1)
                .AddIngredient<CalamityMod.Items.Accessories.AquaticHeart>(1)
                .AddIngredient(ItemID.Megashark, 1)
                .AddIngredient(ItemID.MusicBoxOcean, 1)
                .AddIngredient(ItemID.MusicBoxOceanAlt, 1)
                .AddIngredient<CalamityMod.Items.SummonItems.NaiadsWarhorn>(1)
				.AddIngredient(ItemID.TruffleWorm, 1)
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