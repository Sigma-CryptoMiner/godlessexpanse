using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class StaffofEverlastingBliss : ModItem, IDreamGlow
    {
        public override void SetStaticDefaults() => Item.staff[Type] = true;

        public override void SetDefaults()
        {
            Item.scale = 0.5f; // Art is 2x its in-game size
            Item.width = Item.height = 66;
            Item.damage = 450;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 50;
            Item.knockBack = 5f;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.Item122;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BlissBeam>();
            Item.shootSpeed = 1f;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
        }

        public override bool CanUseItem(Player player) =>
            player.GetModPlayer<DreamPlayer>().StaffCooldown == 0 && player.ownedProjectileCounts[Item.shoot] == 0;
    }

    // Lingers until an enemy touches it (or 3 seconds pass)
    public class BlissBeam : ModProjectile
    {
        private const float Length = 10000f;
        private bool exploded;

        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 10000;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Magic;
        }

        private Vector2 Direction => Projectile.velocity.SafeNormalize(Vector2.UnitX);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => exploded ? false : null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float unused = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center, Projectile.Center + Direction * Length, 16f, ref unused);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (exploded)
                return;
            exploded = true;

            // Walls of diamonds leave both sides of the beam, centered on the enemy
            float along = Vector2.Dot(target.Center - Projectile.Center, Direction);
            Vector2 side = Direction.RotatedBy(MathHelper.PiOver2);
            for (int i = -4; i <= 4; i++)
            {
                Vector2 position = Projectile.Center + Direction * (along + i * 60f);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    DreamShard.Spawn(Projectile.GetSource_FromThis(), position, side * sign * 12f,
                        (int)(Projectile.damage * 0.35f), 2f, Projectile.owner, ShardClass.Magic, homing: true, delay: 18);
                }
            }
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft) => Main.player[Projectile.owner].GetModPlayer<DreamPlayer>().StaffCooldown = 60;

        public override bool PreDraw(ref Color lightColor)
        {
            DreamBeams.Draw(Projectile.Center, Direction * Length, 12f);
            return false;
        }
    }
}
