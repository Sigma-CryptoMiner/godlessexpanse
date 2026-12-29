using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// Harmless debris from the phase one shell.
public class ShellFragment : ModProjectile
{
    public override string Texture => "godlessexpanse/Content/Bosses/Noxus/EntropyShard";

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 16;
        Projectile.tileCollide = false;
        Projectile.timeLeft = 90;
    }

    public override void AI()
    {
        Projectile.velocity.Y += 0.35f;
        Projectile.rotation += 0.2f;
        Projectile.alpha += 2;
        Projectile.scale = 1.5f;
    }
}
