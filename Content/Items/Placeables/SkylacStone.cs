using godlessexpanse.Content.Tiles;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Placeables;

public class SkylacStone : ModItem
{
    public override void SetDefaults() => Item.DefaultToPlaceableTile(ModContent.TileType<SkylacStoneTile>());
}
