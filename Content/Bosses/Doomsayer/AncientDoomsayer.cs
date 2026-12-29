using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Doomsayer;

public enum Attack { Fireballs, Sigils, ScreenEdges, Lightning, IceRing }

[AutoloadBossHead]
public class AncientDoomsayer : ModNPC
{
    public const int Frames = 11;
    public const int Size = 2;
    private const int BaseLife = 500_000;

    public Attack State => (Attack)(int)NPC.ai[0];
    public int Timer => (int)NPC.ai[1];
    // Where the player stood when the current attack began.
    public Vector2 Anchor => new(NPC.ai[2], NPC.ai[3]);
    public Vector2 Head => NPC.Center - Vector2.UnitY * 28f * Size;
    private Player Target => Main.player[NPC.target];
    private bool spawnedClones;

    private static int Length(Attack attack) => attack switch
    {
        Attack.Fireballs => 240,
        Attack.Sigils => 420,
        Attack.ScreenEdges => 480,
        Attack.Lightning => 480,
        _ => 420
    };

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = Frames;
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
    }

    public override void SetDefaults()
    {
        NPC.width = 52 * Size;
        NPC.height = 98 * Size;
        NPC.lifeMax = BaseLife;
        NPC.damage = 130;
        NPC.defense = 30;
        NPC.knockBackResist = 0f;
        NPC.aiStyle = -1;
        NPC.boss = true;
        NPC.noGravity = NPC.noTileCollide = true;
        NPC.npcSlots = 15f;
        NPC.value = Item.buyPrice(platinum: 1);
        NPC.HitSound = SoundID.NPCHit55;
        NPC.DeathSound = SoundID.NPCDeath59;
        Music = MusicLoader.GetMusicSlot(Mod, "Content/Music/AncientDoomsayer");
        SceneEffectPriority = SceneEffectPriority.BossHigh;
    }

    // Replaces the automatic x2 (Expert) and x3 (Master) health scaling.
    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {
        float difficulty = Main.masterMode ? 1.6f : Main.expertMode ? 1.3f : 1f;
        NPC.lifeMax = (int)(BaseLife * difficulty * balance);
    }

    public override void AI()
    {
        bool server = Main.netMode != NetmodeID.MultiplayerClient;
        NPC.TargetClosest();
        if (!Target.active || Target.dead)
        {
            NPC.velocity.Y -= 0.5f;
            NPC.EncourageDespawn(10);
            return;
        }

        if (server && !spawnedClones)
        {
            spawnedClones = true;
            for (int i = 0; i < 3; i++)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
                    ModContent.NPCType<DoomsayerClone>(), NPC.whoAmI + 1, NPC.whoAmI, i);
        }

        NPC.ai[1]++;
        if (Timer >= Length(State) || (NPC.ai[2] == 0f && NPC.ai[3] == 0f))
        {
            if (Timer >= Length(State))
                NPC.ai[0] = (NPC.ai[0] + 1) % 5;
            NPC.ai[1] = 0f;
            NPC.ai[2] = Target.Center.X;
            NPC.ai[3] = Target.Center.Y;
            NPC.netUpdate = true;
        }

        switch (State)
        {
            case Attack.Fireballs:
                Float(Target.Center + new Vector2(MathF.Sin(Timer / 40f) * 350f, -280f));
                if (Timer % 30 == 29)
                    Fireball(3, 0.25f);
                break;

            case Attack.Sigils:
                Float(Target.Center + new Vector2(0f, -300f));
                if (server && Timer % 140 == 20)
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Head, Vector2.Zero,
                            ModContent.ProjectileType<DoomsayerBossProjectile>(), 58, 0f, Main.myPlayer, NPC.whoAmI, i);
                break;

            case Attack.ScreenEdges:
                // Locked to the bottom edge of the screen.
                NPC.velocity = Vector2.Zero;
                NPC.Center = Vector2.Lerp(NPC.Center, Target.Center + new Vector2(0f, 440f), 0.12f);
                if (Timer > 60 && Timer % 80 == 0)
                    Light(NPC, Head, Target);
                break;

            case Attack.Lightning:
                // Locked to the top middle of the screen; eases in, then holds there.
                NPC.velocity = Vector2.Zero;
                NPC.Center = Vector2.Lerp(NPC.Center, Target.Center - Vector2.UnitY * 390f,
                    MathHelper.Lerp(0.08f, 1f, Utils.GetLerpValue(0f, 60f, Timer, true)));
                if (Timer > 60 && Timer % 45 == 0)
                    Fireball(1, 0f);
                break;

            case Attack.IceRing:
                Float(Target.Center - Vector2.UnitY * 440f);
                break;
        }
    }

    private void Float(Vector2 goal) => NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) / 18f, 0.12f);

    private void Fireball(int count, float spread)
    {
        SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;
        Vector2 aim = (Target.Center - Head).SafeNormalize(Vector2.UnitY) * 9f;
        for (int i = 0; i < count; i++)
            Projectile.NewProjectile(NPC.GetSource_FromAI(), Head, aim.RotatedBy((i - (count - 1) / 2f) * spread),
                ProjectileID.CultistBossFireBall, 52, 0f, Main.myPlayer);
    }

    public static void Light(NPC source, Vector2 from, Player target)
    {
        SoundEngine.PlaySound(SoundID.Item8, from);
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;
        Vector2 aim = (target.Center - from).SafeNormalize(Vector2.UnitY) * 3f;
        for (int i = -1; i <= 1; i++)
            Projectile.NewProjectile(source.GetSource_FromAI(), from, aim.RotatedBy(i * 0.35f),
                ModContent.ProjectileType<DoomLight>(), 50, 0f, Main.myPlayer);
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot) =>
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MaskShard>(), 1, 15, 20));

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center - screenPos, NPC.frame, drawColor, 0f,
            NPC.frame.Size() / 2f, Size, SpriteEffects.None, 0f);
        return false;
    }

    public override void FindFrame(int frameHeight) =>
        NPC.frame.Y = (int)(Main.GameUpdateCount / 6 % Frames) * frameHeight;
}

// Decoys: they soak homing weapons and can never die.
public class DoomsayerClone : ModNPC
{
    public override string Texture => "godlessexpanse/Content/Bosses/Doomsayer/AncientDoomsayer";

    public override void SetStaticDefaults() => Main.npcFrameCount[Type] = AncientDoomsayer.Frames;

    public override void SetDefaults()
    {
        NPC.width = 52;
        NPC.height = 98;
        NPC.lifeMax = 1_000_000;
        NPC.defense = 9999;
        NPC.damage = 0;
        NPC.knockBackResist = 0f;
        NPC.aiStyle = -1;
        NPC.noGravity = NPC.noTileCollide = true;
        NPC.HitSound = SoundID.NPCHit55;
    }

    public override bool CheckActive() => false;

    public override bool CheckDead()
    {
        NPC.life = NPC.lifeMax;
        return false;
    }

    public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) => modifiers.SetMaxDamage(1);

    // A clone that is hit fades out briefly, so homing weapons can reach the real one.
    public override void HitEffect(NPC.HitInfo hit) => NPC.localAI[0] = 120f;

    public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

    public override void AI()
    {
        NPC owner = Main.npc[(int)NPC.ai[0]];
        if (!owner.active || owner.ModNPC is not AncientDoomsayer boss)
        {
            NPC.active = false;
            return;
        }

        NPC.life = NPC.lifeMax;
        NPC.target = owner.target;
        if (NPC.localAI[0] > 0f)
            NPC.localAI[0]--;
        NPC.dontTakeDamage = NPC.localAI[0] > 0f;
        Player player = Main.player[NPC.target];
        int index = (int)NPC.ai[1], t = boss.Timer;
        bool server = Main.netMode != NetmodeID.MultiplayerClient;
        float third = MathHelper.TwoPi * index / 3f;

        // Default: a triangle orbiting the boss.
        Vector2 goal = owner.Center + (Main.GameUpdateCount * 0.025f + third).ToRotationVector2() * 220f;
        float follow = 0.2f;

        switch (boss.State)
        {
            case Attack.ScreenEdges:
                // Top, left and right edges of the screen.
                Vector2[] edges = { new(0f, -440f), new(-820f, 0f), new(820f, 0f) };
                goal = player.Center + edges[index];
                follow = 0.12f;
                if (t > 60 && (t + 20 * (index + 1)) % 80 == 0)
                    AncientDoomsayer.Light(NPC, NPC.Center, player);
                break;

            case Attack.Lightning:
                // Slide along the top of the screen, hold still, then strike.
                int cycle = t / 80;
                float Offset(int c) => (index - 1) * 520f + MathF.Sin(c * 2.4f + index) * 260f;
                float move = Utils.GetLerpValue(0f, 45f, t % 80, true);
                // Horizontal position freezes before the strike so it can be dodged.
                float x = t % 80 <= 45
                    ? MathHelper.Lerp(NPC.Center.X, player.Center.X + MathHelper.Lerp(Offset(cycle - 1), Offset(cycle), move),
                        t < 45 ? 0.12f : 0.5f)
                    : NPC.Center.X;
                float y = MathHelper.Lerp(NPC.Center.Y, player.Center.Y - 480f,
                    MathHelper.Lerp(0.08f, 1f, Utils.GetLerpValue(0f, 60f, t, true)));
                goal = new Vector2(x, y);
                follow = 1f;
                if (t > 80 && t % 80 == 60)
                {
                    SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                    if (server)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.UnitY * 7f,
                            ProjectileID.CultistBossLightningOrbArc, 58, 0f, Main.myPlayer,
                            MathHelper.PiOver2, Main.rand.Next(100));
                }
                break;

            case Attack.IceRing:
                // Orbit the player and burst shards in hexagons.
                goal = player.Center + (t * 0.012f + third).ToRotationVector2() * 450f;
                follow = 0.1f;
                if (t > 60 && (t + index * 30) % 90 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                    if (server)
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 direction = (MathHelper.TwoPi * i / 6f).ToRotationVector2();
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + direction * 30f, direction,
                                ModContent.ProjectileType<DoomIceShard>(), 50, 0f, Main.myPlayer);
                        }
                }
                break;
        }

        NPC.Center = Vector2.Lerp(NPC.Center, goal, follow);
        NPC.velocity = Vector2.Zero;
    }

    public override void FindFrame(int frameHeight) =>
        NPC.frame.Y = (int)(Main.GameUpdateCount / 6 % AncientDoomsayer.Frames) * frameHeight;

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center - screenPos, NPC.frame, drawColor * (NPC.dontTakeDamage ? 0.25f : 0.5f), 0f,
            NPC.frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
        return false;
    }
}
