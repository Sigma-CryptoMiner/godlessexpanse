using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // White outline, black inside: how things look inside the distortion
    internal static class DreamOutlines
    {
        private const string Folder = "godlessexpanse/Content/Bosses/DreamAnomaly/";

        public static void Draw(SpriteBatch spriteBatch)
        {
            Texture2D diamond = ModContent.Request<Texture2D>(Folder + "DreamDiamond_Outline").Value;
            Texture2D body = ModContent.Request<Texture2D>(Folder + "DreamAnomaly_Outline").Value;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.ModNPC is DreamAnomaly)
                {
                    spriteBatch.Draw(body, npc.Center - Main.screenPosition, npc.frame, Color.White, npc.rotation,
                        npc.frame.Size() / 2f, DreamAnomaly.DrawScale, SpriteEffects.None, 0f);
                }
            }

            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                Vector2 position = projectile.Center - Main.screenPosition;

                if (projectile.ModProjectile is DreamRing ring)
                {
                    ring.DrawCircle(spriteBatch, ring.Active ? 20f : 2f, ring.Active ? Color.White : Color.White * 0.6f);
                    if (ring.Active)
                        ring.DrawCircle(spriteBatch, 14f, Color.Black);
                }
                else if (projectile.ModProjectile is DreamBlade blade)
                {
                    if (!blade.Active)
                    {
                        DreamBlade.Line(spriteBatch, position, blade.Direction, projectile.ai[2], 2f, Color.White * 0.6f);
                        continue;
                    }
                    DreamBlade.Line(spriteBatch, position, blade.Direction, blade.Length, 18f, Color.White);
                    DreamBlade.Line(spriteBatch, position, blade.Direction, blade.Length, 12f, Color.Black);
                }
                else if (projectile.ModProjectile is DreamDiamond or DreamOrbitDiamond)
                {
                    bool faded = projectile.ModProjectile is DreamOrbitDiamond orbit && !orbit.Returning;
                    spriteBatch.Draw(diamond, position, null, Color.White * (faded ? 0.4f : 1f), projectile.rotation,
                        diamond.Size() / 2f, DreamAnomalyStats.ArtScale, SpriteEffects.None, 0f);
                }
            }

            // The player needs to stay visible too
            Player player = Main.LocalPlayer;
            if (!player.dead)
            {
                Rectangle box = player.Hitbox;
                box.Offset((int)-Main.screenPosition.X, (int)-Main.screenPosition.Y);
                Texture2D pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;
                spriteBatch.Draw(pixel, box, new Rectangle(0, 0, 1, 1), Color.White);
                box.Inflate(-2, -2);
                spriteBatch.Draw(pixel, box, new Rectangle(0, 0, 1, 1), Color.Black);
            }
        }
    }
}
