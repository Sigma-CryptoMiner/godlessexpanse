using godlessexpanse.Content.Tiles;
using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.Biomes.SkyAbyss;

public class SkyAbyssSystem : ModSystem
{
    public static bool Generated;
    public static int TileCount;

    public override void ClearWorld() => Generated = false;
    public override void SaveWorldData(TagCompound tag) => tag["SkyAbyss"] = Generated;
    public override void LoadWorldData(TagCompound tag) => Generated = tag.GetBool("SkyAbyss");
    public override void NetSend(BinaryWriter writer) => writer.Write(Generated);
    public override void NetReceive(BinaryReader reader) => Generated = reader.ReadBoolean();

    public override void TileCountsAvailable(ReadOnlySpan<int> counts) =>
        TileCount = counts[ModContent.TileType<SkylacStoneTile>()] + counts[ModContent.TileType<EssericOreTile>()] +
            counts[ModContent.TileType<SkylacSandTile>()] +
            counts[ModContent.TileType<StratostoneTile>()] + counts[ModContent.TileType<StiriaticOreTile>()];

    // Finds which edge holds Calamity's sulphurous sand, falling back to the dungeon side.
    private static bool SeaOnLeft()
    {
        if (ModLoader.GetMod("CalamityMod").TryFind("SulphurousSand", out ModTile sand))
        {
            int left = 0, right = 0;
            for (int x = 40; x < 500; x++)
                for (int y = 100; y < Main.worldSurface + 200; y++)
                {
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == sand.Type)
                        left++;
                    int mirror = Main.maxTilesX - x;
                    if (Main.tile[mirror, y].HasTile && Main.tile[mirror, y].TileType == sand.Type)
                        right++;
                }
            if (left != right)
                return left > right;
        }
        return Main.dungeonX < Main.maxTilesX / 2;
    }

    public static void Generate()
    {
        if (Generated || Main.netMode == NetmodeID.MultiplayerClient)
            return;
        Generated = true;

        bool left = SeaOnLeft();
        // Distance from the world edge, top height, size.
        (int edge, int y, IslandKind kind)[] layout =
        {
            (80, 100, IslandKind.Medium), (150, 165, IslandKind.Medium), (230, 95, IslandKind.Medium),
            (440, 100, IslandKind.Medium), (530, 160, IslandKind.Medium),
            (300, 72, IslandKind.Small), (425, 180, IslandKind.Small), (80, 175, IslandKind.Small),
            (150, 90, IslandKind.Small), (230, 180, IslandKind.Small), (390, 72, IslandKind.Small),
            (530, 80, IslandKind.Small), (610, 125, IslandKind.Small),
            (340, 135, IslandKind.Big)
        };
        foreach (var (edge, y, kind) in layout)
            Island(left ? edge : Main.maxTilesX - edge, y, kind);

        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.WorldData);
        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral("An abyss opens in the sky above the sulphurous sea..."),
            new Color(160, 90, 230));
    }

    private enum IslandKind { Small, Medium, Big }

    // Outline traced from the reference island: (x, height) pairs in tiles.
    private static readonly Vector2[] TopShape =
    {
        new(-25, 4), new(-22, 2), new(-18, 0), new(-13, -2), new(-8, -2), new(-7, -1), new(-3, -1), new(-2, 0),
        new(7, 0), new(9, -1), new(13, -2), new(17, -2), new(19, -1), new(20, 0), new(23, 0), new(25, 2)
    };
    private static readonly Vector2[] SandShape =
    {
        new(-25, 5), new(-15, 4), new(-10, 5), new(0, 7), new(7, 5), new(10, 4), new(14, 6), new(18, 3), new(25, 3)
    };
    private static readonly Vector2[] BottomShape =
    {
        new(-25, 8), new(-22, 10), new(-20, 14), new(-17, 16), new(-13, 19), new(-8, 21), new(-5, 23),
        new(0, 23), new(5, 22), new(9, 19), new(13, 16), new(17, 13), new(20, 9), new(23, 6), new(25, 4)
    };

    private static float Sample(Vector2[] shape, float x)
    {
        for (int i = 1; i < shape.Length; i++)
            if (x <= shape[i].X)
                return MathHelper.Lerp(shape[i - 1].Y, shape[i].Y,
                    MathHelper.Clamp((x - shape[i - 1].X) / (shape[i].X - shape[i - 1].X), 0f, 1f));
        return shape[^1].Y;
    }

    // Only fills empty space, so existing builds are never overwritten.
    private static void Island(int cx, int cy, IslandKind kind)
    {
        float scale = kind == IslandKind.Small ? 0.5f : kind == IslandKind.Big ? 2f : 1f;
        int radius = (int)(25 * scale);
        int jag = 0;
        for (int x = -radius; x <= radius; x++)
        {
            float u = x / scale;
            int top = (int)MathF.Round(Sample(TopShape, u) * scale);
            if (x % 3 == 0)
                jag = WorldGen.genRand.Next(-1, 2);
            int sand = (int)(Sample(SandShape, u) * scale) + jag;
            int bottom = (int)(Sample(BottomShape, u) * scale) + jag;
            for (int y = top; y <= bottom; y++)
                Place(cx + x, cy + y, y < sand
                    ? ModContent.TileType<SkylacSandTile>()
                    : ModContent.TileType<SkylacStoneTile>(), false);
        }

        int depth = (int)(23 * scale);
        int ore = ModContent.TileType<EssericOreTile>();

        // Stratostone chunks hug the underside.
        for (int i = 0; i < (int)(12 * scale); i++)
        {
            int x = WorldGen.genRand.Next(-radius * 3 / 4, radius * 3 / 4);
            int y = (int)(Sample(BottomShape, x / scale) * scale) - WorldGen.genRand.Next(0, 4);
            Blob(cx + x, cy + y, WorldGen.genRand.Next(2, 5), ModContent.TileType<StratostoneTile>());
        }

        if (kind == IslandKind.Medium)
        {
            for (int i = 0; i < 7; i++)
                Blob(cx + WorldGen.genRand.Next(-9, 10), cy + WorldGen.genRand.Next(11, 16), 3, ore);
        }
        else if (kind == IslandKind.Big)
        {
            // Pillar of Esseric Ore down the middle.
            for (int y = 10; y < depth - 6; y++)
                for (int x = -6; x <= 6; x++)
                    if (Math.Abs(x) < 6 || WorldGen.genRand.NextBool())
                        Place(cx + x, cy + y, ore, true);

            for (int i = 0; i < 10; i++)
                Blob(cx + WorldGen.genRand.Next(-22, 23), cy + WorldGen.genRand.Next(depth / 2 - 6, depth / 2 + 7),
                    WorldGen.genRand.Next(2, 4), ModContent.TileType<StiriaticOreTile>());
        }

        int top2 = cy - (int)(2 * scale) - 3;
        WorldGen.RangeFrame(cx - radius - 2, top2, cx + radius + 2, cy + depth + 4);
        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendTileSquare(-1, cx - radius - 2, top2, radius * 2 + 5, depth + 10);
    }

    // Round patch that only replaces blocks already in the island.
    private static void Blob(int cx, int cy, int size, int type)
    {
        for (int x = -size; x <= size; x++)
            for (int y = -size; y <= size; y++)
                if (x * x + y * y <= size * size + WorldGen.genRand.Next(3))
                    Place(cx + x, cy + y, type, true);
    }

    private static void Place(int x, int y, int type, bool overStone)
    {
        if (!WorldGen.InWorld(x, y, 10))
            return;
        Tile tile = Main.tile[x, y];
        bool allowed = overStone
            ? tile.HasTile && (tile.TileType == ModContent.TileType<SkylacStoneTile>() ||
                tile.TileType == ModContent.TileType<EssericOreTile>())
            : !tile.HasTile && tile.WallType == WallID.None;
        if (!allowed)
            return;
        tile.HasTile = true;
        tile.TileType = (ushort)type;
    }
}

public class SkyAbyssBiome : ModBiome
{
    public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
    public override bool IsBiomeActive(Player player) =>
        SkyAbyssSystem.TileCount > 120 && player.Center.Y / 16f < Main.worldSurface * 0.8f;
}
