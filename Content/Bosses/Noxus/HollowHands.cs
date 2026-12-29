using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

public abstract class HollowHand : ModNPC
{
    protected abstract int Side { get; }

    public override void SetDefaults()
    {
        NPC.width = 56;
        NPC.height = 70;
        NPC.lifeMax = 1000;
        NPC.damage = 160;
        NPC.dontTakeDamage = true;
        NPC.aiStyle = -1;
        NPC.noGravity = NPC.noTileCollide = true;
        NPC.knockBackResist = 0f;
    }

    public override bool CheckActive() => false;

    public override void AI()
    {
        NPC owner = Main.npc[(int)NPC.ai[0]];
        if (!owner.active || owner.ModNPC is not HollowAscended)
        {
            NPC.active = false;
            return;
        }

        AscendedBehavior boss = owner.GetGlobalNPC<AscendedBehavior>();
        NPC.ai[1]++;
        Vector2 home = owner.Center + new Vector2(Side * 130f, 80f + MathF.Sin(NPC.ai[1] / 25f + Side) * 18f);

        if (boss.DeathTimer > 0)
        {
            NPC.damage = 0;
            NPC.velocity = Vector2.Zero;
            NPC.rotation = MathHelper.Pi * Utils.GetLerpValue(0f, 50f, boss.DeathTimer, true) * Side;
            float pull = Utils.GetLerpValue(50f, 150f, boss.DeathTimer, true);
            Vector2 portal = owner.Center + Vector2.UnitY * AscendedBehavior.PortalDrop;
            NPC.Center = Vector2.Lerp(home, portal, pull * pull);
            NPC.scale = 1f - pull * 0.95f;
            return;
        }

        NPC.Center = Vector2.Lerp(NPC.Center, home, 0.2f);
        NPC.rotation = -Side * 0.25f;

        int rate = boss.ArenaTimer > AscendedBehavior.ArenaWarning ? 50 : 150;
        int offset = Side < 0 ? 0 : rate / 2;
        if (Main.netMode != NetmodeID.MultiplayerClient && (NPC.ai[1] + offset) % rate == 0 && owner.HasValidTarget)
        {
            // Lob an upward arc that comes down on the player.
            const float Flight = 75f;
            Vector2 gap = Main.player[owner.target].Center - NPC.Center;
            Vector2 velocity = new(gap.X / Flight, gap.Y / Flight - 0.5f * DarkFireball.Gravity * Flight);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                ModContent.ProjectileType<DarkFireball>(), 85, 0f, Main.myPlayer);
        }
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = TextureAssets.Npc[Type].Value;
        spriteBatch.Draw(texture, NPC.Center - screenPos, null, drawColor, NPC.rotation, texture.Size() / 2f,
            NPC.scale, SpriteEffects.None, 0f);
        return false;
    }
}

public class HollowAscendedLeftHand : HollowHand
{
    protected override int Side => -1;
}

public class HollowAscendedRightHand : HollowHand
{
    protected override int Side => 1;
}
