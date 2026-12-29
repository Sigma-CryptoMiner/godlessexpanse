using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;
using godlessexpanse.Content.Bosses.Doomsayer;

namespace godlessexpanse.Content.Items.Cores.Calamity
{
    public class CoreOfTheAbyss : BiomeCore
    {
        protected override Color GlowColor => new Color(22, 38, 89);

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<CalamityMod.Items.Placeables.Abyss.SulphurousShale>(50)
				.AddIngredient<CalamityMod.Items.Placeables.Abyss.AbyssGravel>(50)
				.AddIngredient<CalamityMod.Items.Placeables.Abyss.PyreMantle>(50)
				.AddIngredient<CalamityMod.Items.Placeables.Abyss.Voidstone>(50)
                .AddIngredient<CalamityMod.Items.Placeables.Abyss.PlantyMush>(30)
                .AddIngredient<CalamityMod.Items.Materials.DepthCells>(15)
                .AddIngredient<CalamityMod.Items.Materials.Lumenyl>(15)
                .AddIngredient<CalamityMod.Items.Materials.ScoriaBar>(75)
				.AddIngredient<CalamityMod.Items.Materials.RuinousSoul>(30)
			    .AddIngredient<CalamityMod.Items.Weapons.Magic.EidolonStaff>(1)
				.AddIngredient<CalamityMod.Items.Weapons.Melee.GrandDad>(1)
				.AddIngredient<CalamityMod.Items.Weapons.Magic.EidolicWail>(1)
				.AddIngredient<CalamityMod.Items.Weapons.Rogue.Valediction>(1)
				.AddIngredient<CalamityMod.Items.Weapons.Summon.CalamarisLament>(1)
				.AddIngredient<CalamityMod.Items.Pets.AbyssShellFossil>(1)
                .AddIngredient<CalamityMod.Items.SummonItems.Terminus>(1)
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