using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Tiles;
using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public class AbysscentPickaxe : AbyssPick
{
    public override void SetDefaults()
    {
        Setup(1100, 450, 2, 6);
        Item.tileBoost = 55;
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<EssericBar>(20)
        .AddIngredient<RipperShark>()
        .AddTile<EsserforgeTile>()
        .Register();
}
