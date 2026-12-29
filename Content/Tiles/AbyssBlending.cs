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

namespace godlessexpanse.Content.Tiles;

// Lets neighbouring blocks bleed into each other like dirt and stone.
public class AbyssBlending : GlobalTile
{
    internal static readonly Dictionary<int, int> Rank = new();

    public override void PostDraw(int i, int j, int type, SpriteBatch spriteBatch)
    {
        if (!Rank.TryGetValue(type, out int rank))
            return;
        Tile tile = Main.tile[i, j];
        if (tile.IsHalfBlock || tile.Slope != SlopeType.Solid)
            return;

        Vector2 offscreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
        Vector2 origin = new Vector2(i * 16, j * 16) - Main.screenPosition + offscreen;
        Color light = Lighting.GetColor(i, j);

        for (int side = 0; side < 4; side++)
        {
            int x = i + (side == 2 ? -1 : side == 3 ? 1 : 0);
            int y = j + (side == 0 ? -1 : side == 1 ? 1 : 0);
            if (!WorldGen.InWorld(x, y) || !Main.tile[x, y].HasTile)
                continue;
            int other = Main.tile[x, y].TileType;
            // Only one of the pair draws over the other.
            if (!Rank.TryGetValue(other, out int otherRank) || otherRank <= rank)
                continue;

            Main.instance.LoadTiles(other);
            Texture2D texture = TextureAssets.Tile[other].Value;
            for (int step = 0; step < 16; step += 2)
            {
                int reach = 2 + 2 * (Math.Abs(i * 7 + j * 13 + step * 5 + side * 3) % 4);
                Rectangle area = side switch
                {
                    0 => new Rectangle(step, 0, 2, reach),
                    1 => new Rectangle(step, 16 - reach, 2, reach),
                    2 => new Rectangle(0, step, reach, 2),
                    _ => new Rectangle(16 - reach, step, reach, 2)
                };
                // (18, 18) is the centre frame of a tile sheet.
                Rectangle source = new(18 + area.X, 18 + area.Y, area.Width, area.Height);
                spriteBatch.Draw(texture, origin + area.Location.ToVector2(), source, light);
            }
        }
    }
}
