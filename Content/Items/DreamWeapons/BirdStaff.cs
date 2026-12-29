using System;
using CalamityMod;
using CalamityMod.Items;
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
    public class BirdStaff : ModItem, IDreamGlow
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.scale = 0.5f; // Art is 2x its in-game size
            Item.width = Item.height = 56;
            Item.damage = 130;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.knockBack = 2f;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item44;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.buffType = ModContent.BuffType<BirdBuff>();
            Item.shoot = ModContent.ProjectileType<TinyBird>();
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            Projectile bird = Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            bird.originalDamage = Item.damage;
            return false;
        }
    }

    public class BirdBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<TinyBird>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
            }
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }

    public class TinyBird : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Items/DreamWeapons/TinyBird";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool MinionContactDamage() => false;

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active)
                owner.ClearBuff(ModContent.BuffType<BirdBuff>());
            if (owner.HasBuff(ModContent.BuffType<BirdBuff>()))
                Projectile.timeLeft = 2;

            if (++Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 2;
            }

            NPC target = null;
            if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC].CanBeChasedBy())
                target = Main.npc[owner.MinionAttackTargetNPC];
            target ??= owner.Center.ClosestNPCAt(1500f);

            // Spread out in a row above the player, or around the target
            int order = Projectile.minionPos;
            float spread = (order % 2 == 0 ? 1 : -1) * ((order + 1) / 2) * 70f;
            Vector2 goal = target == null
                ? owner.Center + new Vector2(spread, -90f)
                : target.Center + new Vector2(spread, -220f - target.height / 2f);
            goal.Y += (float)Math.Sin(Main.GameUpdateCount / 25f + order) * 10f;

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (goal - Projectile.Center) * 0.1f, 0.15f);
            if (Projectile.Distance(owner.Center) > 2500f)
                Projectile.Center = owner.Center;

            if (target == null)
                return;

            float timer = ++Projectile.localAI[0] + order * 11;
            if (Main.myPlayer != Projectile.owner)
                return;

            Vector2 aim = Projectile.DirectionTo(target.Center);
            if (timer % 45 == 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim * 2f,
                    ModContent.ProjectileType<BirdLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            if (timer % 70 == 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim * 14f,
                    ModContent.ProjectileType<BirdDiamond>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 1f, 0f, (float)ShardClass.Summon);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 position = Projectile.Center - Main.screenPosition;
            DreamGlow.Draw(Main.spriteBatch, texture, position, frame, 0f, frame.Size() / 2f, 0.5f);
            Main.EntitySpriteDraw(texture, position, frame, Color.White, 0f, frame.Size() / 2f, 0.5f, SpriteEffects.None);
            return false;
        }
    }

    // Same as DreamShard, but counts as a minion shot so whip tags apply
    public class BirdDiamond : DreamShard
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.MinionShot[Type] = true;
        }
    }

    public class BirdLaser : ModProjectile
    {
        public override string Texture => "godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 20;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI() => Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 4f;

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 tail = Projectile.oldPos[^1];
            for (int i = Projectile.oldPos.Length - 1; tail == Vector2.Zero && i >= 0; i--)
                tail = Projectile.oldPos[i];
            if (tail != Vector2.Zero)
                DreamBeams.Draw(tail + Projectile.Size / 2f, Projectile.position - tail, 5f);
            return false;
        }
    }
}
