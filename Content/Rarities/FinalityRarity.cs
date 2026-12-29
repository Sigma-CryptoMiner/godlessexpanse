using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace godlessexpanse.Content.Rarities
{
    public class FinalityRarity : ModRarity
    {
        public override Color RarityColor => new Color(249, 217, 57);

        // Core of Finality rarity for it and weapons crafted with it
        public static readonly List<Color> OutlineColors = new List<Color>()
        {
            new Color(249, 217, 57),  // Stars Gold
            new Color(249, 173, 57),  // Desert Amber
            new Color(217, 155, 82),  // Forest Tan
            new Color(249, 121, 57),  // Underworld Orange
            new Color(249, 57, 57),   // Crimson Red
            new Color(249, 57, 115),  // Brimstone Rose
            new Color(249, 57, 217),  // Astral Magenta
            new Color(169, 57, 249),  // Corruption Purple
            new Color(22, 38, 89),    // Abyss Navy
            new Color(57, 105, 249),  // Dungeon Royal Blue
            new Color(57, 185, 249),  // Tundra Ice Blue
            new Color(57, 211, 249),  // Sunken Sea Cyan 
            new Color(57, 249, 249),  // Hallow Cyan
            new Color(57, 249, 191),  // Ocean Seafoam
            new Color(57, 249, 57),   // Jungle Green
            new Color(179, 249, 57),  // Sulphurous Chartreuse
        };

        public static void Draw(Item item, DrawableTooltipLine line)
        {
            DynamicSpriteFont font = FontAssets.MouseText.Value;
            SpriteBatch spriteBatch = Main.spriteBatch;
            string text = line.Text;
            Vector2 basePosition = new Vector2(line.X, line.Y);
            Vector2 baseScale = line.BaseScale;

            float sine = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f / MathHelper.Pi);
            sine = (float)Math.Pow(MathHelper.Lerp(sine, 0f, 0.35f), 5);

            // 1. Draw subtle black outline behind the text so dark colors (like Abyss Navy) stay readable
            for (float f = 0f; f < MathHelper.TwoPi; f += MathHelper.TwoPi * 0.125f)
            {
                Vector2 outlineOffset = new Vector2(2f, 0f).RotatedBy(f);
                ChatManager.DrawColorCodedString(spriteBatch, font, text, basePosition + outlineOffset, Color.Black, line.Rotation, line.Origin, baseScale);
            }

            // 2. Draw each character cycling smoothly through your 15 outline colors in order
            string drawnSoFar = "";
            foreach (char c in text)
            {
                Vector2 charPos = basePosition;
                charPos.X += font.MeasureString(drawnSoFar).X * baseScale.X;

                // Speed & wave offset across letters
                float rate = Main.GlobalTimeWrappedHourly * 3.5f + charPos.X * 0.015f;
                int colorIndex = (int)(rate % OutlineColors.Count);
                if (colorIndex < 0) colorIndex += OutlineColors.Count;

                Color currentColor = OutlineColors[colorIndex];
                Color nextColor = OutlineColors[(colorIndex + 1) % OutlineColors.Count];
                Color usedColor = Color.Lerp(currentColor, nextColor, rate % 1f);

                // Additive pulsing glow matching ExoticRainbow
                int draws = 8;
                for (int i = 0; i < draws; i++)
                {
                    Vector2 glowOffset = (MathHelper.TwoPi * i / draws + Main.GlobalTimeWrappedHourly * 1.7f).ToRotationVector2() * (1.5f + 4f * sine);
                    ChatManager.DrawColorCodedString(spriteBatch, font, c.ToString(), charPos + glowOffset, usedColor * 0.25f, line.Rotation, line.Origin, baseScale);
                }

                // Main crisp colored letter
                ChatManager.DrawColorCodedString(spriteBatch, font, c.ToString(), charPos, usedColor, line.Rotation, line.Origin, baseScale);

                drawnSoFar += c;
            }
        }
    }
}