using System;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class DiamondDuster : RogueWeapon, IDreamGlow
    {
        public override void SetDefaults()
        {
            Item.scale = 0.5f; // Art is 2x its in-game size
            Item.width = Item.height = 48;
            Item.damage = 330;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.knockBack = 4f;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DiamondDusterProj>();
            Item.shootSpeed = 18f;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
        }

        // One at a time
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            Projectile duster = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (stealth)
            {
                duster.Calamity().stealthStrike = true;
                Projectile tether = Projectile.NewProjectileDirect(source, position, Vector2.Zero,
                    ModContent.ProjectileType<DusterTether>(), (int)(damage * 1.25f), knockback, player.whoAmI, duster.identity);
                tether.Calamity().stealthStrike = true;
            }
            return false;
        }
    }

    public class DiamondDusterProj : ModProjectile
    {
        private const int Lifetime = 360;

        public override string Texture => "godlessexpanse/Content/Items/DreamWeapons/DiamondDuster";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Lifetime + 120;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.rotation += 0.4f;
            Projectile.localAI[0]++;
            bool returning = Projectile.localAI[0] > Lifetime || owner.dead;

            if (Main.myPlayer != Projectile.owner)
                return;

            Vector2 goal = returning ? owner.Center : Main.MouseWorld;
            Vector2 wanted = (goal - Projectile.Center) * 0.18f;
            if (wanted.Length() > 30f)
                wanted = Vector2.Normalize(wanted) * 30f;
            Vector2 next = Vector2.Lerp(Projectile.velocity, wanted, 0.2f);
            if (Vector2.Distance(next, Projectile.velocity) > 0.5f || Projectile.localAI[0] % 20 == 0)
                Projectile.netUpdate = true;
            Projectile.velocity = next;

            if (returning && Projectile.Distance(owner.Center) < 40f)
                Projectile.Kill();

            NPC target = Projectile.Center.ClosestNPCAt(700f);
            if (!returning && target != null && Projectile.localAI[0] % 15 == 0)
            {
                DreamShard.Spawn(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(target.Center) * 15f,
                    (int)(Projectile.damage * 0.5f), 2f, Projectile.owner, ShardClass.Rogue, homing: false);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            DreamGlow.Draw(Main.spriteBatch, texture, position, null, Projectile.rotation, texture.Size() / 2f, 0.5f);
            Main.EntitySpriteDraw(texture, position, null, Color.White, Projectile.rotation, texture.Size() / 2f, 0.5f, SpriteEffects.None);
            return false;
        }
    }

    // Stealth strike beam between the player and the Duster. ai[0] = the Duster's identity
    public class DusterTether : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            foreach (Projectile other in Main.ActiveProjectiles)
            {
                if (other.owner == Projectile.owner && other.identity == (int)Projectile.ai[0] && other.type == ModContent.ProjectileType<DiamondDusterProj>())
                {
                    Projectile.Center = other.Center;
                    return;
                }
            }
            Projectile.Kill();
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float unused = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Main.player[Projectile.owner].Center, Projectile.Center, 20f, ref unused);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 start = Main.player[Projectile.owner].Center;
            DreamBeams.Draw(start, Projectile.Center - start, 14f);
            return false;
        }
    }

    internal static class DreamBeams
    {
        public static void Draw(Vector2 worldStart, Vector2 span, float width)
        {
            float pulse = 1f + 0.25f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 12f);
            Line(worldStart, span, width * 2f * pulse, new Color(255, 255, 255, 0) * 0.3f);
            Line(worldStart, span, width, new Color(120, 210, 255));
            Line(worldStart, span, width * 0.3f, Color.White);
        }

        private static void Line(Vector2 worldStart, Vector2 span, float width, Color color)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, worldStart - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                color, span.ToRotation(), new Vector2(0f, 0.5f), new Vector2(span.Length(), width), SpriteEffects.None);
        }
    }
}
