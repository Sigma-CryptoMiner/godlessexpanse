using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis
{
    // ai0: 0 Blood-red, 1 Acidated, 2 Noctic, 3 Waterfreeze. ai1: owner. ai2: timer.
    public class SodisClone : ModNPC
    {
        public override string Texture => SodisUtil.Path + "SodisBoss";
        private static readonly Color[] Colors = { new(200, 20, 50), new(60, 220, 40), new(135, 50, 230), new(40, 140, 240) };
        private int Kind => (int)NPC.ai[0];
        private int Timer { get => (int)NPC.ai[2]; set => NPC.ai[2] = value; }
        private int share;
        public static readonly int[] Dusts = { DustID.RedTorch, DustID.GreenTorch, DustID.PurpleTorch, DustID.IceTorch };
        private const int Cycle = 600, WarnAt = 300, FlipAt = 390;
        private bool upsideDown;
        private Player Target => Main.player[NPC.target];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 100;
            NPC.lifeMax = 500_000; // replaced with 10% of Sodis' life; large so it syncs as a full int
            NPC.defense = 150;
            NPC.HitSound = Terraria.ID.SoundID.NPCHit4;
            NPC.damage = 220;
            NPC.knockBackResist = 0f;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) { }

        public override void SendExtraAI(System.IO.BinaryWriter writer) { writer.Write(upsideDown); writer.Write(NPC.life); writer.Write(NPC.lifeMax); }
        public override void ReceiveExtraAI(System.IO.BinaryReader reader) { upsideDown = reader.ReadBoolean(); NPC.life = reader.ReadInt32(); NPC.lifeMax = reader.ReadInt32(); }

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[1]];
            if (!owner.active || owner.ModNPC is not SodisBoss boss || (boss.Phase != SodisBoss.Split && boss.Phase != SodisBoss.Clones))
            {
                if (SodisUtil.Server) { NPC.active = false; NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI); }
                return;
            }
            NPC.timeLeft = 600;
            NPC.TargetClosest();

            if (share != owner.lifeMax / 10)
            {
                share = owner.lifeMax / 10;
                NPC.lifeMax = NPC.life = share;
                NPC.netUpdate = true;
            }

            bool active = boss.Phase == SodisBoss.Clones && SodisBoss.CloneOrder[boss.Stage] == Kind;
            NPC.dontTakeDamage = !active;
            if (!active) { Wait(boss); return; }

            Timer++;
            if (Timer < 75) // step forward before attacking
            {
                NPC.noGravity = NPC.noTileCollide = true;
                NPC.velocity = (Target.Center + new Vector2(Target.direction * 340, -40) - NPC.Center) * 0.06f;
                return;
            }
            if (Timer == 75) NPC.noGravity = NPC.noTileCollide = false;
            if (Kind != 2 && NPC.Distance(Target.Center) > 1100 && SodisUtil.Server)
            {
                NPC.Center = Target.Center + new Vector2(Target.direction * 420, -120);
                NPC.netUpdate = true;
            }

            switch (Kind)
            {
                case 0: Blood(); break;
                case 1: Acid(); break;
                case 2: Noctic(); break;
                default: Waterfreeze(); break;
            }
        }

        // Burst out of Sodis, then hang in the background until it is this essence's turn.
        private void Wait(SodisBoss boss)
        {
            Timer = 0;
            NPC.noGravity = NPC.noTileCollide = true;
            int place = System.Array.IndexOf(SodisBoss.CloneOrder, Kind);
            Vector2 goal = Target.Center + new Vector2((place - 1.5f) * 220, -300);
            if (boss.Phase == SodisBoss.Split)
                goal = boss.NPC.Center + new Vector2((place - 1.5f) * 240, place is 1 or 2 ? -250 : -150);
            NPC.velocity = (goal - NPC.Center) * 0.07f;
            for (int i = 0; boss.Phase == SodisBoss.Split && boss.Timer < 110 && i < 2; i++) // strands still joining them to Sodis
                Dust.NewDustPerfect(Vector2.Lerp(boss.NPC.Center, NPC.Center, Main.rand.NextFloat()), Dusts[Kind], Vector2.Zero, 0, default, 1.8f).noGravity = true;
        }

        private void Run(float speed)
        {
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, Math.Sign(Target.Center.X - NPC.Center.X) * speed, 0.05f);
            if (NPC.collideX && NPC.velocity.Y == 0) NPC.velocity.Y = -12f;
            NPC.spriteDirection = Target.Center.X > NPC.Center.X ? 1 : -1;
        }

        private void Blood()
        {
            int t = Timer % 420;
            if (t < 260)
            {
                Run(6f);
                if (t % 8 == 0 && NPC.Distance(Target.Center) < 700)
                    SodisUtil.Shoot<ReactiveFlame>(NPC, NPC.Center, NPC.DirectionTo(Target.Center) * 7f, 230, 3);
            }
            else if (t == 260) // leap
            {
                NPC.noTileCollide = NPC.noGravity = true;
                NPC.velocity = NPC.DirectionTo(Target.Center) * 19f;
                NPC.netUpdate = true;
            }
            else if (t < 320)
            {
                if (NPC.Hitbox.Intersects(Target.Hitbox)) Timer += 320 - t; // latch
                else NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(Target.Center) * 19f, 0.08f);
            }
            else if (t < 400 && NPC.Distance(Target.Center) < 160)
            {
                NPC.Center = Target.Center - new Vector2(0, 20);
                NPC.velocity = Vector2.Zero;
                Target.AddBuff(BuffID.Confused, 180);
            }
            else
            {
                NPC.noTileCollide = NPC.noGravity = false;
                if (t == 400) NPC.velocity = new Vector2(Main.rand.NextBool() ? 10 : -10, -10);
            }
        }

        private void Acid()
        {
            Run(2.5f);
            if (!SodisUtil.Server) return;
            int minion = ModContent.NPCType<ReactiveMinion>();
            if (Timer % 420 == 60) Spawn(minion, ReactiveMinion.Shooter, 3);
            if (Timer % 420 == 270) Spawn(minion, ReactiveMinion.Healer, 3);
        }

        private void Spawn(int type, int mode, int count)
        {
            for (int i = 0; i < count; i++)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (i - 1) * 90, (int)NPC.Center.Y - 40, type, 0, mode, NPC.whoAmI);
        }

        private void Noctic()
        {
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            // Gravity flips on a fixed 10 second rhythm, and Noctic holds still while it warns you.
            int cycle = Timer % Cycle;
            bool local = Main.netMode != NetmodeID.Server && NPC.target == Main.myPlayer;
            if (local && cycle >= FlipAt) { Target.forcedGravity = 2; Target.fallStart = (int)(Target.position.Y / 16f); }
            if (cycle == WarnAt && local)
            {
                Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item29 with { Pitch = -0.4f });
                CombatText.NewText(Target.Hitbox, new Color(200, 140, 255), Language.GetTextValue("Mods.godlessexpanse.Status.GravityFlip"), true);
            }
            if (cycle == FlipAt) // a wide floor overhead that moves with you
                SodisUtil.Shoot<TempBlock>(NPC, Target.Center - new Vector2(0, 260), Vector2.Zero, 0, 1);
            if (cycle >= WarnAt && cycle < FlipAt + 45) { NPC.velocity = Vector2.Zero; return; }

            int t = Timer % 60;
            if (t == 1 && SodisUtil.Server)
            {
                bool behind = Main.rand.NextBool(4);
                float side = behind ? -Target.direction : (Main.rand.NextBool() ? 1 : -1);
                NPC.Center = Target.Center + new Vector2(side * 380, behind ? 0 : -Main.rand.Next(0, 260));
                NPC.velocity = Vector2.Zero;
                upsideDown = Main.rand.NextBool(5);
                NPC.netUpdate = true;

                if (!Collision.SolidCollision(NPC.BottomLeft, NPC.width, 80))
                    SodisUtil.Shoot<TempBlock>(NPC, NPC.Bottom + new Vector2(0, 8), Vector2.Zero, 0);
                if (behind)
                    SodisUtil.Shoot<TempBlock>(NPC, Target.Bottom + new Vector2(0, 24), Vector2.Zero, 0);
            }

            if (t == 18)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * 17f;
                NPC.spriteDirection = Math.Sign(NPC.velocity.X) >= 0 ? 1 : -1;
            }
            if (Timer % 90 == 45)
                SodisUtil.Shoot<ErraticBolt>(NPC, NPC.Center, NPC.DirectionTo(Target.Center) * 11f, 250);
        }

        private void Waterfreeze()
        {
            Run(3f);
            if (Timer % 75 == 0 && SodisUtil.Server)
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 vel = new Vector2((Target.Center.X - NPC.Center.X) / 55f + i * 1.5f, -8f);
                    SodisUtil.Shoot<WaterfreezeDart>(NPC, NPC.Top, vel, 230);
                }
            if (Timer % 300 == 150)
                SodisUtil.Shoot<WaterfreezeMissile>(NPC, NPC.Center, NPC.DirectionTo(Target.Center) * 3f, 340);
        }

        private void DrawFlipWarning(SpriteBatch spriteBatch, Vector2 screenPos, float progress)
        {
            Vector2 center = Target.Center - screenPos;
            void Box(float x, float y, float w, float h) =>
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x, (int)y, (int)w, (int)h), new Rectangle(0, 0, 1, 1), new Color(210, 160, 255));
            foreach (int side in new[] { -1, 1 })
            {
                Vector2 tip = center + new Vector2(side * 52, -30 - progress * 20);
                for (int row = 0; row < 14; row++) Box(tip.X - row - 1, tip.Y + row, row * 2 + 2, 1);
                Box(tip.X - 5, tip.Y + 14, 10, 20);
            }
            Box(center.X - 40 * (1 - progress), center.Y - 56, 80 * (1 - progress), 6);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !NPC.dontTakeDamage && Timer >= 75;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (upsideDown) flip |= SpriteEffects.FlipVertically;
            Color c = Colors[Kind] * (NPC.dontTakeDamage ? 0.45f : 1f);
            int cycle = Timer % Cycle;
            if (Kind == 2 && cycle >= WarnAt && cycle < FlipAt && NPC.target == Main.myPlayer)
                DrawFlipWarning(spriteBatch, screenPos, (cycle - WarnAt) / (float)(FlipAt - WarnAt));
            for (int i = 0; i < 4; i++)
                spriteBatch.Draw(tex, NPC.Center - screenPos + (MathHelper.PiOver2 * i).ToRotationVector2() * 3, null, c * 0.5f, 0f, tex.Size() / 2, NPC.scale, flip, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(c, Color.White, 0.3f), 0f, tex.Size() / 2, NPC.scale, flip, 0f);
            return false;
        }
    }

    // ai0: mode. ai1: the Acidated clone (healers only). ai2: timer.
    public class ReactiveMinion : ModNPC
    {
        public const int Chaser = 0, Shooter = 1, Healer = 2;
        public override string Texture => SodisUtil.Path + "ReactiveMinion";
        private int Mode => (int)NPC.ai[0];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4; // one frame per essence colour
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void FindFrame(int frameHeight) => NPC.frame.Y = NPC.whoAmI % 4 * frameHeight;

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 52;
            NPC.lifeMax = 15000;
            NPC.defense = 80;
            NPC.damage = 120;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.knockBackResist = 0.2f;
            NPC.HitSound = Terraria.ID.SoundID.NPCHit4;
            NPC.DeathSound = Terraria.ID.SoundID.NPCDeath14;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            int t = (int)++NPC.ai[2];
            int lifetime = Mode == Shooter ? 600 : Mode == Healer ? 300 : 900;
            NPC.dontTakeDamage = Mode == Shooter;
            NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;

            Vector2 goal = target.Center + (Mode == Chaser ? Vector2.Zero : new Vector2((NPC.whoAmI % 3 - 1) * 320, -240));
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * Math.Min(7f, NPC.Distance(goal) / 20f), 0.04f);

            if (Mode == Shooter && t % 90 == 0)
                SodisUtil.Shoot<ReactiveLaser>(NPC, NPC.Center, NPC.DirectionTo(target.Center) * 6f, 220);

            if (Mode == Healer && t % 60 == 0)
            {
                NPC boss = Main.npc[(int)NPC.ai[1]];
                if (boss.active && boss.ModNPC is SodisClone)
                {
                    int amount = Math.Min(boss.lifeMax / 80, boss.lifeMax - boss.life);
                    if (amount > 0 && SodisUtil.Server) { boss.life += amount; boss.HealEffect(amount); boss.netUpdate = true; }
                    for (int i = 0; i < 20; i++)
                        Dust.NewDustPerfect(Vector2.Lerp(NPC.Center, boss.Center, i / 20f), DustID.GreenTorch, Vector2.Zero).noGravity = true;
                }
            }

            int owner = NPC.FindFirstNPC(ModContent.NPCType<SodisBoss>());
            if ((t >= lifetime || owner < 0 || Main.npc[owner].ai[0] >= SodisBoss.Desperation) && SodisUtil.Server)
            {
                NPC.active = false;
                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (Mode == Chaser)
            {
                Texture2D orb = TextureAssets.Npc[Type].Value;
                spriteBatch.Draw(orb, NPC.Center - screenPos, NPC.frame, Color.White, 0f, NPC.frame.Size() / 2, 1f, flip, 0f);
            }
            else // the Acidated clone's copies still look like small Sodis
            {
                Texture2D tex = ModContent.Request<Texture2D>(SodisUtil.Path + "SodisBoss").Value;
                SpriteEffects copyFlip = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                spriteBatch.Draw(tex, NPC.Center - screenPos, null, new Color(110, 255, 90), 0f, tex.Size() / 2, 0.45f, copyFlip, 0f);
            }
            return false;
        }
    }
}
