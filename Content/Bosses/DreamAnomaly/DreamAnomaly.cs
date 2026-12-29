using godlessexpanse.Content.Bosses.Doomsayer;
using System;
using CalamityMod.UI;
using godlessexpanse.Content.Items.DreamWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Stats = godlessexpanse.Content.Bosses.DreamAnomaly.DreamAnomalyStats;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    [AutoloadBossHead]
    public partial class DreamAnomaly : ModNPC
    {
        private const string Folder = "Content/Bosses/DreamAnomaly/";
        internal const float DrawScale = 0.5f; // Art is 2x its in-game size

        private enum Attack { Intro, Dash, DiamondWall, Ring, Desperation, Dying }

        private Attack State
        {
            get => (Attack)(int)NPC.ai[0];
            set => NPC.ai[0] = (float)value;
        }
        private ref float Timer => ref NPC.ai[1];
        private ref float Counter => ref NPC.ai[2];
        private ref float Side => ref NPC.ai[3];

        // Cosmetic only: deliberately separate from the combat state above.
        private static readonly string[] Names =
        {
            "Dream", "Dream Anomaly", "The Angel", "Anomaly",
            "My first boss!", "A Bird", "Hello!", "Something",
            ".!.!.", "DreamBossEntity.cs", "NULL", "undefined", "Missing Texture",
            "Instance 0", "Whoops!", "EntityNotFound",
            "It Sees You", "Still Dreaming?", "Wake Up", "Don't Look Away"
        };
        private string shownName = "Dream Anomaly";
        private int nameTimer = 180;

        public bool IsWallAttack => State == Attack.DiamondWall;

        public override void Load()
        {
            MusicLoader.AddMusic(Mod, Folder + "dreammusic");
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 110;
            NPC.height = 170;
            NPC.lifeMax = Stats.LifeMax;
            NPC.damage = Stats.ContactDamage;
            NPC.defense = Stats.Defense;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath6;
            SceneEffectPriority = SceneEffectPriority.BossHigh;

            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, Folder + "dreammusic");
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.8f * balance * bossAdjustment);
        }

        // No biome or spawn information here on purpose: the summon is a secret.
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.godlessexpanse.Bestiary.DreamAnomaly"));
        }

        public override void AI()
        {
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("godlessexpanse/" + Folder + "dreamspawn"));
            }

            UpdateName();

            // Once started, the death animation plays out even if every player dies
            if (State == Attack.Dying)
            {
                DoDying();
                return;
            }

            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                ClearHazards();
                NPC.damage = 0;
                NPC.velocity.Y -= 0.6f;
                NPC.EncourageDespawn(30);
                return;
            }

            NPC.damage = 0; // Harmless unless dashing
            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.008f, -0.3f, 0.3f);
            Timer++;

            if (State != Attack.Desperation && NPC.life <= NPC.lifeMax * Stats.DesperationTrigger)
                StartDesperation();

            switch (State)
            {
                case Attack.Intro:
                    FlyTo(player.Center + new Vector2(0f, -280f), 18f, 0.08f);
                    if (Timer >= 120)
                        ChangeState(Attack.Dash);
                    break;
                case Attack.Dash:
                    DoDashes(player);
                    break;
                case Attack.DiamondWall:
                    DoDiamondWall(player);
                    break;
                case Attack.Ring:
                    DoRing(player);
                    break;
                case Attack.Desperation:
                    DoDesperation(player);
                    break;
            }
        }

        private void ChangeState(Attack next)
        {
            State = next;
            Timer = 0;
            Counter = 0;
            Side = 0;
            NPC.netUpdate = true;
        }

        private void FlyTo(Vector2 destination, float maxSpeed, float inertia)
        {
            Vector2 wanted = (destination - NPC.Center) * 0.12f;
            if (wanted.Length() > maxSpeed)
                wanted = Vector2.Normalize(wanted) * maxSpeed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, wanted, inertia * 2f);
        }

        private void DoDashes(Player player)
        {
            if (Side == 0)
                Side = NPC.Center.X < player.Center.X ? -1 : 1;

            // Dash 1: horizontal. Dash 2: diagonal. Dash 3: horizontal.
            float height = (int)Counter % 2 == 1 ? -360f : 0f;
            int warningEnd = Stats.DashSetupTime + Stats.DashWarningTime;

            if (Timer <= Stats.DashSetupTime)
            {
                FlyTo(player.Center + new Vector2(Side * 620f, height), 40f, 0.1f);
            }
            else if (Timer < warningEnd)
            {
                // Pull back slightly as a warning
                NPC.velocity = NPC.velocity * 0.8f + new Vector2(Side * 0.6f, 0f);
                // localAI is used to lock the aim so the player can move out of the way
                if (Timer <= Stats.DashSetupTime + 8)
                {
                    Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                    NPC.localAI[1] = aim.ToRotation();
                }
            }
            else if (Timer == warningEnd)
            {
                NPC.velocity = NPC.localAI[1].ToRotationVector2() * Stats.DashSpeed;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item160, NPC.Center);
            }
            else
            {
                NPC.damage = NPC.defDamage;
                if (Timer > warningEnd + Stats.DashTime - 12)
                    NPC.velocity *= 0.88f;
            }

            if (Timer >= warningEnd + Stats.DashTime)
            {
                Counter++;
                Timer = 0;
                Side = -Side;
                NPC.netUpdate = true;
                if (Counter >= Stats.DashCount)
                    ChangeState(Attack.DiamondWall);
            }
        }

        private void DoDiamondWall(Player player)
        {
            // Dash above the player and sweep slowly from side to side
            float sway = (float)Math.Sin(Timer / 40f) * 220f;
            FlyTo(player.Center + new Vector2(sway, -420f), 36f, 0.1f);

            int sinceStart = (int)Timer - 40;
            if (sinceStart >= 0 && sinceStart % Stats.WallInterval == 0 && Counter < Stats.WallCount)
            {
                Counter++;
                SoundEngine.PlaySound(SoundID.Item105, player.Center);
                SpawnWall(player);
            }

            if (sinceStart >= Stats.WallCount * Stats.WallInterval + 60)
                ChangeState(Attack.Ring);
        }

        private void SpawnWall(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Two one-column gaps, one on each side of the player, always within reach
            int leftGap = Main.rand.Next(-4, 0);
            int rightGap = Main.rand.Next(1, 5);

            for (int i = -Stats.WallColumnsEachSide; i <= Stats.WallColumnsEachSide; i++)
            {
                if (i == leftGap || i == rightGap)
                    continue;

                Vector2 position = player.Center + new Vector2(i * Stats.WallSpacing, -620f);
                SpawnDiamond(position, Vector2.UnitY, 45, Stats.WallFallSpeed);
            }
        }

        private void DoRing(Player player)
        {
            FlyTo(player.Center + new Vector2(0f, -330f), 24f, 0.07f);

            if (Timer == 30 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int gapStart = Main.rand.Next(Stats.RingDiamonds);
                for (int i = 0; i < Stats.RingDiamonds; i++)
                {
                    if ((i - gapStart + Stats.RingDiamonds) % Stats.RingDiamonds < Stats.RingGap)
                        continue;

                    Vector2 outward = (MathHelper.TwoPi * i / Stats.RingDiamonds).ToRotationVector2();
                    SpawnDiamond(player.Center + outward * Stats.RingRadius, -outward, 55, Stats.RingSpeed);
                }
            }

            if (Timer >= 200)
                ChangeState(Attack.Dash);
        }

        private void SpawnDiamond(Vector2 position, Vector2 direction, int delay, float speed)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), position, direction,
                ModContent.ProjectileType<DreamDiamond>(), Stats.DiamondDamage, 0f, Main.myPlayer, delay, speed);
        }

        private void UpdateName()
        {
            if (Main.dedServ)
                return;

            if (--nameTimer <= 0)
            {
                shownName = Main.rand.Next(Names);
                nameTimer = Main.rand.Next(90, 241);
            }

            // Only Calamity's boss bar is renamed; chat, bestiary and death messages keep the real name
            if (BossHealthBarManager.Bars is null)
                return;

            foreach (var bar in BossHealthBarManager.Bars)
            {
                if (bar.NPCIndex == NPC.whoAmI)
                    bar.OverridingName = shownName;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            NPC.frame.Y = (int)(NPC.frameCounter / 8 % 2) * frameHeight;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            Vector2 position = NPC.Center - screenPos;
            float scale = NPC.scale * DrawScale;

            // The bestiary draws with its own position, so skip the world effects there
            if (!NPC.IsABestiaryIconDummy)
            {
                if (NPC.velocity.Length() > 20f)
                {
                    for (int i = NPC.oldPos.Length - 1; i > 0; i -= 2)
                    {
                        Vector2 old = NPC.oldPos[i] + NPC.Size / 2f - screenPos;
                        float fade = 0.4f * (1f - i / (float)NPC.oldPos.Length);
                        spriteBatch.Draw(texture, old, NPC.frame, Color.White * fade, NPC.rotation, origin, scale, SpriteEffects.None, 0f);
                    }
                }

                // Pulsating outline, shared with the weapons
                DreamGlow.Draw(spriteBatch, texture, position, NPC.frame, NPC.rotation, origin, scale, size: 5f);

                if (State == Attack.Dash && Timer > Stats.DashSetupTime && Timer < Stats.DashSetupTime + Stats.DashWarningTime)
                {
                    spriteBatch.Draw(TextureAssets.MagicPixel.Value, position, new Rectangle(0, 0, 1, 1),
                        new Color(120, 200, 255, 0) * 0.5f, NPC.localAI[1], new Vector2(0f, 0.5f), new Vector2(1400f, 4f), SpriteEffects.None, 0f);
                }
            }

            // Drawn unlit on purpose: it should look pasted on top of the world
            spriteBatch.Draw(texture, position, NPC.frame, Color.White, NPC.rotation, origin, scale, SpriteEffects.None, 0f);

            if (State == Attack.Dying && !NPC.IsABestiaryIconDummy)
                DrawHalo(spriteBatch, screenPos);
            return false;
        }
    }
}
