using godlessexpanse.Content.Biomes.SkyAbyss;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.NPCs.SkyAbyss;

public abstract class SkyFish : ModNPC
{
    protected abstract float Speed { get; }

    public override void SetDefaults()
    {
        NPC.width = 56;
        NPC.height = 34;
        NPC.lifeMax = 30000;
        NPC.damage = 140;
        NPC.defense = 50;
        NPC.aiStyle = -1;
        NPC.noGravity = true;
        NPC.knockBackResist = 0.2f;
        NPC.value = Item.buyPrice(gold: 1);
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssBiome>().Type };
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
        spawnInfo.Player.InModBiome<SkyAbyssBiome>() ? 0.6f : 0f;

    public override void AI()
    {
        NPC.TargetClosest();
        Player target = Main.player[NPC.target];
        NPC.ai[0]++;
        Vector2 wanted = NPC.DirectionTo(target.Center) * Speed;
        wanted.Y += MathF.Sin(NPC.ai[0] / 20f) * 1.5f;
        NPC.velocity = Vector2.Lerp(NPC.velocity, wanted, 0.03f);
        NPC.spriteDirection = NPC.velocity.X > 0 ? -1 : 1;
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = Terraria.GameContent.TextureAssets.Npc[Type].Value;
        spriteBatch.Draw(texture, NPC.Center - screenPos, null, drawColor, 0f, texture.Size() / 2f, 1f,
            NPC.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        return false;
    }
}
