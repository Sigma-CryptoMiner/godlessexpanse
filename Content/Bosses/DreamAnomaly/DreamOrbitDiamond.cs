using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // Spirals out (harmless), pauses, then spirals back in (harmful)
    // ai[0] = start angle, ai[1] = spin speed, ai[2] = boss index
    public class DreamOrbitDiamond : ModProjectile
    {
        private const int OutTime = 140;
        private const int HangTime = 30;
        private const int InTime = 130;

        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        private ref float Age => ref Projectile.localAI[0];
        public bool Returning => Age > OutTime + HangTime;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 24;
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
            Projectile.timeLeft = OutTime + HangTime + InTime;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[2]];
            if (!boss.active || boss.type != ModContent.NPCType<DreamAnomaly>())
            {
                Projectile.Kill();
                return;
            }

            Age++;
            float progress = Returning
                ? 1f - (Age - OutTime - HangTime) / InTime
                : MathHelper.Clamp(Age / OutTime, 0f, 1f);
            float angle = Projectile.ai[0] + Projectile.ai[1] * Age;
            Vector2 outward = angle.ToRotationVector2();

            Projectile.Center = boss.Center + outward * DreamAnomalyStats.OrbitRadius * progress;
            Projectile.rotation = outward.ToRotation() + MathHelper.PiOver2;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Returning;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float opacity = Returning ? 1f : 0.4f; // See-through means safe

            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    break;

                Vector2 start = Projectile.oldPos[i] + Projectile.Size / 2f;
                Vector2 step = Projectile.oldPos[i - 1] + Projectile.Size / 2f - start;
                float fade = 1f - i / (float)Projectile.oldPos.Length;
                DreamBlade.Line(Main.spriteBatch, start - Main.screenPosition, step.SafeNormalize(Vector2.UnitX),
                    step.Length(), 10f * fade, new Color(70, 160, 255, 0) * fade * opacity);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * opacity,
                Projectile.rotation, texture.Size() / 2f, DreamAnomalyStats.ArtScale, SpriteEffects.None);
            return false;
        }
    }
}
