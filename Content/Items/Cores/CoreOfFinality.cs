using godlessexpanse.Content.Tiles;
using godlessexpanse.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using godlessexpanse.Content.Items.Cores.Calamity;
using CalamityMod;
using godlessexpanse.Content.Rarities;
using Microsoft.Xna.Framework;

namespace godlessexpanse.Content.Items.Cores
{
    public class CoreOfFinality : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemNoGravity[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.rare = ModContent.RarityType<FinalityRarity>();
            Item.width = 150;
            Item.height = 310;
            Item.maxStack = 1;
            Item.value = Item.sellPrice(platinum: 10);
        }

        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Main.DiscoColor.ToVector3() * 0.75f);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                // Vanilla Cores
                .AddIngredient<CoreOfTheForest>()
                .AddIngredient<CoreOfTheDesert>()
                .AddIngredient<CoreOfTheTundra>()
                .AddIngredient<CoreOfTheJungle>()
                .AddIngredient<CoreOfTheOcean>()
                .AddIngredient<CoreOfTheGlowingMushrooms>()
                .AddIngredient<CoreOfTheStars>()
                .AddIngredient<CoreOfTheDungeon>()
                .AddIngredient<CoreOfTheUnderworld>()
                .AddIngredient<CoreOfTheCorruption>()
                .AddIngredient<CoreOfTheCrimson>()
                .AddIngredient<CoreOfTheHallow>()
                .AddIngredient<CoreOfTheSunkenSea>()
                .AddIngredient<CoreOfTheSulphurousSea>()
                .AddIngredient<CoreOfTheAstralInfection>()
                .AddIngredient<CoreOfTheBrimstoneCrags>()
                .AddIngredient<CoreOfTheAbyss>()
				.AddIngredient<StiriaticBar>(5);

            recipe.AddTile<EsserforgeTile>();

            recipe.Register();
        }

        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            if (line.Mod == "Terraria" && line.Name == "ItemName")
            {
                FinalityRarity.Draw(Item, line);
                return false;
            }
            return true;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            var colors = FinalityRarity.OutlineColors;
            float rate = Main.GlobalTimeWrappedHourly * 4f;
            int index = (int)(rate % colors.Count);
            Color current = colors[index];
            Color next = colors[(index + 1) % colors.Count];
            return Color.Lerp(current, next, rate % 1f);
        }
    }
}