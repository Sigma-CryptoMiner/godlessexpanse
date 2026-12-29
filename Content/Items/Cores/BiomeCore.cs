using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.Rarities;

namespace godlessexpanse.Content.Items.Cores
{
    public abstract class BiomeCore : ModItem
    {
        protected virtual Color GlowColor => Color.White;
        protected virtual int SellValue => Item.sellPrice(gold: 25);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemNoGravity[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            if (!Main.dedServ)
            {
                Asset<Texture2D> texture = ModContent.Request<Texture2D>(Texture, AssetRequestMode.ImmediateLoad);
                Item.width = texture.Width();
                Item.height = texture.Height();
            }
            else
            {
                Item.width = 24;
                Item.height = 24;
            }

            Item.maxStack = 9999;
            Item.value = SellValue;
            Item.rare = ModContent.RarityType<CosmicPurple>(); // Works directly since you reference CalamityMod!
        }

        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, GlowColor.ToVector3() * 0.65f);
        }
    }
}