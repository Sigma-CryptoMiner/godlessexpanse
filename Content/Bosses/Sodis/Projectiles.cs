using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis
{
    // All Sodis projectiles share one soft orb texture, tinted and stretched.
    public abstract class SodisProj : ModProjectile
    {
        public override string Texture => SodisUtil.Path + "Orb";
        protected virtual Color Tint => new Color(225, 235, 255);
        protected int Age => (int)Projectile.localAI[0];

        protected void Setup(int size, int life, bool tiles = false)
        {
            Projectile.width = Projectile.height = size;
            Projectile.timeLeft = life;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = tiles;
            Projectile.ignoreWater = true;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            Behave();
            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.5f);
        }

        protected abstract void Behave();

        // Children are spawned by the owner of the parent only.
        protected void Child<T>(Vector2 pos, Vector2 vel, float ai0 = 0, float ai1 = 0) where T : ModProjectile
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), Projectile.damage, 3f, Main.myPlayer, ai0, ai1);
        }

        protected Player Nearest => Main.player[Player.FindClosest(Projectile.Center, 1, 1)];

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 scale = new Vector2(Projectile.width, Projectile.height) / tex.Size() * 1.5f;
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;
                float fade = 1f - i / (float)Projectile.oldPos.Length;
                Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null,
                    Tint * fade * 0.4f, 0f, tex.Size() / 2, scale * fade, SpriteEffects.None);
            }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Tint, 0f, tex.Size() / 2, scale, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2, scale * 0.45f, SpriteEffects.None);
            return false;
        }
    }

    // ai0: 0 ground fire, 1 falling rain, 2 wall that disperses, 3 straight stream
    public class ReactiveFlame : SodisProj
    {
        protected override Color Tint => new Color(150, 200, 255);
        public override void SetDefaults() => Setup(24, 600);
        protected override void Behave()
        {
            switch ((int)Projectile.ai[0])
            {
                case 0:
                    Projectile.velocity.X *= 0.9f;
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 9f);
                    Projectile.velocity = Collision.TileCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true, true);
                    if (Age > 300) Projectile.Kill();
                    break;
                case 1:
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.08f, 11f);
                    if (Age > 300) Projectile.Kill();
                    break;
                case 2:
                    if (Age == 300 && Projectile.owner == Main.myPlayer)
                    {
                        Projectile.velocity = Main.rand.NextVector2Unit() * Main.rand.NextFloat(5f, 9f);
                        Projectile.netUpdate = true;
                    }
                    if (Age > 480) Projectile.Kill();
                    break;
                default:
                    if (Age > 120) Projectile.Kill();
                    break;
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, new Vector2(0, -2), 0, default, 1.6f).noGravity = true;
        }
        public override bool CanHitPlayer(Player target) => Projectile.ai[0] != 2 || Age > 40; // wall warning time
    }

    public class ReactiveLaser : SodisProj
    {
        protected override Color Tint => new Color(255, 120, 220);
        public override void SetDefaults() { Setup(14, 240); Projectile.extraUpdates = 1; }
        protected override void Behave()
        {
            if (Projectile.velocity.Length() < 14f) Projectile.velocity *= 1.025f;
        }
    }

    public class ReactiveStar : SodisProj
    {
        protected override Color Tint => new Color(255, 240, 150);
        public override void SetDefaults() => Setup(22, 300);
        protected override void Behave()
        {
            if (Age > 30 && Age < 140)
            {
                Vector2 want = Projectile.DirectionTo(Nearest.Center) * 13f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.04f);
            }
        }
    }

    public class SodisShockwave : SodisProj
    {
        public override void SetDefaults() { Setup(40, 260); Projectile.height = 90; }
        protected override void Behave()
        {
            // Hug the ground: step down over ledges, climb walls.
            int x = (int)(Projectile.Center.X / 16);
            int y = (int)((Projectile.position.Y + Projectile.height) / 16);
            for (int n = 0; n < 6 && WorldGen.InWorld(x, y, 10) && !WorldGen.SolidTile(x, y); n++) { y++; Projectile.position.Y += 16; }
            for (int n = 0; n < 6 && WorldGen.InWorld(x, y - 1, 10) && WorldGen.SolidTile(x, y - 1); n++) { y--; Projectile.position.Y -= 16; }
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0, -3);
        }
    }

    public class ReactiveWheel : SodisProj
    {
        public override void SetDefaults() => Setup(150, 210);
        public override bool CanHitPlayer(Player target) => Age > 45;
        protected override void Behave()
        {
            Projectile.velocity *= 0.95f;
            if (Age > 45 && Age % 5 == 0 && Projectile.owner == Main.myPlayer)
                Child<ReactiveLaser>(Projectile.Center, Main.rand.NextVector2Unit() * 4f);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(Projectile.Center + (Age * 0.09f + i * MathHelper.PiOver4).ToRotationVector2() * 100f, DustID.WhiteTorch, Vector2.Zero, 0, default, 1.8f).noGravity = true;
        }
    }

    public class MinionOrb : SodisProj
    {
        public override void SetDefaults() => Setup(110, 70);
        protected override void Behave() => Projectile.velocity.Y *= 0.97f;
        public override void OnKill(int timeLeft)
        {
            if (!SodisUtil.Server) return;
            for (int i = 0; i < 6; i++)
            {
                Vector2 pos = Projectile.Center + (MathHelper.TwoPi * i / 6).ToRotationVector2() * 90f;
                NPC.NewNPC(Projectile.GetSource_FromAI(), (int)pos.X, (int)pos.Y, ModContent.NPCType<ReactiveMinion>());
            }
        }
    }

    public class GiantReactiveOrb : SodisProj
    {
        public override void SetDefaults() => Setup(130, 360);
        protected override void Behave()
        {
            if (Age % 12 == 0)
            {
                Child<ReactiveLaser>(Projectile.Center, new Vector2(0, -5));
                Child<ReactiveLaser>(Projectile.Center, new Vector2(0, 5));
            }
        }
    }

    // ai0 = side of the sine wave
    public class WaveOrb : SodisProj
    {
        public override void SetDefaults() => Setup(40, 240);
        protected override void Behave()
        {
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Projectile.position += side * (float)Math.Cos(Age * 0.08f) * 6f * Projectile.ai[0];
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Child<ReactiveLaser>(Projectile.Center, (MathHelper.TwoPi * i / 10).ToRotationVector2() * 5f);
        }
    }

    public class LaserSeed : SodisProj
    {
        public override void SetDefaults() => Setup(48, 420);
        protected override void Behave()
        {
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Nearest.Center) * 2.2f, 0.03f);
            if (Age % 70 == 0)
                for (int i = 0; i < 4; i++)
                    Child<ReactiveLaser>(Projectile.Center, (MathHelper.PiOver2 * i + Age / 70 * MathHelper.PiOver4).ToRotationVector2() * 3f);
        }
    }

    public class ErraticBolt : SodisProj
    {
        protected override Color Tint => new Color(150, 70, 255);
        public override void SetDefaults() { Setup(16, 150); Projectile.extraUpdates = 1; }
        protected override void Behave()
        {
            // 0.4 s = 24 ticks = 48 updates
            if (Age % 48 == 0 && Projectile.owner == Main.myPlayer)
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-1.2f, 1.2f));
                Projectile.netUpdate = true;
            }
        }
    }

    public class WaterfreezeDart : SodisProj
    {
        protected override Color Tint => new Color(70, 170, 255);
        public override void SetDefaults() => Setup(14, 240, true);
        protected override void Behave()
        {
            Projectile.velocity.Y += 0.18f;
            if (Age % 9 == 0) Child<ReactiveFlame>(Projectile.Center, Vector2.Zero, 1);
        }
    }

    public class WaterfreezeMissile : SodisProj
    {
        protected override Color Tint => new Color(40, 120, 255);
        public override void SetDefaults() => Setup(54, 360);
        protected override void Behave() =>
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Nearest.Center) * 5f, 0.02f);
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();
        public override void OnKill(int timeLeft) => Child<ReactiveBlast>(Projectile.Center, Vector2.Zero);
    }

    public class ReactiveBlast : SodisProj
    {
        protected override Color Tint => new Color(90, 160, 255) * 0.7f;
        public override void SetDefaults() => Setup(240, 20);
        protected override void Behave() { }
    }

    // A temporary one-way block. It is a projectile so it can never be left behind in a saved world.
    public class TempBlock : SodisProj
    {
        public override void SetDefaults() { Setup(160, 300); Projectile.height = 16; }
        public override bool CanHitPlayer(Player target) => false;
        protected override void Behave()
        {
            if (Projectile.ai[0] != 1) return;
            // The gravity-flip floor: wide, follows you sideways, and lasts as long as the flip.
            if (Age == 1) { Projectile.Resize(900, 16); Projectile.timeLeft = 210; }
            Projectile.Center = new Vector2(Nearest.Center.X, Projectile.Center.Y);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Rectangle r = Projectile.Hitbox;
            r.Offset((int)-Main.screenPosition.X, (int)-Main.screenPosition.Y);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, r, new Rectangle(0, 0, 1, 1), new Color(130, 70, 220) * 0.8f);
            return false;
        }
    }

    public class FastOrb : SodisProj
    {
        public override void SetDefaults() => Setup(22, 110);
        protected override void Behave() { }
    }

    public class SodisPlayer : ModPlayer
    {
        public override void PreUpdateMovement()
        {
            if (Player.controlDown || Player.velocity.Y * Player.gravDir < 0) return;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.type != ModContent.ProjectileType<TempBlock>()) continue;
                if (Player.Right.X < p.Left.X || Player.Left.X > p.Right.X) continue;
                bool flipped = Player.gravDir < 0;
                float feet = flipped ? Player.position.Y : Player.position.Y + Player.height;
                float surface = flipped ? p.position.Y + p.height : p.position.Y;
                float before = (surface - feet) * Player.gravDir;
                if (before >= -8f && before <= Math.Abs(Player.velocity.Y) + 1f)
                {
                    Player.position.Y += surface - feet;
                    Player.velocity.Y = 0f;
                    Player.fallStart = (int)(Player.position.Y / 16);
                }
            }
        }
    }
}
