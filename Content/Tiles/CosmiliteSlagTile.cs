using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Tiles;

    public class CosmiliteSlagTile : SodisOreTile
    {
        public override void SetStaticDefaults() => Setup(225, DustID.PurpleTorch, new Color(154, 138, 184));
    }
