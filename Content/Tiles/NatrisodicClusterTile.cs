using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Tiles;

public class NatrisodicClusterTile : SodisOreTile
{
    public override void SetStaticDefaults()
    {
        Setup(250, DustID.Silver, new Color(170, 170, 176));
        MinPick = 1300;
    }
}