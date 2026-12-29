using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Tiles;
using System;
using System.Collections.Generic;
using godlessexpanse.Content.Bosses.Noxus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Common.Systems;

public class ExpansionSystem : ModSystem
{
    public static bool WyrmDowned;
    private bool shadowspecPlaced;

    public override void PostSetupContent()
    {
        AbyssBlending.Rank.Clear();
        int[] order =
        {
            ModContent.TileType<SkylacStoneTile>(), ModContent.TileType<StratostoneTile>(),
            ModContent.TileType<EssericOreTile>(), ModContent.TileType<StiriaticOreTile>(),
            ModContent.TileType<SkylacSandTile>()
        };
        for (int i = 0; i < order.Length; i++)
        {
            AbyssBlending.Rank[order[i]] = i;
            foreach (int other in order)
                Main.tileMerge[order[i]][other] = true;
        }

        int shadow = ModContent.TileType<ShadowspecOreTile>();
        if (ModLoader.GetMod("CalamityMod").TryFind("BrimstoneSlag", out ModTile slag))
            Main.tileMerge[shadow][slag.Type] = Main.tileMerge[slag.Type][shadow] = true;
    }

    public override void ClearWorld() => WyrmDowned = shadowspecPlaced = false;

    public override void SaveWorldData(TagCompound tag)
    {
        tag["WyrmDowned"] = WyrmDowned;
        tag["ShadowspecInCrags"] = shadowspecPlaced;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        WyrmDowned = tag.GetBool("WyrmDowned");
        shadowspecPlaced = tag.GetBool("ShadowspecInCrags");
    }

    // Adds 5 Shadowspec Ore to Calamity's bar recipe.
    public override void PostAddRecipes()
    {
        int bar = ModLoader.GetMod("CalamityMod").Find<ModItem>("ShadowspecBar").Type;
        for (int i = 0; i < Recipe.numRecipes; i++)
            if (Main.recipe[i].createItem.type == bar)
                Main.recipe[i].AddIngredient(ModContent.ItemType<ShadowspecOre>(), 5);
    }

    public override void PostUpdateWorld()
    {
        if (shadowspecPlaced || Main.GameUpdateCount % 120 != 0)
            return;

        Mod calamity = ModLoader.GetMod("CalamityMod");
        if (calamity.Call("GetBossDowned", "supremecalamitas") is true && calamity.Call("GetBossDowned", "exomechs") is true)
            PlaceShadowspec(calamity);
    }

    // Veins form only inside Brimstone Slag, so only in the Brimstone Crags.
    private void PlaceShadowspec(Mod calamity)
    {
        shadowspecPlaced = true;
        if (!calamity.TryFind("BrimstoneSlag", out ModTile slag))
            return;

        List<Point> spots = new();
        for (int x = 50; x < Main.maxTilesX - 50; x++)
            for (int y = Main.maxTilesY - 250; y < Main.maxTilesY - 20; y++)
                if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == slag.Type)
                    spots.Add(new Point(x, y));
        if (spots.Count == 0)
            return;

        int ore = ModContent.TileType<ShadowspecOreTile>();
        // About one vein for every 150 blocks of slag.
        for (int vein = 0; vein < spots.Count / 150 + 1; vein++)
        {
            Point c = spots[WorldGen.genRand.Next(spots.Count)];
            for (int x = -3; x <= 3; x++)
                for (int y = -3; y <= 3; y++)
                {
                    Tile tile = Main.tile[c.X + x, c.Y + y];
                    if (x * x + y * y <= 7 && tile.HasTile && tile.TileType == slag.Type)
                        tile.TileType = (ushort)ore;
                }
            WorldGen.RangeFrame(c.X - 4, c.Y - 4, c.X + 4, c.Y + 4);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, c.X - 4, c.Y - 4, 9, 9);
        }

        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral("Shadowspec ore has formed in the underworld."),
            new Color(210, 80, 200));
    }
}
