using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // The circular laser that fences in the desperation arena. ai[0] = boss index
    public class DreamRing : ModProjectile
    {
        private const int Warning = 90;
        private const int Segments = 160;

        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        public bool Active => Projectile.localAI[0] > Warning;

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = DreamAnomalyStats.DesperationTime;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            NPC boss = Main.npc[(int)Projectile.ai[0]];
            if (!boss.active || boss.type != ModContent.NPCType<DreamAnomaly>())
                Projectile.Kill();
            else
                Projectile.Center = boss.Center;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Active;

        // Hit if any part of the player touches the circle itself
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 center = Projectile.Center;
            Vector2 nearest = Vector2.Clamp(center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            float near = Vector2.Distance(center, nearest);
            float far = new Vector2(
                System.Math.Max(System.Math.Abs(targetHitbox.Left - center.X), System.Math.Abs(targetHitbox.Right - center.X)),
                System.Math.Max(System.Math.Abs(targetHitbox.Top - center.Y), System.Math.Abs(targetHitbox.Bottom - center.Y))).Length();
            float radius = DreamAnomalyStats.RingLaserRadius;
            return near <= radius + 10f && far >= radius - 10f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Active)
            {
                DrawCircle(Main.spriteBatch, 34f, new Color(60, 130, 255, 0) * 0.6f);
                DrawCircle(Main.spriteBatch, 18f, new Color(120, 210, 255));
                DrawCircle(Main.spriteBatch, 6f, Color.White);
            }
            else
            {
                DrawCircle(Main.spriteBatch, 3f, new Color(100, 170, 255, 0) * 0.6f);
            }
            return false;
        }

        public void DrawCircle(SpriteBatch spriteBatch, float width, Color color)
        {
            float length = MathHelper.TwoPi * DreamAnomalyStats.RingLaserRadius / Segments + 1f;
            for (int i = 0; i < Segments; i++)
            {
                float angle = MathHelper.TwoPi * i / Segments;
                Vector2 point = Projectile.Center + angle.ToRotationVector2() * DreamAnomalyStats.RingLaserRadius - Main.screenPosition;
                Vector2 tangent = (angle + MathHelper.PiOver2).ToRotationVector2();
                DreamBlade.Line(spriteBatch, point, tangent, length, width, color);
            }
        }
    }
}
