using godlessexpanse.Content.Tiles;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.Bosses.Sodis
{
    public static class SodisUtil
    {
        public const string Path = "godlessexpanse/Content/Bosses/Sodis/";

        // Numbers passed in are what the player should see in Normal mode, before defense.
        public static int Damage(int normal)
        {
            float shown = normal * (Main.masterMode ? 1.8f : Main.expertMode ? 1.45f : 1f);
            return (int)(shown / (Main.masterMode ? 6f : Main.expertMode ? 4f : 2f));
        }

        public static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public static int Shoot<T>(NPC source, Vector2 pos, Vector2 vel, int damage, float ai0 = 0, float ai1 = 0) where T : ModProjectile
        {
            if (!Server) return -1;
            return Projectile.NewProjectile(source.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), Damage(damage), 4f, Main.myPlayer, ai0, ai1);
        }
    }

    public class SodisWorld : ModSystem
    {
        public static bool downedSodis, slagGenerated, clusterGenerated, clusterMissing;
        private static int scanColumn;
        private static bool scanFound;

        public override void ClearWorld()
        {
            downedSodis = slagGenerated = clusterGenerated = clusterMissing = scanFound = false;
            scanColumn = 0;
        }

        // Looks through a few columns each tick, so a full pass takes seconds without any stutter.
        private static void ScanForCluster()
        {
            int type = ModContent.TileType<NatrisodicClusterTile>();
            for (int n = 0; n < 40 && scanColumn < Main.maxTilesX; n++, scanColumn++)
                for (int y = 0; y < Main.maxTilesY && !scanFound; y++)
                    scanFound = Main.tile[scanColumn, y].HasTile && Main.tile[scanColumn, y].TileType == type;

            if (scanColumn < Main.maxTilesX && !scanFound) return;
            if (clusterMissing == scanFound)
            {
                clusterMissing = !scanFound;
                if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
            }
            scanColumn = 0;
            scanFound = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["downedSodis"] = downedSodis;
            tag["slagGenerated"] = slagGenerated;
            tag["clusterGenerated"] = clusterGenerated;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedSodis = tag.GetBool("downedSodis");
            slagGenerated = tag.GetBool("slagGenerated");
            clusterGenerated = tag.GetBool("clusterGenerated");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(downedSodis);
            writer.Write(clusterMissing);
        }
        public override void NetReceive(BinaryReader reader)
        {
            downedSodis = reader.ReadBoolean();
            clusterMissing = reader.ReadBoolean();
        }

        public override void PostUpdateWorld()
        {
            if (clusterGenerated) ScanForCluster();
            if (Main.GameUpdateCount % 60 != 0) return;

            if (!slagGenerated && ModLoader.TryGetMod("CalamityMod", out Mod cal) && cal.Call("GetBossDowned", "providence") is true)
            {
                slagGenerated = true;
                Generate(ModContent.TileType<CosmiliteSlagTile>(), "Slag", new Color(190, 140, 255));
            }
            if (!clusterGenerated && downedSodis)
            {
                clusterGenerated = true;
                scanColumn = 0;
                scanFound = false;
                Generate(ModContent.TileType<NatrisodicClusterTile>(), "Cluster", new Color(220, 220, 235));
            }
        }

        private static void Generate(int type, string key, Color color)
        {
            // Both ocean edges are excluded, so nothing can ever sit above the Sulphurous Sea, whichever side it is on.
            // Calamity's sea is its biome width (maxTilesX / 16.8 on large worlds) plus a beach of up to 190 tiles.
            int margin = (int)(Main.maxTilesX / 11f) + 260;
            int top = 70;
            int bottom = System.Math.Max(top + 60, (int)(Main.worldSurface * 0.38));
            int wanted = Main.maxTilesX / 525; // 8 small, 12 medium, 16 large
            int placed = 0;

            for (int attempt = 0; attempt < 5000 && placed < wanted; attempt++)
            {
                int radius = WorldGen.genRand.Next(6, 11);
                int outer = radius + 4; // ore core plus the Exodium shell
                int x = WorldGen.genRand.Next(margin + outer, Main.maxTilesX - margin - outer);
                int y = WorldGen.genRand.Next(top + outer, bottom);
                if (!IsEmpty(x, y, outer + 5)) continue;

                // A ring of Exodium around the core, like Calamity's Luminite planetoids.
                if (ModContent.TryFind("CalamityMod/ExodiumOre", out ModTile exodium))
                    Blob(x, y, radius + 3, exodium.Type);
                Blob(x, y, radius, type);

                WorldGen.RangeFrame(x - outer - 2, y - outer - 2, x + outer + 2, y + outer + 2);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x - outer - 2, y - outer - 2, outer * 2 + 5);
                placed++;
            }

            var text = NetworkText.FromKey("Mods.godlessexpanse.Status." + key);
            if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(text, color);
            else Main.NewText(text.ToString(), color);
        }

        private static void Blob(int x, int y, int radius, int type)
        {
            for (int i = -radius - 1; i <= radius + 1; i++)
                for (int j = -radius - 1; j <= radius + 1; j++)
                    if (i * i + j * j * 1.4f <= radius * radius + WorldGen.genRand.Next(-8, 9))
                    {
                        Tile tile = Main.tile[x + i, y + j];
                        tile.HasTile = true;
                        tile.TileType = (ushort)type;
                    }
        }

        // Never overwrite sky islands or player builds.
        private static bool IsEmpty(int x, int y, int r)
        {
            for (int i = x - r; i <= x + r; i++)
                for (int j = y - r; j <= y + r; j++)
                {
                    if (!WorldGen.InWorld(i, j, 10)) return false;
                    Tile t = Main.tile[i, j];
                    if (t.HasTile || t.WallType != 0 || t.LiquidAmount > 0) return false;
                }
            return true;
        }
    }
}
