using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace godlessexpanse.Content.Biomes.SkyAbyss;

public class SkyAbyssMusic : ModSceneEffect
{
    private const string Track = "Content/Music/SkyAbyss";

    // Environment outranks the vanilla space theme.
    public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

    // Plays a vanilla ocean theme until you add your own SkyAbyss.ogg.
    public override int Music => MusicLoader.MusicExists(Mod, Track)
        ? MusicLoader.GetMusicSlot(Mod, Track)
        : MusicID.Ocean;

    public override bool IsSceneEffectActive(Player player) => player.InModBiome<SkyAbyssBiome>();
}

public class UnderwaterOverlay : ModSystem
{
    private const int MaxBubbles = 60;

    private struct Bubble
    {
        public Vector2 Position;
        public float Speed, Scale, Phase;
    }

    private readonly List<Bubble> bubbles = new();
    private float strength, time;

    public override void OnWorldUnload()
    {
        strength = 0f;
        bubbles.Clear();
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.gameMenu || Main.gamePaused)
            return;

        bool inside = Main.LocalPlayer.InModBiome<SkyAbyssBiome>();
        strength = MathHelper.Clamp(strength + (inside ? 0.015f : -0.015f), 0f, 1f);
        time += 1f / 60f;

        if (inside && bubbles.Count < MaxBubbles && Main.rand.NextBool(6))
        {
            bubbles.Add(new Bubble
            {
                Position = new Vector2(Main.rand.NextFloat(Main.screenWidth), Main.screenHeight + 20f),
                Speed = Main.rand.NextFloat(1f, 3f),
                Scale = Main.rand.NextFloat(0.5f, 1.8f),
                Phase = Main.rand.NextFloat(MathHelper.TwoPi)
            });
        }

        for (int i = bubbles.Count - 1; i >= 0; i--)
        {
            Bubble b = bubbles[i];
            b.Position.Y -= b.Speed;
            b.Position.X += MathF.Sin(time * 2f + b.Phase) * 0.6f;
            bubbles[i] = b;
            if (b.Position.Y < -30f)
                bubbles.RemoveAt(i);
        }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        // First layer: over the world, under the HUD.
        layers.Insert(0, new LegacyGameInterfaceLayer("godlessexpanse: Underwater", () =>
        {
            if (strength > 0f)
                Draw(Main.spriteBatch);
            return true;
        }, InterfaceScaleType.None));
    }

    private void Draw(SpriteBatch spriteBatch)
    {
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        Rectangle source = new(0, 0, 1, 1);
        int width = Main.screenWidth, height = Main.screenHeight;

        // Blue tint. Lower the number for clearer water.
        spriteBatch.Draw(pixel, new Rectangle(0, 0, width, height), source, new Color(10, 50, 110) * (0.32f * strength));

        // Swaying shafts of light. Zero alpha makes them brighten what is behind.
        for (int i = 0; i < 7; i++)
        {
            float x = width * (i + 0.5f) / 7f + MathF.Sin(time * 0.4f + i * 1.7f) * 90f;
            float angle = 0.25f + MathF.Sin(time * 0.3f + i) * 0.08f;
            for (int layer = 3; layer >= 1; layer--)
            {
                Color light = new Color(30, 80, 110, 0) * (0.09f * strength);
                spriteBatch.Draw(pixel, new Vector2(x, -60f), source, light, angle, new Vector2(0.5f, 0f),
                    new Vector2(layer * 35f, height * 1.2f), SpriteEffects.None, 0f);
            }
        }

        Texture2D texture = ModContent.Request<Texture2D>("godlessexpanse/Content/Biomes/SkyAbyss/Bubble").Value;
        foreach (Bubble b in bubbles)
        {
            spriteBatch.Draw(texture, b.Position, null, Color.White * (0.7f * strength), 0f,
                texture.Size() / 2f, b.Scale, SpriteEffects.None, 0f);
        }
    }
}
