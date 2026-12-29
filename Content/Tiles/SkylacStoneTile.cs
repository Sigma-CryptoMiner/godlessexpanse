using godlessexpanse.Content.Items.Placeables;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace godlessexpanse.Content.Tiles;

[LegacyName("SkyAbyssStoneTile")]
public class SkylacStoneTile : ModTile
{
    public override bool CanExplode(int i, int j) => false;

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        MinPick = 250;
        DustType = DustID.PurpleTorch;
        HitSound = SoundID.Tink;
        RegisterItemDrop(ModContent.ItemType<SkylacStone>());
        AddMapEntry(new Color(40, 42, 62), CreateMapEntryName());
    }
}
