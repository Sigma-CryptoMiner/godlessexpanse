using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // ai[0] = warning time before it moves, ai[1] = top speed
    public class DreamDiamond : ModProjectile
    {
        private const int Lifetime = 240;

        private int Age => Lifetime - Projectile.timeLeft;
        private bool Moving => Age > Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 50;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1600;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Lifetime;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<DreamAnomaly>()))
            {
                Projectile.Kill();
                return;
            }

            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitY);
            Projectile.rotation = direction.ToRotation() + MathHelper.PiOver2;

            float speed = Moving ? Math.Min(Projectile.ai[1], 2f + (Age - Projectile.ai[0]) * 0.45f) : 1f;
            Projectile.velocity = direction * speed;

            if (Moving && Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.DungeonSpirit, -direction * 2f);
                dust.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.15f, 0.35f, 0.6f);
        }

        public override bool ShouldUpdatePosition() => Moving;

        public override bool CanHitPlayer(Player target) => Moving;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 half = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 38f;
            float unused = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - half, Projectile.Center + half, 12f, ref unused);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle dot = new Rectangle(0, 0, 1, 1);

            // Faint line showing the path during the warning
            if (!Moving)
            {
                Main.EntitySpriteDraw(pixel, Projectile.Center - Main.screenPosition, dot,
                    new Color(100, 170, 255, 0) * 0.3f, Projectile.velocity.ToRotation(), new Vector2(0f, 0.5f), new Vector2(900f, 2f), SpriteEffects.None);
            }

            // Very long stardust trail
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    break;

                Vector2 start = Projectile.oldPos[i] + Projectile.Size / 2f;
                Vector2 line = Projectile.oldPos[i - 1] + Projectile.Size / 2f - start;
                float fade = 1f - i / (float)Projectile.oldPos.Length;
                Main.EntitySpriteDraw(pixel, start - Main.screenPosition, dot,
                    new Color(70, 160, 255, 0) * fade, line.ToRotation(), new Vector2(0f, 0.5f), new Vector2(line.Length(), 12f * fade), SpriteEffects.None);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale, SpriteEffects.None);
            return false;
        }
    }
}
