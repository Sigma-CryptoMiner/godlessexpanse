using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// Phase one. To change the art, overwrite HollowSpawn.png (vertical strip) and set Frames and SetSize.
public class HollowSpawn : ModNPC
{
    private const int TransitionTime = 180;

    protected virtual int Frames => 1;
    protected virtual Point SetSize => new(298, 240); // hitbox in pixels
    protected virtual int Life => 1_200_000;
    protected virtual int FanSize => 7;
    protected virtual float DashSpeed => 30f;

    private ref float Timer => ref NPC.ai[0];
    private bool Transitioning => NPC.ai[1] == 1f;
    private ref float TransitionTimer => ref NPC.ai[2];
    protected Player Target => Main.player[NPC.target];

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = Frames;
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
    }

    public override void SetDefaults()
    {
        NPC.width = SetSize.X;
        NPC.height = SetSize.Y;
        NPC.lifeMax = Life;
        NPC.damage = 220;
        NPC.defense = 80;
        NPC.knockBackResist = 0f;
        NPC.aiStyle = -1;
        NPC.boss = true;
        NPC.noGravity = NPC.noTileCollide = true;
        NPC.npcSlots = 15f;
        NPC.value = Item.buyPrice(platinum: 1);
        NPC.HitSound = SoundID.NPCHit5;
        NPC.DeathSound = SoundID.NPCDeath14;
string track = Type == ModContent.NPCType<HollowAscended>() ? "HollowPhase2" : "HollowPhase1";
Music = MusicLoader.GetMusicSlot(Mod, "Content/Music/" + track);
SceneEffectPriority = SceneEffectPriority.BossHigh;
    }

    public override void AI()
    {
        NPC.TargetClosest(false);
        if (!Target.active || Target.dead)
        {
            NPC.velocity.Y -= 0.6f;
            NPC.EncourageDespawn(10);
            return;
        }

        if (Transitioning)
        {
            DoTransition();
            return;
        }

        if (Type == ModContent.NPCType<HollowSpawn>() && NPC.life < NPC.lifeMax / 2)
        {
            StartTransition();
            return;
        }

        bool ascended = Type == ModContent.NPCType<HollowAscended>();
        int t = (int)Timer % 420;
        if (t < 240)
        {
            Vector2 hover = Target.Center + new Vector2(MathF.Sin(Timer / 45f) * 450f, -340f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (hover - NPC.Center) / 20f, 0.1f);
            if (t > 45 && t % 36 == 0)
                FireFan(t % 72 == 0);
            if (t == 100 || t == 190)
                FireOrbs(ascended ? 4 : 2);
            if (ascended && t == 150)
                FireRing();
        }
        else
        {
            int dash = (t - 240) % 60;
            if (dash < 30)
                NPC.velocity *= 0.9f;
            else if (dash == 30)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * DashSpeed;
                NPC.netUpdate = true;
            }
        }

        NPC.rotation = NPC.velocity.X * 0.008f;
        Timer++;
    }

    private void Shoot(Vector2 velocity, int type)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient)
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, 80, 0f, Main.myPlayer);
    }

    // Every other fan leads the target, so running in a straight line stops working.
    private void FireFan(bool lead)
    {
        Vector2 goal = Target.Center + (lead ? Target.velocity * 30f : Vector2.Zero);
        Vector2 aim = NPC.DirectionTo(goal) * 7f;
        for (int i = 0; i < FanSize; i++)
        {
            float angle = MathHelper.Lerp(-0.7f, 0.7f, i / (float)(FanSize - 1));
            Shoot(aim.RotatedBy(angle), ModContent.ProjectileType<EntropyShard>());
        }
    }

    private void FireOrbs(int count)
    {
        for (int i = 0; i < count; i++)
            Shoot((MathHelper.TwoPi * i / count).ToRotationVector2() * 8f, ModContent.ProjectileType<EntropyOrb>());
    }

    // A ring with a three-shard gap placed off to one side of the player.
    private void FireRing()
    {
        float start = NPC.AngleTo(Target.Center) + 0.7f;
        for (int i = 3; i < 24; i++)
            Shoot((start + MathHelper.TwoPi * i / 24f).ToRotationVector2() * 6f, ModContent.ProjectileType<EntropyShard>());
    }

    private void StartTransition()
    {
        NPC.ai[1] = 1f;
        TransitionTimer = 0f;
        NPC.dontTakeDamage = true;
        NPC.netUpdate = true;
        SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
    }

    // Phase one cannot die early: a lethal hit starts the transition.
    public override bool CheckDead()
    {
        if (Type != ModContent.NPCType<HollowSpawn>())
            return true;

        NPC.life = 1;
        if (!Transitioning)
            StartTransition();
        NPC.dontTakeDamage = true;
        return false;
    }

    private void DoTransition()
    {
		Music = MusicLoader.GetMusicSlot(Mod, "Content/Music/HollowPhase2");
        NPC.dontTakeDamage = true;
        NPC.damage = 0;
        NPC.velocity *= 0.85f;
        NPC.rotation = 0f;
        TransitionTimer++;

        // Energy drawn inward.
        if (!Main.dedServ && TransitionTimer % 3 == 0)
        {
            Vector2 offset = Main.rand.NextVector2CircularEdge(180f, 180f);
            Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.PurpleTorch, -offset / 20f, 0, default, 2f);
            dust.noGravity = true;
        }

        if (TransitionTimer >= TransitionTime && Main.netMode != NetmodeID.MultiplayerClient)
            Shatter();
    }

    private void Shatter()
    {
        for (int i = 0; i < 24; i++)
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(14f, 14f),
                ModContent.ProjectileType<ShellFragment>(), 0, 0f, Main.myPlayer);

        NoxusProgress.SpawnDefeated = true;
        Vector2 ghostPosition = NPC.Center - Vector2.UnitY * 90f;
        NPC.Transform(ModContent.NPCType<HollowAscended>());
        NPC.Center = ghostPosition;
        NPC.life = NPC.lifeMax;
        NPC.ai[3] = 1f; // tells the new form to play the burst
        NPC.netUpdate = true;
        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.WorldData);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!Transitioning)
            return true;

        float progress = MathHelper.Clamp(TransitionTimer / TransitionTime, 0f, 1f);
        Texture2D shell = TextureAssets.Npc[Type].Value;
        Vector2 shake = Main.rand.NextVector2Circular(8f, 8f) * progress;
        spriteBatch.Draw(shell, NPC.Center - screenPos + shake, NPC.frame, drawColor, 0f,
            NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);

        // The phase two ghost rises out of the shell and grows more solid.
        int next = ModContent.NPCType<HollowAscended>();
        Main.instance.LoadNPC(next);
        Texture2D ghost = TextureAssets.Npc[next].Value;
        Rectangle frame = new(0, 0, ghost.Width, ghost.Height / Main.npcFrameCount[next]);
        float rise = Utils.GetLerpValue(40f, TransitionTime, TransitionTimer, true);
        spriteBatch.Draw(ghost, NPC.Center - screenPos - Vector2.UnitY * rise * 90f, frame,
            Color.White * (rise * 0.65f), 0f, frame.Size() / 2f, 0.6f + rise * 0.4f, SpriteEffects.None, 0f);
        return false;
    }

    public override void FindFrame(int frameHeight) =>
        NPC.frame.Y = (int)(Main.GameUpdateCount / 8 % (uint)Frames) * frameHeight;
}
