using godlessexpanse.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace godlessexpanse.Content.Tiles;

public class EssericOreTile : ModTile
{
    public override bool CanExplode(int i, int j) => false;

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileSpelunker[Type] = true;
        TileID.Sets.Ore[Type] = true;
        MinPick = 250;
        MineResist = 4f;
        DustType = DustID.IceTorch;
        HitSound = SoundID.Tink;
        RegisterItemDrop(ModContent.ItemType<EssericOre>());
        AddMapEntry(new Color(130, 214, 255), CreateMapEntryName());
    }
}
