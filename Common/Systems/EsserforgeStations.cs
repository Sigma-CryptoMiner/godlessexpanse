using godlessexpanse.Content.Tiles;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Common.Systems;

// Makes the Esserforge count as every crafting station used by any loaded recipe.
public class EsserforgeStations : ModSystem
{
    public override void PostAddRecipes()
    {
        int forge = ModContent.TileType<EsserforgeTile>();
        HashSet<int> stations = new();
        for (int i = 0; i < Recipe.numRecipes; i++)
            stations.UnionWith(Main.recipe[i].requiredTile.Where(tile => tile >= 0 && tile != forge));

        TileLoader.GetTile(forge).AdjTiles = stations.ToArray();

        // Liquid requirements are not tiles, so they are flagged separately.
        TileID.Sets.CountsAsWaterSource[forge] = true;
        TileID.Sets.CountsAsLavaSource[forge] = true;
        TileID.Sets.CountsAsHoneySource[forge] = true;
    }
}
