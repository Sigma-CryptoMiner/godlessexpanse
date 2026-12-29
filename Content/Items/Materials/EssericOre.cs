using godlessexpanse.Content.Tiles;
using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

public class EssericOre : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<EssericOreTile>());
        Item.rare = ItemRarityID.Purple;
    }
}
