using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Tiles;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public class StiriaticStriker : TripleTool
{
    protected override int Power => 1300;
    protected override float HitsPerSecond => 16f;

    public override void SetDefaults() => SetupTool(900, 70);

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<Pyrethalon>()
        .AddIngredient<StiriaticBar>(5)
        .AddTile<EsserforgeTile>()
        .Register();
}
