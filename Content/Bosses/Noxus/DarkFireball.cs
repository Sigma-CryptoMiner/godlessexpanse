using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

public class DarkFireball : ModProjectile
{
    public const float Gravity = 0.25f;

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 24;
        Projectile.hostile = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 240;
        Projectile.tileCollide = false;
    }

    public override void AI()
    {
        if (Projectile.ai[0] == 1f)
            return;

        Projectile.velocity.Y += Gravity;
        // Sprite's head faces left.
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
        Projectile.tileCollide = Projectile.velocity.Y > 0f;
        if (Projectile.timeLeft <= 3)
            Explode();
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        Explode();
        return false;
    }

    private void Explode()
    {
        Projectile.ai[0] = 1f;
        Projectile.velocity = Vector2.Zero;
        Projectile.tileCollide = false;
        Projectile.Resize(130, 130);
        Projectile.timeLeft = 3;
        SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
        for (int i = 0; i < 30; i++)
        {
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch,
                Main.rand.NextVector2Circular(9f, 9f), 0, default, 2.5f);
            dust.noGravity = true;
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (Projectile.ai[0] == 1f)
            return false;

        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
            Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None);
        return false;
    }
}
