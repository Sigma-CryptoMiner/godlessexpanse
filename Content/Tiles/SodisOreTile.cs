using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Tiles;

    public abstract class SodisOreTile : ModTile
    {
        protected void Setup(int minPick, int dust, Color map)
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 900;
            TileID.Sets.Ore[Type] = true;
            MinPick = minPick;
            MineResist = 4f;
            DustType = dust;
            HitSound = Terraria.ID.SoundID.Tink;
            AddMapEntry(map, CreateMapEntryName());

            // Blend seamlessly with the Exodium shell around the planetoids.
            if (ModContent.TryFind("CalamityMod/ExodiumOre", out ModTile exodium))
            {
                Main.tileMerge[Type][exodium.Type] = true;
                Main.tileMerge[exodium.Type][Type] = true;
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
