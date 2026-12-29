using godlessexpanse.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

public class NatrisodicCluster : SodisItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<NatrisodicClusterTile>());
        Material(100);
    }
}