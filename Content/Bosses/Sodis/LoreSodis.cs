using CalamityMod.Items.LoreItems;
using Terraria.ID;

namespace godlessexpanse.Content.Bosses.Sodis;

public class LoreSodis : LoreItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 30;
        Item.consumable = false;
        Item.rare = ItemRarityID.Purple;
    }
}
