using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public class RipperShark : AbyssPick
{
    public override void SetDefaults()
    {
        Setup(250, 110, 4, 12);
        Item.tileBoost = 5;
    }

    public override void AddRecipes()
    {
        Mod calamity = ModLoader.GetMod("CalamityMod");
        CreateRecipe()
            .AddIngredient(calamity, "ReaperTooth", 10)
            .AddIngredient(ItemID.ReaverShark)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
