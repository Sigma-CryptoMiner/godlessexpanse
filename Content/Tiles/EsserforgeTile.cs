using godlessexpanse.Content.Items.Placeables;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace godlessexpanse.Content.Tiles;

public class EsserforgeTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
        TileObjectData.newTile.Width = 6;
        TileObjectData.newTile.Height = 5;
        TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
            Terraria.Enums.AnchorType.SolidTile | Terraria.Enums.AnchorType.SolidWithTop, 6, 0);
        TileObjectData.newTile.Origin = new Point16(2, 4);
        TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
        TileObjectData.newTile.DrawYOffset = 2; // settles it into the ground
        TileObjectData.addTile(Type);

        // Works as the Draedon's Forge used up to make it.
        int forge = ModLoader.GetMod("CalamityMod").Find<ModTile>("DraedonsForge").Type;
        AdjTiles = new int[] { forge, TileID.LunarCraftingStation };
        RegisterItemDrop(ModContent.ItemType<Esserforge>());
        AddMapEntry(new Color(60, 110, 160), CreateMapEntryName());
    }
}
