using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Tiles;
using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Placeables;

public class Esserforge : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<EsserforgeTile>());
        Item.width = 48;
        Item.height = 48;
        Item.rare = ItemRarityID.Purple;
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<EssericOre>(30)
        .AddIngredient(ModLoader.GetMod("CalamityMod"), "DraedonsForge")
        .Register();
}
