using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class BerserkersBlade : ModItem, IDreamGlow
    {
        private uint nextShards;

        public override void SetDefaults()
        {
            Item.width = Item.height = 92;
            Item.scale = 0.625f; // 2x art, drawn 25% larger than normal
            Item.damage = 900;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 7f;
            Item.useTime = Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.GameUpdateCount < nextShards && nextShards - Main.GameUpdateCount <= 15)
                return;
            nextShards = Main.GameUpdateCount + 15;

            int damage = (int)(player.GetTotalDamage(Item.DamageType).ApplyTo(Item.damage) * 0.3f);
            for (int i = 0; i < 3; i++)
            {
                Vector2 velocity = -Vector2.UnitY.RotatedBy((i - 1) * 1.1f) * 14f;
                DreamShard.Spawn(player.GetSource_ItemUse(Item), target.Center, velocity, damage, 2f,
                    player.whoAmI, ShardClass.Melee, homing: true, delay: 15);
            }
        }
    }
}
