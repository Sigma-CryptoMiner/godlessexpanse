using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    // Marker: items with this get the boss's pulsating outline
    public interface IDreamGlow { }

    public static class DreamGlow
    {
        private const int Copies = 8;

        private static float Pulse => (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f) * 0.5f + 0.5f;
        public static Color HaloColor => new Color(255, 255, 255, 0) * MathHelper.Lerp(0.15f, 0.4f, Pulse);
        private static Vector2 Offset(int i, float size) =>
            (MathHelper.TwoPi * i / Copies).ToRotationVector2() * size * MathHelper.Lerp(0.6f, 1.4f, Pulse);

        public static void Draw(SpriteBatch spriteBatch, Texture2D texture, Vector2 position, Rectangle? frame,
            float rotation, Vector2 origin, float scale, SpriteEffects effects = SpriteEffects.None, float size = 2.5f)
        {
            for (int i = 0; i < Copies; i++)
                spriteBatch.Draw(texture, position + Offset(i, size), frame, HaloColor, rotation, origin, scale, effects, 0f);
        }

        internal static void AddBehind(ref PlayerDrawSet drawInfo, Texture2D texture)
        {
            for (int index = drawInfo.DrawDataCache.Count - 1; index >= 0; index--)
            {
                DrawData original = drawInfo.DrawDataCache[index];
                if (original.texture != texture)
                    continue;

                for (int i = 0; i < Copies; i++)
                {
                    DrawData halo = original;
                    halo.position += Offset(i, 2.5f);
                    halo.color = HaloColor;
                    drawInfo.DrawDataCache.Insert(index, halo);
                }
            }
        }
    }

    public class DreamGlowItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem is IDreamGlow;

        public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame,
            Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            DreamGlow.Draw(spriteBatch, TextureAssets.Item[item.type].Value, position, frame, 0f, origin, scale, size: 1.5f);
            return true;
        }

        public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor,
            ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[item.type].Value;
            Vector2 position = item.Bottom - Main.screenPosition - new Vector2(0f, texture.Height / 2f);
            // Vanilla ignores Item.scale on the ground, so the sprite is drawn here
            position.Y += texture.Height * 0.25f;
            float size = scale * item.scale;
            DreamGlow.Draw(spriteBatch, texture, position, null, rotation, texture.Size() / 2f, size);
            spriteBatch.Draw(texture, position, null, item.GetAlpha(lightColor), rotation, texture.Size() / 2f, size, SpriteEffects.None, 0f);
            return false;
        }
    }

    // Outline around the weapon while it is in the player's hand
    public class DreamHeldGlow : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HeldItem.ModItem is IDreamGlow;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Item item = drawInfo.drawPlayer.HeldItem;
            Texture2D texture = TextureAssets.Item[item.type].Value;
            if (item.useStyle == ItemUseStyleID.Shoot)
                PlaceAimedWeapon(ref drawInfo, item, texture);
            DreamGlow.AddBehind(ref drawInfo, texture);
        }

        // Guns and staves are positioned by hand, because vanilla's offsets assume 1x art
        private static void PlaceAimedWeapon(ref PlayerDrawSet drawInfo, Item item, Texture2D texture)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 aim = player.itemRotation.ToRotationVector2() * player.direction;
            Vector2 center = drawInfo.Position + player.Size / 2f + new Vector2(0f, player.gfxOffY);
            bool staff = Item.staff[item.type];

            for (int i = 0; i < drawInfo.DrawDataCache.Count; i++)
            {
                DrawData data = drawInfo.DrawDataCache[i];
                if (data.texture != texture)
                    continue;

                data.position = (center + aim * (staff ? 26f : 24f) - Main.screenPosition).Floor();
                data.origin = texture.Size() / 2f;
                // The staff art points up and to the right; the gun art points right
                data.rotation = staff ? aim.ToRotation() + MathHelper.PiOver4 : player.itemRotation;
                data.effect = SpriteEffects.None;
                if (!staff && player.direction == -1)
                    data.effect |= SpriteEffects.FlipHorizontally;
                if (!staff && player.gravDir == -1f)
                    data.effect |= SpriteEffects.FlipVertically;
                drawInfo.DrawDataCache[i] = data;
            }
        }
    }
}
