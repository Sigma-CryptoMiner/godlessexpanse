using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// Homes for two seconds with a limited turn rate, then flies straight.
public class EntropyOrb : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 30;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 270;
    }

    public override void AI()
    {
        Projectile.rotation += 0.15f;
        if (++Projectile.ai[0] < 20 || Projectile.ai[0] > 140)
            return;

        Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
        float angle = Projectile.velocity.ToRotation().AngleTowards(Projectile.AngleTo(target.Center), 0.035f);
        Projectile.velocity = angle.ToRotationVector2() * MathHelper.Min(Projectile.velocity.Length() + 0.1f, 13f);
    }

    public override Color? GetAlpha(Color lightColor) => Color.White;
}
