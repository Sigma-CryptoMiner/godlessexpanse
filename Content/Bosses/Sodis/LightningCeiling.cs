using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis
{
    internal static class Ceiling
    {
        // False when there is no fight, or the fight is already in its ending.
        public static bool TryGet(out float y)
        {
            int index = NPC.FindFirstNPC(ModContent.NPCType<SodisBoss>());
            if (index >= 0 && Main.npc[index].ModNPC is SodisBoss boss && boss.Phase != SodisBoss.Dying && boss.CeilingY != 0f)
            {
                y = boss.CeilingY;
                return true;
            }
            y = 0f;
            return false;
        }
    }

    public class LightningCeilingPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Player.dead || !Ceiling.TryGet(out float y) || Player.position.Y > y + 12)
                return;

            int damage = Main.masterMode ? 540 : Main.expertMode ? 430 : 300;
            Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.godlessexpanse.Status.CeilingDeath", Player.name)), damage, 0);
            Player.AddBuff(BuffID.Electrified, 90);
            Player.velocity.Y = Math.Max(Player.velocity.Y, 12f); // thrown back down
        }
    }

    // The desperation ring with its two portals, and the death flash.
    public class SodisEffects : ModSystem
    {
        private static SodisBoss Boss()
        {
            int i = NPC.FindFirstNPC(ModContent.NPCType<SodisBoss>());
            return i >= 0 ? Main.npc[i].ModNPC as SodisBoss : null;
        }

        private static void Box(SpriteBatch batch, float x, float y, float w, float h, Color c) =>
            batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x, (int)y, (int)w, (int)h), new Rectangle(0, 0, 1, 1), c);

        public override void PostDrawTiles()
        {
            SodisBoss boss = Boss();
            if (boss == null || boss.Phase != SodisBoss.Desperation) return;
            SpriteBatch batch = Main.spriteBatch;
            batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
                RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Vector2 center = boss.NPC.Center - Main.screenPosition;
            float open = Math.Min(1f, boss.Timer / 90f);
            for (int i = 0; i < 180; i++)
            {
                Vector2 at = center + (i * MathHelper.TwoPi / 180).ToRotationVector2() * SodisBoss.RingRadius;
                Box(batch, at.X - 3, at.Y - 3, 6, 6, new Color(190, 140, 255) * open);
            }
            for (int i = 0; i < 2; i++)
            {
                Vector2 at = center + boss.PortalAngle(i).ToRotationVector2() * SodisBoss.RingRadius;
                for (int y = -60; y <= 60; y += 2) // rhombus
                {
                    float half = (1f - Math.Abs(y) / 60f) * 36f * open;
                    Box(batch, at.X - half - 3, at.Y + y, half * 2 + 6, 2, new Color(190, 120, 255));
                    Box(batch, at.X - half, at.Y + y, half * 2, 2, Color.Black);
                }
            }
            batch.End();
        }

        public override void PostDrawInterface(SpriteBatch batch)
        {
            SodisBoss boss = Boss();
            if (boss == null || boss.Phase != SodisBoss.Dying || boss.Timer < SodisBoss.BoomTime) return;

            // One smooth sweep through white and the four essence colours, then a fade. No strobing.
            Color[] colors = { Color.White, new(40, 140, 240), new(200, 20, 50), new(60, 220, 40), new(135, 50, 230) };
            float t = (boss.Timer - SodisBoss.BoomTime) / (float)(SodisBoss.SplitTime - SodisBoss.BoomTime);
            float at = MathHelper.Clamp(t * 4f, 0f, 3.999f);
            Color color = Color.Lerp(colors[(int)at], colors[(int)at + 1], at % 1f);
            Box(batch, -50, -50, Main.screenWidth * 2, Main.screenHeight * 2, color * (0.85f * MathHelper.Clamp((1f - t) * 2f, 0f, 1f)));
        }
    }

    public class LightningCeilingDraw : ModSystem
    {
        public override void PostDrawTiles()
        {
            if (!Ceiling.TryGet(out float y)) return;
            float screenY = y - Main.screenPosition.Y;
            if (screenY < -200 || screenY > Main.screenHeight + 200) return;

            SpriteBatch batch = Main.spriteBatch;
            batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
                RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            int seed = (int)(Main.GameUpdateCount / 4); // the bolts reshape 15 times a second
            Bolt(batch, screenY, seed, 36f, new Color(120, 90, 255) * 0.7f, 10f);
            Bolt(batch, screenY, seed, 36f, Color.White, 3f);
            Bolt(batch, screenY, seed + 977, 56f, new Color(100, 200, 255), 3f);

            batch.End();
        }

        private static void Bolt(SpriteBatch batch, float y, int seed, float jag, Color color, float thickness)
        {
            const int step = 32;
            // Anchored to world coordinates so the shape doesn't slide with the camera.
            int first = (int)(Main.screenPosition.X / step) - 2;
            int last = first + Main.screenWidth / step + 4;
            for (int i = first; i < last; i++)
            {
                Vector2 a = new(i * step - Main.screenPosition.X, y + Offset(i, seed, jag));
                Vector2 b = new((i + 1) * step - Main.screenPosition.X, y + Offset(i + 1, seed, jag));
                Vector2 line = b - a;
                batch.Draw(TextureAssets.MagicPixel.Value, a, new Rectangle(0, 0, 1, 1), color, line.ToRotation(),
                    new Vector2(0, 0.5f), new Vector2(line.Length(), thickness), SpriteEffects.None, 0f);
            }
        }

        private static float Offset(int i, int seed, float jag)
        {
            int h = unchecked(i * 73856093 ^ seed * 19349663);
            return ((h >> 8 & 255) / 255f - 0.5f) * jag;
        }
    }
}
