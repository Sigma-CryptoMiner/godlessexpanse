using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Doomsayer;

// Flies out of the head in an arc, stops, shows a warning line, then fires a laser.
public class DoomsayerBossProjectile : ModProjectile
{
    private const int Stop = 50, Fire = 100, End = 125;
    private const float Reach = 2400f;
    private int Age => End - Projectile.timeLeft;
    private Vector2 Aim => new Vector2(Projectile.localAI[0], Projectile.localAI[1]);

    public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 36;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = End;
    }

    public override void AI()
    {
        NPC owner = Main.npc[(int)Projectile.ai[0]];
        if (!owner.active || owner.ModNPC is not AncientDoomsayer boss)
        {
            Projectile.Kill();
            return;
        }

        int index = (int)Projectile.ai[1];
        Vector2[] triangle = { new(0f, -190f), new(190f, 110f), new(-190f, 110f) };
        if (Age <= Stop)
        {
            float p = MathHelper.SmoothStep(0f, 1f, Age / (float)Stop);
            Projectile.Center = boss.Head + triangle[index].RotatedBy((p - 1f) * 1.8f) * p;
        }

        // Lock on once, a moment before firing.
        if (Age == Stop + 10)
        {
            Player target = Main.player[owner.target];
            Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            Projectile.localAI[0] = aim.X;
            Projectile.localAI[1] = aim.Y;
        }

        if (Age == Fire)
            SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
    }

    public override bool CanHitPlayer(Player target) => Age >= Fire;

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        float unused = 0f;
        return Age >= Fire && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
            Projectile.Center, Projectile.Center + Aim * Reach, 22f, ref unused);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Vector2 start = Projectile.Center - Main.screenPosition;
        if (Aim != Vector2.Zero)
        {
            if (Age < Fire)
                Beam(start, 2f, new Color(255, 255, 255, 0) * 0.35f);
            else
            {
                float fade = Projectile.timeLeft / (float)(End - Fire);
                Beam(start, 30f * fade, new Color(150, 150, 170, 0) * 0.7f);
                Beam(start, 12f * fade, Color.White);
            }
        }

        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Main.EntitySpriteDraw(texture, start, null, Color.White, Age * 0.08f, texture.Size() / 2f, 1f, SpriteEffects.None);
        return false;
    }

    private void Beam(Vector2 start, float thickness, Color color) =>
        Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, start, new Rectangle(0, 0, 1, 1), color, Aim.ToRotation(),
            new Vector2(0f, 0.5f), new Vector2(Reach, thickness), SpriteEffects.None);
}

// Ancient Light: drifts out, then speeds up. Uses the vanilla look.
public class DoomLight : ModProjectile
{
    public override string Texture => "Terraria/Images/NPC_" + NPCID.AncientLight;

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 24;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 300;
    }

    public override void AI()
    {
        Projectile.rotation += 0.1f;
        if (++Projectile.ai[0] > 30 && Projectile.velocity.Length() < 12f)
            Projectile.velocity *= 1.035f;
        Lighting.AddLight(Projectile.Center, 0.7f, 0.7f, 0.5f);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Main.instance.LoadNPC(NPCID.AncientLight);
        Texture2D texture = TextureAssets.Npc[NPCID.AncientLight].Value;
        Rectangle frame = texture.Frame(1, Math.Max(1, Main.npcFrameCount[NPCID.AncientLight]));
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White,
            Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
        return false;
    }
}

// Hangs for half a second, then shoots outward.
public class DoomIceShard : ModProjectile
{
    public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.IceSpike;

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 16;
        Projectile.scale = 1.6f;
        Projectile.hostile = true;
        Projectile.coldDamage = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 240;
    }

    public override void AI()
    {
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        if (++Projectile.ai[0] == 30)
            Projectile.velocity *= 7f;
    }
}
