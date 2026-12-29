using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;
using Stats = godlessexpanse.Content.Bosses.DreamAnomaly.DreamAnomalyStats;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // Shifting black squares on the left and right edges of the screen
    [Autoload(Side = ModSide.Client)]
    public class DreamAnomalyDistortion : ModSystem
    {
        private const int Cell = 28;
        private static readonly RasterizerState Clip = new() { CullMode = CullMode.None, ScissorTestEnable = true };

        private float strength;
        private float blackout; // 0 = edges only, 1 = whole screen
        private int tick;

        public override void PostUpdateEverything()
        {
            tick++;
            float target = 0f;
            float blackoutTarget = 0f;
            float rate = 0.08f; // Fade out: gone in under a second

            int index = NPC.FindFirstNPC(ModContent.NPCType<DreamAnomaly>());
            if (index != -1 && !((DreamAnomaly)Main.npc[index].ModNPC).IsDying)
            {
                NPC boss = Main.npc[index];
                DreamAnomaly dream = (DreamAnomaly)boss.ModNPC;
                float ratio = MathHelper.Clamp(boss.life / (float)boss.lifeMax, 0f, 1f);
                float attackSize = dream.IsWallAttack ? 1f : 0.65f;
                target = attackSize * MathHelper.Lerp(1f, Stats.DistortionLowHealthScale, 1f - ratio);
                rate = 0.04f;

                if (dream.IsDraining)
                    blackoutTarget = MathHelper.Clamp((Stats.DesperationHeal - ratio) / (Stats.DesperationHeal - Stats.BlackoutHealth), 0f, 1f);
            }

            strength = MathHelper.Lerp(strength, target, rate);
            blackout = MathHelper.Lerp(blackout, blackoutTarget, 0.1f);
        }

        public override void OnWorldUnload() => strength = blackout = 0f;

        // Inserted first, so the squares cover the world but never the HUD
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            layers.Insert(0, new LegacyGameInterfaceLayer("godlessexpanse: Dream Distortion", () =>
            {
                if (strength > 0.01f || blackout > 0.01f)
                    Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.None));
        }

        private void Draw(SpriteBatch spriteBatch)
        {
            float normalWidth = Main.screenWidth * Stats.DistortionWidth * strength;
            int band = (int)MathHelper.Lerp(normalWidth, Main.screenWidth / 2f + Cell, blackout);
            if (band <= 0)
                return;

            int columns = band / Cell + 1;
            int rows = Main.screenHeight / Cell + 1;
            int step = tick / Stats.DistortionStepTicks;

            for (int side = 0; side < 2; side++)
            {
                for (int x = 0; x < columns; x++)
                {
                    // Solid at the edge, sparse inward, filling in completely during blackout
                    float chance = MathHelper.Lerp((1f - x / (float)columns) * 0.9f, 1f, blackout);
                    for (int y = 0; y < rows; y++)
                    {
                        uint hash = Hash(x, y, side, step);
                        if (hash % 100 >= chance * 100f)
                            continue;

                        int size = Cell + (int)(hash >> 8) % 20;
                        int left = side == 0 ? x * Cell : Main.screenWidth - x * Cell - size;
                        spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(left, y * Cell, size, size), Color.Black);
                    }
                }
            }

            DrawOutlines(spriteBatch, Math.Min(band, Main.screenWidth));
        }

        // Redraws everything important as white outlines, clipped to the distorted area
        private static void DrawOutlines(SpriteBatch spriteBatch, int band)
        {
            GraphicsDevice device = Main.instance.GraphicsDevice;
            Rectangle previous = device.ScissorRectangle;
            int rightStart = Math.Max(Main.screenWidth - band, band);
            spriteBatch.End();

            for (int side = 0; side < 2; side++)
            {
                Rectangle area = side == 0
                    ? new Rectangle(0, 0, band, Main.screenHeight)
                    : new Rectangle(rightStart, 0, Main.screenWidth - rightStart, Main.screenHeight);
                if (area.Width <= 0)
                    continue;

                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
                    DepthStencilState.None, Clip, null, Main.GameViewMatrix.TransformationMatrix);
                device.ScissorRectangle = area;
                DreamOutlines.Draw(spriteBatch);
                spriteBatch.End();
            }

            device.ScissorRectangle = previous;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Matrix.Identity);
        }

        private static uint Hash(int x, int y, int side, int step)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + side * 69069 + step * 1274126177);
                h = (h ^ (h >> 13)) * 1103515245u;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }
    }
}
