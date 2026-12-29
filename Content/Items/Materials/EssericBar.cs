using godlessexpanse.Content.Tiles;
using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

public class EssericBar : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 30;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Purple;
        Item.value = Item.sellPrice(gold: 5);
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<EssericOre>(10)
        .AddIngredient<EntropyCrystal>()
        .AddTile<EsserforgeTile>()
        .Register();
}
