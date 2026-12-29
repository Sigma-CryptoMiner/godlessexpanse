using godlessexpanse.Content.Bosses.DreamAnomaly;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class Hyperigun : ModItem, IDreamGlow
    {
        public override void SetDefaults()
        {
            Item.scale = 0.5f; // Art is 2x its in-game size
            Item.width = 92;
            Item.height = 20;
            Item.damage = 500;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 6f;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.Item92;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Rocket;
            Item.shoot = ModContent.ProjectileType<HyperiRocket>();
            Item.shootSpeed = 16f;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ModContent.ProjectileType<HyperiRocket>(); // Any rocket ammo fires this
        }
    }

    // ai[0] = stage: 0 = big homing rocket, 1 = small rocket, 2 = shrapnel
    public class HyperiRocket : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        private int Stage => (int)Projectile.ai[0];
        private ref float Age => ref Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            Age++;
            Projectile.scale = Stage == 0 ? 0.9f : Stage == 1 ? 0.55f : 0.3f;
            Projectile.tileCollide = Stage < 2;

            if (Stage == 0)
            {
                NPC target = Projectile.Center.ClosestNPCAt(900f);
                if (target != null)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 17f, 0.07f);
            }
            else if (Age > (Stage == 1 ? 25 : 30))
            {
                Projectile.Kill();
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Stage < 2)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.DungeonSpirit, -Projectile.velocity * 0.2f);
                dust.noGravity = true;
            }
        }

        // Pieces get a moment to spread out before they can hit
        public override bool? CanDamage() => Stage == 0 || Age > 8 ? null : false;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Stage >= 2 || Projectile.owner != Main.myPlayer)
                return;

            int count = Stage == 0 ? 2 : 4;
            Vector2 forward = Projectile.oldVelocity.SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Stage == 0
                    ? forward.RotatedBy(i == 0 ? -0.5f : 0.5f) * 9f
                    : forward.RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4) * 10f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, Type,
                    (int)(Projectile.damage * 0.5f), Projectile.knockBack * 0.5f, Projectile.owner, Stage + 1);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            DreamGlow.Draw(Main.spriteBatch, texture, position, null, Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale);
            Main.EntitySpriteDraw(texture, position, null, Color.White, Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale, SpriteEffects.None);
            return false;
        }
    }
}
