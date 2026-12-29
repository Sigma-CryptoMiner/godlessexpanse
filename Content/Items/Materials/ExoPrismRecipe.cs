using godlessexpanse.Content.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

// One of each reactive core and a Dubious Plating refine into an Exo Prism.
public class ExoPrismRecipe : ModSystem
{
    public override void AddRecipes()
    {
        if (ModContent.TryFind("CalamityMod/ExoPrism", out ModItem prism) &&
            ModContent.TryFind("CalamityMod/DubiousPlating", out ModItem plating))
            Recipe.Create(prism.Type)
                .AddIngredient<BloodredReactiveCore>()
                .AddIngredient<AcidatedReactiveCore>()
                .AddIngredient<NocticReactiveCore>()
                .AddIngredient<WaterfreezeReactiveCore>()
                .AddIngredient(plating.Type)
                .AddTile<EsserforgeTile>()
                .Register();
    }
}
