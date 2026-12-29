using CalamityMod;
using Terraria.GameContent.ItemDropRules;
using godlessexpanse.Content.Bosses.Doomsayer;
using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis
{
    [AutoloadBossHead]
    public class SodisBoss : ModNPC
    {
        public override string Texture => SodisUtil.Path + "SodisBoss";
        public override string BossHeadTexture => SodisUtil.Path + "SodisBoss_Head_Boss";

        public const int Clones = 4, Heal = 5, Split = 7, Desperation = 8, Dying = 9;
        public const int SplitTime = 150, DesperationTime = 1800, BoomTime = 90;
        public const float RingRadius = 640f;
        // Blue, red, green, purple (indices into the clone kinds).
        public static readonly int[] CloneOrder = { 3, 0, 1, 2 };
        public int Stage => Count;
        public int Phase { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
        private int Attack { get => (int)NPC.ai[1]; set => NPC.ai[1] = value; }
        public int Timer { get => (int)NPC.ai[2]; set => NPC.ai[2] = value; }
        private int Count { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
        

        public const float CeilingHeight = 50 * 16; // 100 blocks above Sodis
        public float CeilingY { get; private set; }

        // Glides after Sodis rather than snapping, so jumps and teleports can't drop it onto the player.
        private void MoveCeiling()
        {
            float goal = NPC.Center.Y - CeilingHeight;
            if (CeilingY == 0f) CeilingY = goal;
            CeilingY += MathHelper.Clamp((goal - CeilingY) * 0.05f, -5f, 5f);
        }
        private Player Target => Main.player[NPC.target];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            NPC.width = 90;
            NPC.height = 110;
            NPC.lifeMax = 3_000_000;
            NPC.defense = 150;
            NPC.damage = 260; // contact damage in Normal; vanilla scales it for Expert and Master
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.lavaImmune = true;
            NPC.npcSlots = 20f;
            NPC.value = Item.buyPrice(platinum: 5);
            NPC.HitSound = Terraria.ID.SoundID.NPCHit4;
            NPC.DeathSound = Terraria.ID.SoundID.NPCDeath14;
            if (!Main.dedServ)
            {
                Music = MusicLoader.MusicExists(Mod, "Content/Music/SodisMusic")
                    ? MusicLoader.GetMusicSlot(Mod, "Content/Music/SodisMusic")
                    : MusicID.Boss3; // fallback if the .ogg is missing
                SceneEffectPriority = SceneEffectPriority.BossHigh;
            }
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
            NPC.lifeMax = (int)(NPC.lifeMax * 0.8f * balance * bossAdjustment);

        public override void SendExtraAI(BinaryWriter writer) { writer.Write(NPC.dontTakeDamage); writer.Write(CeilingY); }
        public override void ReceiveExtraAI(BinaryReader reader) { NPC.dontTakeDamage = reader.ReadBoolean(); CeilingY = reader.ReadSingle(); }

        private void SetPhase(int phase)
        {
            Phase = phase;
            Attack = Timer = Count = 0;
            NPC.noGravity = NPC.noTileCollide = false;
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            if (Phase == 0) SetPhase(1);
            MoveCeiling();
            if (!NPC.HasValidTarget) NPC.TargetClosest();
            if (Phase == Dying && SodisUtil.Server && !NPC.HasValidTarget)
            {
                Finish(); // the fight is already won, so it still drops loot
                return;
            }
            if (!NPC.HasValidTarget)
            {
                NPC.noTileCollide = true;
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(30);
                return;
            }

            float life = NPC.life / (float)NPC.lifeMax;
            if (Phase == 1 && life <= 0.6f) SetPhase(2);
            else if (Phase == 2 && life <= 0.3f) SetPhase(3);
            else if (Phase == 3 && life <= 0.15f) SetPhase(Heal);

            NPC.spriteDirection = Target.Center.X > NPC.Center.X ? 1 : -1;
            Timer++;

            // Keep the fight together if the player flies far away.
            if (Phase < Clones && NPC.Distance(Target.Center) > 1800f && SodisUtil.Server)
                Teleport(Target.Center + new Vector2(Target.direction * 500, -200));

            switch (Phase)
            {
                case 1: PhaseOne(); break;
                case 2: PhaseTwo(); break;
                case 3: PhaseThree(); break;
                case Clones: CloneFights(); break;
                case Heal: Healing(); break;
                case Split: Splitting(); break;
                case Desperation: LastStand(); break;
                case Dying: Death(); break;
            }
        }

        private void Next()
        {
            Attack = (Attack + 1) % 4;
            Timer = Count = 0;
            NPC.netUpdate = true;
        }

        private void Walk(float speed)
        {
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, speed, 0.08f);
            Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
            if (NPC.collideX && NPC.velocity.Y == 0) NPC.velocity.Y = -12f;
        }

        private float Away => NPC.Center.X < Target.Center.X ? -1f : 1f;

        private void Teleport(Vector2 to)
        {
            for (int i = 0; i < 30; i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WhiteTorch);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            NPC.netUpdate = true;
        }

        private void DropFlames(int every)
        {
            if (Timer % every == 0)
                SodisUtil.Shoot<ReactiveFlame>(NPC, NPC.Bottom - new Vector2(0, 14), Vector2.Zero, 240);
        }

        private Vector2 Mouth => NPC.Center + new Vector2(NPC.spriteDirection * 40, -40);
        private Vector2 Aim(float speed) => Mouth.DirectionTo(Target.Center) * speed;

        private void PhaseOne()
        {
            switch (Attack)
            {
                case 0: // flee
                    Walk(Away * 11f);
                    DropFlames(6);
                    if (Timer > 240) Next();
                    break;
                case 1: // five high jumps
                    if (NPC.velocity.Y == 0)
                    {
                        NPC.velocity.X *= 0.7f;
                        if (Count > 0 && NPC.localAI[0] == 1)
                        {
                            NPC.localAI[0] = 0;
                            Timer = 0;
                            SodisUtil.Shoot<SodisShockwave>(NPC, NPC.Bottom - new Vector2(0, 45), new Vector2(9, 0), 280);
                            SodisUtil.Shoot<SodisShockwave>(NPC, NPC.Bottom - new Vector2(0, 45), new Vector2(-9, 0), 280);
                        }
                        if (Timer > 45)
                        {
                            if (Count >= 5) { Next(); break; }
                            Count++;
                            Timer = 0;
                            NPC.localAI[0] = 1;
                            NPC.velocity = new Vector2(MathHelper.Clamp((Target.Center.X - NPC.Center.X) / 60f, -12f, 12f), -17f);
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 2: // 14 stars
                    Walk(0);
                    if (Timer > 30 && Timer % 6 == 0 && Count < 14)
                    {
                        Count++;
                        SodisUtil.Shoot<ReactiveStar>(NPC, NPC.Center, new Vector2(0, -10).RotatedBy((Count - 7.5f) * 0.22f), 250);
                    }
                    if (Timer > 260) Next();
                    break;
                default: // wheel
                    Walk(0);
                    if (Timer == 30) SodisUtil.Shoot<ReactiveWheel>(NPC, NPC.Center - new Vector2(0, 220), Vector2.Zero, 260);
                    if (Timer > 280) Next();
                    break;
            }
        }

        private void PhaseTwo()
        {
            switch (Attack)
            {
                case 0:
                    Walk(0);
                    if (Timer == 40) SodisUtil.Shoot<MinionOrb>(NPC, NPC.Top, new Vector2(0, -12), 260);
                    if (Timer > 200) Next();
                    break;
                case 1: // three telegraphed charges
                    NPC.noGravity = NPC.noTileCollide = Timer > 35 && Timer < 80;
                    if (Timer <= 35) { NPC.velocity *= 0.9f; Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.RedTorch); }
                    else if (Timer == 36) { NPC.velocity = NPC.DirectionTo(Target.Center) * 24f; NPC.netUpdate = true; }
                    else if (Timer >= 80)
                    {
                        NPC.noTileCollide = false;
                        NPC.velocity.X *= 0.85f;
                        if (++Count >= 3) Next(); else Timer = 0;
                    }
                    break;
                case 2: // giant orb
                    Walk(0);
                    if (Timer < 90)
                        Dust.NewDustPerfect(Mouth + Main.rand.NextVector2Circular(120, 120), DustID.WhiteTorch, Vector2.Zero).noGravity = true;
                    if (Timer == 90) SodisUtil.Shoot<GiantReactiveOrb>(NPC, Mouth, Aim(6f), 320);
                    if (Timer > 260) Next();
                    break;
                default: // crawl and spit
                    Walk(-Away * 2f);
                    if (Timer > 40 && Timer % 9 == 0)
                        SodisUtil.Shoot<ReactiveLaser>(NPC, Mouth, Aim(8f).RotatedByRandom(0.12f), 250);
                    if (Timer > 300) Next();
                    break;
            }
        }

        private void PhaseThree()
        {
            switch (Attack)
            {
                case 0:
                    Walk(0);
                    if (Timer % 60 == 30 && Count++ < 3)
                        for (int i = 0; i < 4; i++)
                            SodisUtil.Shoot<WaveOrb>(NPC, Mouth, Aim(4.5f).RotatedBy((i - 1.5f) * 0.4f), 270, i % 2 == 0 ? 1 : -1);
                    if (Timer > 300) Next();
                    break;
                case 1:
                    Walk(0);
                    if (Timer % 40 == 0 && SodisUtil.Server)
                    {
                        if (NPC.CountNPCS(ModContent.NPCType<ReactiveMinion>()) < 10)
                            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<ReactiveMinion>());
                        float side = Main.rand.NextBool() ? 1 : -1;
                        Teleport(Target.Center + new Vector2(side * Main.rand.Next(300, 520), -Main.rand.Next(80, 300)));
                    }
                    if (Timer > 250) Next();
                    break;
                case 2: // flame rain
                    Walk(Away * 4f);
                    if (Timer % 4 == 0 && SodisUtil.Server)
                        SodisUtil.Shoot<ReactiveFlame>(NPC, Target.Center + new Vector2(Main.rand.Next(-800, 800), -650), new Vector2(Main.rand.NextFloat(-1, 1), 4), 240, 1);
                    if (Timer > 300) Next();
                    break;
                default: // wall that bursts after 5 s
                    Walk(0);
                    if (Timer == 30)
                    {
                        float x = Target.Center.X + Target.direction * 360;
                        for (int i = -12; i <= 12; i++)
                            SodisUtil.Shoot<ReactiveFlame>(NPC, new Vector2(x, Target.Center.Y + i * 40), Vector2.Zero, 250, 2);
                    }
                    if (Timer > 420) Next();
                    break;
            }
        }

        private void Healing()
        {
            Walk(0);
            NPC.dontTakeDamage = true;
            if (Timer == 1) Clear();
            int goal = (int)(NPC.lifeMax * 0.45f);
            NPC.life = Math.Min(goal, NPC.life + NPC.lifeMax / 600 + 1);
            if (Timer % 20 == 0) NPC.HealEffect(NPC.lifeMax / 30, false);
            if (NPC.life >= goal && SodisUtil.Server) SetPhase(Split);
        }

        // Sodis shudders while the four essences tear their way out of him.
        private void Splitting()
        {
            NPC.dontTakeDamage = true;
            NPC.velocity.X = 0;
            if (Timer < 50)
                for (int i = 0; i < 4; i++)
                    Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(90, 90), SodisClone.Dusts[i], Vector2.Zero, 0, default, 2f).noGravity = true;
            if (Timer == 50)
            {
                Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Roar, NPC.Center);
                if (SodisUtil.Server)
                    for (int i = 0; i < 4; i++)
                        NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Bottom.Y, ModContent.NPCType<SodisClone>(), 0, i, NPC.whoAmI);
            }
            if (Timer >= SplitTime && SodisUtil.Server) SetPhase(Clones);
        }

        // Sodis is gone while his essences fight. His life bar is the sum of what they have left.
        private void CloneFights()
        {
            NPC.dontTakeDamage = true;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.velocity = Vector2.Zero;
            if (!SodisUtil.Server) return;

            NPC clone = null;
            foreach (NPC other in Main.ActiveNPCs)
                if (other.type == ModContent.NPCType<SodisClone>() && (int)other.ai[1] == NPC.whoAmI && (int)other.ai[0] == CloneOrder[Count])
                    clone = other;

            if (clone == null)
            {
                Clear();
                if (Count >= 3)
                {
                    NPC.life = (int)(NPC.lifeMax * 0.05f);
                    NPC.Center = Target.Center - new Vector2(0, 120);
                    SetPhase(Desperation);
                }
                else { Count++; Timer = 0; NPC.netUpdate = true; }
                return;
            }

            NPC.Center = clone.Center; // keeps the lightning ceiling over the fight
            int share = NPC.lifeMax / 10;
            int remaining = Timer < 30 ? share : Math.Min(share, clone.life);
            int life = (int)(NPC.lifeMax * 0.05f) + (3 - Count) * share + remaining;
            if (life != NPC.life && Timer % 6 == 0) { NPC.life = life; NPC.netUpdate = true; }
        }

        // Invulnerable. Two portals circle him, firing while his life drains away.
        private void LastStand()
        {
            NPC.dontTakeDamage = true;
            NPC.velocity = Vector2.Zero;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.life = Math.Max(1, (int)(NPC.lifeMax * 0.05f * (1f - Timer / (float)DesperationTime)));

            if (Timer > 90 && Timer % 6 == 0)
                for (int i = 0; i < 2; i++)
                {
                    Vector2 from = NPC.Center + PortalAngle(i).ToRotationVector2() * RingRadius;
                    // The aim swings side to side, so the streams spiral and no spot stays safe.
                    SodisUtil.Shoot<FastOrb>(NPC, from, from.DirectionTo(NPC.Center).RotatedBy(0.35f * (float)Math.Sin(Timer * 0.021f)) * 14f, 260);
                }

            if (Timer >= DesperationTime && SodisUtil.Server) { Clear(); SetPhase(Dying); }
        }

        public float PortalAngle(int i) => Timer * 0.025f + i * MathHelper.Pi;

        private void Death()
        {
            NPC.dontTakeDamage = true;
            NPC.velocity = Vector2.Zero;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.life = 1;
            if (Timer < BoomTime)
                Dust.NewDustPerfect(NPC.Center, SodisClone.Dusts[Timer / 4 % 4], Main.rand.NextVector2Unit() * (4f + Timer / 8f), 0, default, 2.4f).noGravity = true;
            if (Timer == BoomTime)
            {
                Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item122 with { Volume = 1.6f }, NPC.Center);
                for (int i = 0; i < 400; i++)
                    Dust.NewDustPerfect(NPC.Center, SodisClone.Dusts[i % 4], Main.rand.NextVector2Circular(28, 28), 0, default, 3f).noGravity = true;
            }
            if (Timer >= SplitTime && SodisUtil.Server) Finish();
        }

        private void Clear()
        {
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.ModProjectile is SodisProj) p.active = false;
            if (!SodisUtil.Server) return;
            foreach (NPC other in Main.ActiveNPCs)
                if (other.type == ModContent.NPCType<ReactiveMinion>())
                {
                    other.active = false;
                    NetMessage.SendData(MessageID.SyncNPC, number: other.whoAmI);
                }
        }

        private bool finished;

        private void Finish()
        {
            finished = true;
            NPC.dontTakeDamage = false;
            if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            NPC.StrikeInstantKill();
        }

        // No damage burst can skip a phase.
        public override bool CheckDead()
        {
            if (finished || (Phase == Dying && Timer >= SplitTime)) return true;
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            if (Phase < Clones) SetPhase(Heal);
            return false;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Phase < Clones;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SodisTreasureBag>()));

            var normalOnly = new LeadingConditionRule(new Conditions.NotExpert());
            foreach (IItemDropRule rule in SodisLoot.Materials())
                normalOnly.OnSuccess(rule);
            npcLoot.Add(normalOnly);

            // Separate from the bag, in every difficulty.
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<LoreSodis>()));
        }

        public override void OnKill() => NPC.SetEventFlagCleared(ref SodisWorld.downedSodis, -1);

        public override void BossLoot(ref int potionType) => potionType = ItemID.SuperHealingPotion;

        public override void FindFrame(int frameHeight) => NPC.frame.Y = 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Phase == Clones || (Phase == Split && Timer > 50) || (Phase == Dying && Timer >= BoomTime)) return false;
            Texture2D tex = TextureAssets.Npc[Type].Value;
            SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 offset = new Vector2(0, NPC.gfxOffY) - screenPos;
            if (Phase == Split || Phase == Dying) offset += Main.rand.NextVector2Circular(6, 6);
            for (int i = NPC.oldPos.Length - 1; i > 0; i -= 2)
                spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2 + offset, null, Color.White * 0.15f, 0f, tex.Size() / 2, NPC.scale, flip, 0f);
            spriteBatch.Draw(tex, NPC.Center + offset, null, Color.Lerp(drawColor, Color.White, 0.35f), NPC.rotation, tex.Size() / 2, NPC.scale, flip, 0f);
            return false;
        }
    }
}
