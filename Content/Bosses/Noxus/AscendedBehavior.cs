using godlessexpanse.Content.Biomes.SkyAbyss;
using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.Bosses.Noxus;

// Adds hands, the void circle and the death animation to the second form.
public class AscendedBehavior : GlobalNPC
{
    public const int DeathTime = 200, ArenaTime = 480, ArenaWarning = 90;
    public const float Radius = 420f, PortalDrop = 300f;

    public int DeathTimer, ArenaTimer;
    private int cooldown = 900;
    private bool handsSpawned;
    public Vector2 ArenaStart, ArenaCenter;

    public override bool InstancePerEntity => true;
    public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
        lateInstantiation && npc.ModNPC is HollowAscended;

    public override bool PreAI(NPC npc)
    {
        bool server = Main.netMode != NetmodeID.MultiplayerClient;
        if (server && !handsSpawned)
        {
            handsSpawned = true;
            foreach (int type in new[] { ModContent.NPCType<HollowAscendedLeftHand>(), ModContent.NPCType<HollowAscendedRightHand>() })
                NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, type, npc.whoAmI + 1, npc.whoAmI);
        }

        if (DeathTimer > 0)
        {
            DeathTimer++;
            npc.dontTakeDamage = true;
            npc.damage = 0;
            npc.velocity = Vector2.Zero;
            npc.rotation = 0f;
            if (server && DeathTimer >= DeathTime)
            {
                npc.life = 0;
                npc.checkDead();
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            }
            return false;
        }

        npc.TargetClosest(false);
        Player target = Main.player[npc.target];
        if (!target.active || target.dead)
        {
            ArenaTimer = 0;
            return true;
        }

        if (ArenaTimer == 0)
        {
            if (server && --cooldown <= 0)
            {
                ArenaTimer = 1;
                ArenaStart = ArenaCenter = target.Center;
                npc.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Zombie104, npc.Center);
            }
            return true;
        }

        ArenaTimer++;
        float t = Math.Max(0, ArenaTimer - ArenaWarning);
        ArenaCenter = ArenaStart + new Vector2(MathF.Sin(t / 75f) * 380f, MathF.Sin(t / 50f) * 160f);
        npc.velocity = (ArenaCenter - Vector2.UnitY * 300f - npc.Center) / 20f;

        Player local = Main.LocalPlayer;
        if (!Main.dedServ && ArenaTimer > ArenaWarning && local.active && !local.dead &&
            local.Distance(ArenaCenter) > Radius && local.Distance(ArenaCenter) < 4000f)
            local.Hurt(PlayerDeathReason.ByNPC(npc.whoAmI), 160, 0);

        if (ArenaTimer >= ArenaTime)
        {
            ArenaTimer = 0;
            cooldown = 900;
            npc.netUpdate = true;
        }
        return false;
    }

    public override bool CheckDead(NPC npc)
    {
        if (DeathTimer >= DeathTime)
            return true;

        npc.life = 1;
        npc.dontTakeDamage = true;
        if (DeathTimer == 0)
        {
            DeathTimer = 1;
            ArenaTimer = 0;
            npc.netUpdate = true;
            SoundEngine.PlaySound(SoundID.NPCDeath59, npc.Center);
        }
        return false;
    }

    public override void OnKill(NPC npc) => SkyAbyssSystem.Generate();

    public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (ArenaTimer > 0)
        {
            Texture2D ring = ModContent.Request<Texture2D>("godlessexpanse/Content/Bosses/Noxus/VoidRing").Value;
            float alpha = ArenaTimer < ArenaWarning ? 0.35f : 1f;
            spriteBatch.Draw(ring, ArenaCenter - screenPos, null, Color.White * alpha, 0f,
                ring.Size() / 2f, Radius / 64f, SpriteEffects.None, 0f);
        }

        if (DeathTimer == 0)
            return true;

        Texture2D portal = ModContent.Request<Texture2D>("godlessexpanse/Content/Bosses/Noxus/Portal").Value;
        float open = Utils.GetLerpValue(0f, 40f, DeathTimer, true) * Utils.GetLerpValue(DeathTime, DeathTime - 20f, DeathTimer, true);
        spriteBatch.Draw(portal, npc.Center + Vector2.UnitY * PortalDrop - screenPos, null, Color.White, 0f,
            portal.Size() / 2f, open * 2.2f, SpriteEffects.None, 0f);

        float pull = Utils.GetLerpValue(60f, DeathTime - 20f, DeathTimer, true);
        if (pull < 1f)
            spriteBatch.Draw(TextureAssets.Npc[npc.type].Value, npc.Center + Vector2.UnitY * PortalDrop * pull * pull - screenPos,
                npc.frame, drawColor, 0f, npc.frame.Size() / 2f, npc.scale * (1f - pull * 0.9f), SpriteEffects.None, 0f);
        return false;
    }

    public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer)
    {
        writer.Write(DeathTimer);
        writer.Write(ArenaTimer);
        writer.WriteVector2(ArenaStart);
    }

    public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader)
    {
        DeathTimer = reader.ReadInt32();
        ArenaTimer = reader.ReadInt32();
        ArenaStart = reader.ReadVector2();
    }
}

public class VoidDrawSetup : ModSystem
{
    // Keeps the circle drawn when the boss is off screen.
    public override void PostSetupContent() => NPCID.Sets.MustAlwaysDraw[ModContent.NPCType<HollowAscended>()] = true;
}
