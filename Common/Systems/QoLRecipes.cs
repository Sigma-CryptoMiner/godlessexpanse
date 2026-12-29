using godlessexpanse.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Items.SummonItems;
using godlessexpanse.Content.Items.Cores;
using godlessexpanse.Content.Items.Cores.Calamity;

namespace godlessexpanse.Common.Systems
{
    public class QoLRecipes : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup evilBossDrop = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.ShadowScale)}",
                ItemID.ShadowScale,
                ItemID.TissueSample
            );
            RecipeGroup.RegisterGroup("godlessexpanse:EvilBossDrops", evilBossDrop);
        }

        public override void AddRecipes()
        {
			  ModTile cosmicAnvil = null;
            ModTile draedonsForge = null;
            bool hasCalamity = ModLoader.TryGetMod("CalamityMod", out Mod calamity);
            bool hasCosmicAnvil = hasCalamity && calamity.TryFind<ModTile>("CosmicAnvil", out cosmicAnvil);
            bool hasDraedonsForge = hasCalamity && calamity.TryFind<ModTile>("DraedonsForge", out draedonsForge);
			
            // 1. Disenchanted Aerialite Ore
            Recipe.Create(ModContent.ItemType<CalamityMod.Items.Placeables.Ores.AerialiteOreDisenchanted>(), 5)
                .AddRecipeGroup("godlessexpanse:EvilBossDrops", 5)
                .AddIngredient(ItemID.SoulofNight, 1)
                .AddIngredient<CalamityMod.Items.Placeables.Ores.AerialiteOre>(5)
                .AddTile(TileID.Anvils)
                .Register();

            // 2. Terminus
            Recipe terminusRecipe = Recipe.Create(ModContent.ItemType<Terminus>(), 1)
                .AddIngredient<CalamityMod.Items.Materials.CosmiliteBar>(5)
                .AddIngredient<CalamityMod.Items.Placeables.Abyss.Voidstone>(50)
                .AddIngredient<CalamityMod.Items.LoreItems.LorePrelude>(1);

            

            terminusRecipe.Register();

            // 3. Duplication Recipes for All 17 Biome Cores (1 Core + 1 Ascendant Spirit Essence = 2 Cores)
            int[] allBiomeCores = new int[]
            {
                ModContent.ItemType<CoreOfTheForest>(),
                ModContent.ItemType<CoreOfTheDesert>(),
                ModContent.ItemType<CoreOfTheTundra>(),
                ModContent.ItemType<CoreOfTheJungle>(),
                ModContent.ItemType<CoreOfTheOcean>(),
                ModContent.ItemType<CoreOfTheGlowingMushrooms>(),
                ModContent.ItemType<CoreOfTheStars>(),
                ModContent.ItemType<CoreOfTheDungeon>(),
                ModContent.ItemType<CoreOfTheUnderworld>(),
                ModContent.ItemType<CoreOfTheCorruption>(),
                ModContent.ItemType<CoreOfTheCrimson>(),
                ModContent.ItemType<CoreOfTheHallow>(),
                ModContent.ItemType<CoreOfTheAbyss>(),
                ModContent.ItemType<CoreOfTheAstralInfection>(),
                ModContent.ItemType<CoreOfTheBrimstoneCrags>(),
                ModContent.ItemType<CoreOfTheSulphurousSea>(),
                ModContent.ItemType<CoreOfTheSunkenSea>()
            };

            

 foreach (int coreType in allBiomeCores)
            {
                Recipe dupRecipe = Recipe.Create(coreType, 2)
                    .AddIngredient(coreType, 1)
                    .AddIngredient<AscendantSpiritEssence>(1);

                if (hasCosmicAnvil)
                {
                    dupRecipe.AddTile(cosmicAnvil.Type);
                }

                dupRecipe.Register();
            }

            // 4. Duplication Recipe for Core of Finality (1 Core of Finality + 5 Shadowspec Bars = 2 Cores of Finality)
            Recipe finalityDup = Recipe.Create(ModContent.ItemType<CoreOfFinality>(), 2)
                .AddIngredient<CoreOfFinality>(1)
                .AddIngredient<CalamityMod.Items.Materials.ShadowspecBar>(5);

            finalityDup.AddTile<EsserforgeTile>();

            finalityDup.Register();
        }
    }
}
