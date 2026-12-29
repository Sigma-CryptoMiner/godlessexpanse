using godlessexpanse.Content.Bosses.DreamAnomaly;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CalamityMod;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public enum ShardClass { Rogue, Magic, Melee, Ranged, Summon }

    // The players' diamond. ai[0] = 1 if homing, ai[1] = ticks before it can hit, ai[2] = ShardClass
    public class DreamShard : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        private ref float Age => ref Projectile.localAI[0];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 150;
            Projectile.scale = 0.45f;
        }

        public override void AI()
        {
            Age++;
            Projectile.DamageType = (ShardClass)(int)Projectile.ai[2] switch
            {
                ShardClass.Rogue => ModContent.GetInstance<RogueDamageClass>(),
                ShardClass.Magic => DamageClass.Magic,
                ShardClass.Melee => DamageClass.Melee,
                ShardClass.Ranged => DamageClass.Ranged,
                _ => DamageClass.Summon
            };

            if (Projectile.ai[0] == 1f && Age > Projectile.ai[1])
            {
                NPC target = Projectile.Center.ClosestNPCAt(1200f);
                if (target != null)
                {
                    Vector2 wanted = Projectile.DirectionTo(target.Center) * 20f;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, 0.1f);
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override bool? CanDamage() => Age > Projectile.ai[1] ? null : false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    break;

                Vector2 old = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                Main.EntitySpriteDraw(texture, old, null, new Color(90, 170, 255, 0) * (0.5f - i * 0.045f),
                    Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale, SpriteEffects.None);
            }

            DreamGlow.Draw(Main.spriteBatch, texture, Projectile.Center - Main.screenPosition, null,
                Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, texture.Size() / 2f, Projectile.scale * DreamAnomalyStats.ArtScale, SpriteEffects.None);
            return false;
        }

        // Only the owner calls this
        public static void Spawn(Terraria.DataStructures.IEntitySource source, Vector2 position, Vector2 velocity,
            int damage, float knockback, int owner, ShardClass shardClass, bool homing, int delay = 0)
        {
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<DreamShard>(),
                damage, knockback, owner, homing ? 1f : 0f, delay, (float)shardClass);
        }
    }
}
