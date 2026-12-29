using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // A straight blade. ai[0] = warning time, ai[1] = active time, ai[2] = length
    public class DreamBlade : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        private ref float Age => ref Projectile.localAI[0];
        public bool Active => Age > Projectile.ai[0];
        public Vector2 Direction => Projectile.velocity.SafeNormalize(Vector2.UnitX);
        public float Length => Projectile.ai[2] * MathHelper.Clamp((Age - Projectile.ai[0]) / 10f, 0f, 1f);

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            Age++;
            if (Age == Projectile.ai[0] + 1)
                SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);

            if (Age > Projectile.ai[0] + Projectile.ai[1] || !NPC.AnyNPCs(ModContent.NPCType<DreamAnomaly>()))
                Projectile.Kill();
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Active;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float unused = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center, Projectile.Center + Direction * Length, 18f, ref unused);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 start = Projectile.Center - Main.screenPosition;
            if (!Active)
            {
                Line(Main.spriteBatch, start, Direction, Projectile.ai[2], 3f, new Color(100, 170, 255, 0) * 0.6f);
                return false;
            }

            Line(Main.spriteBatch, start, Direction, Length, 30f, new Color(60, 130, 255, 0) * 0.6f);
            Line(Main.spriteBatch, start, Direction, Length, 16f, new Color(120, 210, 255));
            Line(Main.spriteBatch, start, Direction, Length, 5f, Color.White);
            return false;
        }

        internal static void Line(SpriteBatch spriteBatch, Vector2 start, Vector2 direction, float length, float width, Color color)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, start, new Rectangle(0, 0, 1, 1), color,
                direction.ToRotation(), new Vector2(0f, 0.5f), new Vector2(length, width), SpriteEffects.None, 0f);
        }
    }
}
