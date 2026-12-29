using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// Bar material. Add the bar recipe in the bar's own AddRecipes later.
public class EntropyCrystal : ModItem
{
    public override LocalizedText Tooltip => this.GetLocalization("Tooltip", () =>
        "The power of an entropic god pulses through this crystal");

    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

    public override void SetDefaults()
    {
        Item.width = 23;
        Item.height = 38;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Purple;
        Item.value = Item.sellPrice(gold: 2);
    }
}
