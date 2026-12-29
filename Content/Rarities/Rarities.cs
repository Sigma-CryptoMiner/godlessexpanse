using godlessexpanse.Content.Items.Materials;
using godlessexpanse.Content.Items.Placeables;
using godlessexpanse.Content.Items.Tools;
using System;
using System.Collections.Generic;
using godlessexpanse.Content.Bosses.Noxus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace godlessexpanse.Content.Rarities;

public class NoxPurple : ModRarity
{
    public override Color RarityColor => new(126, 56, 180);
}

public class EssericRarity : ModRarity
{
    public override Color RarityColor => new(48, 84, 190);
}

public class WyrmRarity : ModRarity
{
    public override Color RarityColor =>
        Color.Lerp(new Color(190, 240, 255), new Color(255, 245, 200), 0.5f + 0.5f * MathF.Sin(Main.GlobalTimeWrappedHourly * 3f));
}

public class StiriaticRarity : ModRarity
{
    public override Color RarityColor => new(200, 92, 20);
}

public class BloodredRarity : ModRarity
{
    public override Color RarityColor => new(210, 25, 55);
}

public class AcidatedRarity : ModRarity
{
    public override Color RarityColor => new(70, 225, 45);
}

public class NocticRarity : ModRarity
{
    public override Color RarityColor => new(145, 60, 240);
}

public class WaterfreezeRarity : ModRarity
{
    public override Color RarityColor => new(45, 145, 245);
}

public class NatrisodicGray : ModRarity
{
    public override Color RarityColor => new(165, 165, 175);
}

// Assigns the rarities and animates item names in tooltips.
public class RarityEffects : GlobalItem
{
    public override void SetDefaults(Item item)
    {
        switch (item.ModItem)
        {
            case EntropyCrystal:
                item.rare = ModContent.RarityType<NoxPurple>();
                break;
            case Esserforge or EssericOre or EssericBar or AbysscentPickaxe or SkylacStone or SkylacSand or Stratostone:
                item.rare = ModContent.RarityType<EssericRarity>();
                break;
            case BloodredReactiveCore:
                item.rare = ModContent.RarityType<BloodredRarity>();
                break;
            case AcidatedReactiveCore:
                item.rare = ModContent.RarityType<AcidatedRarity>();
                break;
            case NocticReactiveCore:
                item.rare = ModContent.RarityType<NocticRarity>();
                break;
            case WaterfreezeReactiveCore:
                item.rare = ModContent.RarityType<WaterfreezeRarity>();
                break;
            case NatrisodicCluster or NatrisodicBar or NatrisodicPlating or NatrisodicLaserDestroyer:
                item.rare = ModContent.RarityType<NatrisodicGray>();
                break;
            case Pyrethalon or WyrmTooth:
                item.rare = ModContent.RarityType<WyrmRarity>();
                break;
            case StiriaticOre or StiriaticBar or StiriaticStriker:
                item.rare = ModContent.RarityType<StiriaticRarity>();
                break;
        }
    }

    private static void Box(float x, float y, float width, float height, Color color) =>
        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(x, y), new Rectangle(0, 0, 1, 1), color,
            0f, Vector2.Zero, new Vector2(width, height), SpriteEffects.None, 0f);

    private static void Circle(Vector2 centre, float radius, Color color)
    {
        Texture2D blob = ModContent.Request<Texture2D>("godlessexpanse/Content/Rarities/Blob").Value;
        Main.spriteBatch.Draw(blob, centre, null, color, 0f, blob.Size() / 2f, radius * 2f / blob.Width,
            SpriteEffects.None, 0f);
    }

    private static void Line(Vector2 from, Vector2 to, float thickness, Color color)
    {
        Vector2 gap = to - from;
        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, from, new Rectangle(0, 0, 1, 1), color,
            gap.ToRotation(), new Vector2(0f, 0.5f), new Vector2(gap.Length(), thickness), SpriteEffects.None, 0f);
    }

    private static void Text(DrawableTooltipLine line, Vector2 position, Color color) =>
        ChatManager.DrawColorCodedString(Main.spriteBatch, line.Font, line.Text, position, color, 0f,
            Vector2.Zero, line.BaseScale);

    private static void Outline(DrawableTooltipLine line, Vector2 position, float distance, Color color)
    {
        for (int i = 0; i < 12; i++)
            Text(line, position + (MathHelper.TwoPi * i / 12f).ToRotationVector2() * distance, color);
    }

    // Draws a name one letter at a time so each letter can have its own colour.
    private static void Letters(DrawableTooltipLine line, Vector2 position, Func<int, float, Color> colour)
    {
        float x = 0f;
        for (int i = 0; i < line.Text.Length; i++)
        {
            ChatManager.DrawColorCodedString(Main.spriteBatch, line.Font, line.Text[i].ToString(), position + new Vector2(x, 0f),
                colour(i, x), 0f, Vector2.Zero, line.BaseScale);
            x = line.Font.MeasureString(line.Text[..(i + 1)]).X * line.BaseScale.X;
        }
    }

    // Black letters in a coloured outline, with a gradient of that colour flowing through them.
    private static void DrawReactive(DrawableTooltipLine line, Vector2 position, Vector2 size, float time, Color colour)
    {
        Outline(line, position, 2f, colour);
        Letters(line, position, (i, x) =>
        {
            float wave = 0.5f + 0.5f * MathF.Sin((x / MathF.Max(size.X, 1f) - time * 0.7f) * MathHelper.TwoPi);
            return Color.Lerp(Color.Black, colour, wave * wave);
        });
    }

    // Gray, until every few seconds a flash of the four essence colours lights up part of the name.
    private static void DrawNatrisodic(DrawableTooltipLine line, Vector2 position, float time)
    {
        Color[] essences = { new(210, 25, 55), new(70, 225, 45), new(145, 60, 240), new(45, 145, 245) };
        const float Period = 3.5f, Flash = 0.9f;
        float since = time % Period;
        int burst = (int)(time / Period);
        Outline(line, position, 2f, new Color(35, 35, 42));
        Letters(line, position, (i, x) =>
        {
            Color gray = new(170, 170, 180);
            // A different third of the letters lights up each time.
            if (since > Flash || (i * 7 + burst * 5) % 3 != 0) return gray;
            return Color.Lerp(gray, essences[(i + burst) % 4], MathF.Sin(since / Flash * MathHelper.Pi));
        });
    }

    private static float Spread(int i, float step) => i * step % 1f;

    public override bool PreDrawTooltipLine(Item item, DrawableTooltipLine line, ref int yOffset)
    {
        if (line.Mod != "Terraria" || line.Name != "ItemName")
            return true;

        Vector2 position = new(line.X, line.Y);
        Vector2 size = line.Font.MeasureString(line.Text) * line.BaseScale;
        float time = Main.GlobalTimeWrappedHourly;

        if (item.rare == ModContent.RarityType<NoxPurple>())
            DrawNox(line, position, size, time);
        else if (item.rare == ModContent.RarityType<EssericRarity>())
            DrawEsseric(line, position, size, time);
        else if (item.rare == ModContent.RarityType<WyrmRarity>())
            DrawWyrm(line, position, size, time);
        else if (item.rare == ModContent.RarityType<StiriaticRarity>())
            DrawStiriatic(line, position, size, time);
        else if (item.rare == ModContent.RarityType<BloodredRarity>() || item.rare == ModContent.RarityType<AcidatedRarity>() ||
                 item.rare == ModContent.RarityType<NocticRarity>() || item.rare == ModContent.RarityType<WaterfreezeRarity>())
            DrawReactive(line, position, size, time, RarityLoader.GetRarity(item.rare).RarityColor);
        else if (item.rare == ModContent.RarityType<NatrisodicGray>())
            DrawNatrisodic(line, position, time);
        else
            return true;
        return false;
    }

    // Every bright outline is drawn before any dark fill, so blobs and letters melt into one shape.
    private static void DrawNox(DrawableTooltipLine line, Vector2 position, Vector2 size, float time)
    {
        Color edge = new(196, 96, 255), fill = new(34, 8, 62);
        float baseline = position.Y + size.Y * 0.62f;
        List<(Vector2 centre, float radius)> blobs = new();
        for (int i = 0; i < 6; i++)
        {
            float fall = (time * 0.4f + i * 0.41f) % 1f;
            float x = position.X + 8f + Spread(i, 0.618f) * (size.X - 16f);
            float radius = MathHelper.Lerp(7f, 3f, fall);
            float drop = baseline + fall * fall * 34f;
            blobs.Add((new Vector2(x, baseline), 5f));
            blobs.Add((new Vector2(x, drop), radius));
            // The stretching neck thins out, then snaps.
            for (int k = 1; k < 6 && fall < 0.75f; k++)
                blobs.Add((new Vector2(x, MathHelper.Lerp(baseline, drop, k / 6f)), radius * 0.7f * (1f - fall)));
        }

        foreach (var (centre, radius) in blobs)
            Circle(centre, radius + 2.5f, edge);
        Outline(line, position, 2.5f, edge);
        foreach (var (centre, radius) in blobs)
            Circle(centre, radius, fill);
        Text(line, position, fill);

        // Swirling texture inside the letters and drops.
        for (int i = 0; i < 26; i++)
        {
            float x = position.X + Spread(i, 0.618f) * size.X + MathF.Sin(time * 2f + i) * 3f;
            float y = position.Y + 6f + Spread(i, 0.381f) * size.Y * 0.45f + MathF.Cos(time * 3f + i) * 2f;
            Box(x, y, 2f, 2f, new Color(122, 50, 180) * 0.9f);
        }
        foreach (var (centre, radius) in blobs)
            if (radius > 3f)
                Box(centre.X - 2f, centre.Y - 2f, 2f, 2f, new Color(150, 70, 210));
    }

    private static void DrawEsseric(DrawableTooltipLine line, Vector2 position, Vector2 size, float time)
    {
        float beat = 0.5f + 0.5f * MathF.Sin(time * 3f);
        Outline(line, position, 3f + beat * 3f, new Color(30, 130, 255, 0) * (0.12f + beat * 0.2f));
        Outline(line, position, 2f, new Color(6, 12, 44));
        Text(line, position, new Color(40, 78, 196));

        for (int i = 0; i < 24; i++)
        {
            float pulse = MathF.Pow(MathF.Max(0f, MathF.Sin(time * 3.5f + i * 1.9f)), 2f);
            Vector2 spot = new(position.X + Spread(i, 0.618f) * size.X, position.Y + 3f + Spread(i, 0.381f) * size.Y * 0.65f);
            Circle(spot, 7f * pulse, new Color(40, 140, 255, 0) * (0.45f * pulse));
            Circle(spot, 1.5f + 2f * pulse, new Color(170, 235, 255) * pulse);
        }
    }

    private static void DrawWyrm(DrawableTooltipLine line, Vector2 position, Vector2 size, float time)
    {
        Outline(line, position, 3f + MathF.Sin(time * 4f), new Color(120, 170, 200, 0) * 0.25f);
        Outline(line, position, 2f, Color.Black);
        Text(line, position, ModContent.GetInstance<WyrmRarity>().RarityColor);

        for (int i = 0; i < 12; i++)
        {
            float twinkle = MathF.Pow(MathF.Max(0f, MathF.Sin(time * 4f + i * 2.3f)), 3f);
            float x = position.X + Spread(i, 0.618f) * size.X;
            float y = position.Y + Spread(i, 0.381f) * size.Y * 0.8f;
            float reach = 6f * twinkle;
            Color star = new Color(255, 250, 225, 0) * twinkle;
            Box(x - reach, y, reach * 2f + 1f, 1f, star);
            Box(x, y - reach, 1f, reach * 2f + 1f, star);
        }
    }

    private static void DrawStiriatic(DrawableTooltipLine line, Vector2 position, Vector2 size, float time)
    {
        // Smoke goes first so the name stays readable.
        for (int i = 0; i < 16; i++)
        {
            float rise = (time * 0.45f + i * 0.23f) % 1f;
            float x = position.X + Spread(i, 0.618f) * size.X + MathF.Sin(time * 1.5f + i) * 8f * rise;
            Vector2 puff = new(x, position.Y + 8f - rise * 36f);
            Color smoke = new Color(170, 160, 160) * (0.6f * (1f - rise));
            Circle(puff, 4f + rise * 7f, smoke);
            Circle(puff + new Vector2(5f, 2f), 3f + rise * 4f, smoke * 0.7f);
        }

        Outline(line, position, 2f, new Color(60, 14, 0));
        Text(line, position, new Color(206, 90, 14));

            }
        }
