using godlessexpanse.Content.Items.Placeables;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace godlessexpanse.Content.Tiles;

// Not flagged as falling, so it has no gravity.
public class SkylacSandTile : ModTile
{
    public override bool CanExplode(int i, int j) => false;

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        MinPick = 250;
        DustType = DustID.IceTorch;
        HitSound = SoundID.Dig;
        RegisterItemDrop(ModContent.ItemType<SkylacSand>());
        AddMapEntry(new Color(30, 90, 190), CreateMapEntryName());
    }
}
