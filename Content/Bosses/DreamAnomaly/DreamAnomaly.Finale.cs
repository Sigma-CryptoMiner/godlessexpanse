using godlessexpanse.Content.Bosses.Doomsayer;
using System;
using CalamityMod;
using godlessexpanse.Content.Items.DreamWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Stats = godlessexpanse.Content.Bosses.DreamAnomaly.DreamAnomalyStats;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // Desperation phase and death animation
    public partial class DreamAnomaly
    {
        private const int HaloCount = 8;
        private const int HaloAppear = 60;
        private const int StrikeStart = 190;
        private const int StrikeGap = 7;
        private const int StrikeTravel = 16;
        private const int FallStart = StrikeStart + StrikeGap * (HaloCount - 1) + StrikeTravel;

        public bool IsDesperate => State == Attack.Desperation;
        public bool IsDying => State == Attack.Dying;
        public bool IsDraining => State == Attack.Desperation && Timer > Stats.HealTime;

        private void StartDesperation()
        {
            ClearHazards();
            ChangeState(Attack.Desperation);
            Counter = Math.Max(NPC.life, 1); // Life to heal up from
            NPC.dontTakeDamage = true;
            SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
        }

        private void DoDesperation(Player player)
        {
            NPC.dontTakeDamage = true;
            NPC.rotation = 0f;
            float healed = NPC.lifeMax * Stats.DesperationHeal;

            // Move into place and heal, then never move again
            if (Timer <= Stats.HealTime)
            {
                FlyTo(player.Center + new Vector2(0f, -260f), 24f, 0.08f);
                NPC.life = (int)MathHelper.Lerp(Counter, healed, Timer / Stats.HealTime);
                if (Timer == Stats.HealTime && Main.netMode != NetmodeID.Server)
                    CombatText.NewText(NPC.Hitbox, CombatText.HealLife, (int)(healed - Counter), true);
                return;
            }

            NPC.velocity = Vector2.Zero;
            int time = (int)Timer - Stats.HealTime;
            NPC.life = Math.Max(1, (int)(healed * (1f - time / (float)Stats.DesperationTime)));
            if (time % 30 == 0)
                NPC.netUpdate = true;

            if (time >= Stats.DesperationTime)
            {
                ClearHazards();
                ChangeState(Attack.Dying);
                return;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (time == 1)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
                    ModContent.ProjectileType<DreamRing>(), Stats.DiamondDamage, 0f, Main.myPlayer, NPC.whoAmI);
            }

            // Eight straight blades: north, south, east, west and the diagonals
            if (time % Stats.BladeCycle == 1)
            {
                for (int i = 0; i < 8; i++)
                    SpawnBlade(NPC.Center, (MathHelper.PiOver4 * i).ToRotationVector2(), 3000f, Stats.BladeActive);
            }

            // Spiralling diamonds, alternating direction. None in the last few seconds
            if (time % Stats.OrbitInterval == 40 && time < Stats.DesperationTime - 280)
            {
                int wave = time / Stats.OrbitInterval;
                float spin = wave % 2 == 0 ? 0.008f : -0.008f;
                for (int i = 0; i < Stats.OrbitDiamonds; i++)
                {
                    float angle = MathHelper.TwoPi * (i + wave * 0.5f) / Stats.OrbitDiamonds;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
                        ModContent.ProjectileType<DreamOrbitDiamond>(), Stats.DiamondDamage, 0f, Main.myPlayer, angle, spin, NPC.whoAmI);
                }
            }

            if (time % Stats.ExtraAttackInterval == 0 && time < Stats.DesperationTime - 120)
            {
                if (time / Stats.ExtraAttackInterval % 2 == 1)
                    SpawnGroundBlades(player);
                else
                    SpawnSideVolley(player);
            }
        }

        private void SpawnBlade(Vector2 start, Vector2 direction, float length, int active)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), start, direction,
                ModContent.ProjectileType<DreamBlade>(), Stats.DiamondDamage, 0f, Main.myPlayer, Stats.BladeWarning, active, length);
        }

        private void SpawnGroundBlades(Player player)
        {
            float shift = Main.rand.NextFloat(-100f, 100f);
            for (int i = -3; i <= 3; i++)
            {
                float x = player.Center.X + i * 230f + shift;
                float ground = FindGround(x, player.Center.Y);
                float length = Math.Max(900f, ground - player.Center.Y + 500f);
                SpawnBlade(new Vector2(x, ground), -Vector2.UnitY, length, 40);
            }
        }

        // First solid tile below the player, or a point below them if there is none
        private static float FindGround(float x, float fromY)
        {
            int tileX = (int)(x / 16f);
            for (int tileY = (int)(fromY / 16f); tileY < (int)(fromY / 16f) + 90; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY) && WorldGen.SolidTile(tileX, tileY))
                    return tileY * 16f;
            }
            return fromY + 700f;
        }

        private void SpawnSideVolley(Player player)
        {
            int side = Main.rand.NextBool() ? 1 : -1;
            float shift = Main.rand.NextFloat(-60f, 60f);
            for (int i = -3; i <= 3; i++)
            {
                Vector2 position = player.Center + new Vector2(side * 700f, i * 170f + shift);
                SpawnDiamond(position, new Vector2(-side, 0f), 60, 11f);
            }
        }

        internal static void ClearHazards()
        {
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.ModProjectile is DreamDiamond or DreamOrbitDiamond or DreamBlade or DreamRing)
                    projectile.Kill();
            }
        }

        private void DoDying()
        {
            NPC.damage = 0;
            NPC.dontTakeDamage = true;
            NPC.life = 1;
            NPC.timeLeft = 600;
            Timer++;

            if (Timer < HaloAppear)
            {
                NPC.velocity *= 0.9f; // A moment to let the distortion clear
            }
            else if (Timer < FallStart)
            {
                // Struggling to fly away
                NPC.velocity.Y = Math.Max(NPC.velocity.Y - 0.05f, -1.2f);
                NPC.velocity.X = (float)Math.Sin(Timer * 0.15f) * 2f;
                NPC.rotation = NPC.velocity.X * 0.05f;

                int sinceStrike = (int)Timer - StrikeStart - StrikeTravel;
                if (sinceStrike >= 0 && sinceStrike % StrikeGap == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                    NPC.velocity.Y += 1f;
                    Burst(25, 6f);
                }
            }
            else
            {
                // Tip over and crash
                NPC.velocity.X *= 0.98f;
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.45f, 16f);
                NPC.rotation = MathHelper.Lerp(NPC.rotation, 2.4f, 0.05f);
                if (Main.rand.NextBool(2))
                    Burst(2, 2f);

                bool hitGround = Timer > FallStart + 10 &&
                    Collision.SolidCollision(NPC.BottomLeft - new Vector2(0f, 16f), NPC.width, 20);

                // The time limit covers fights with no ground below
                if ((hitGround || Timer > FallStart + 240) && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Side = 1; // Allows CheckDead to succeed
                    NPC.netUpdate = true;
                    NPC.dontTakeDamage = false;
                    NPC.StrikeInstantKill();
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // Every player gets one of each
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<DiamondDuster>()));
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<StaffofEverlastingBliss>()));
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<BerserkersBlade>()));
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<BirdStaff>()));
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<Hyperigun>()));
            npcLoot.Add(DropHelper.PerPlayer(ModContent.ItemType<LoreDreamAnomaly>()));
        }

        public override bool CheckDead()
        {
            if (State == Attack.Dying && (Side == 1 || Timer > FallStart))
                return true;

            // A huge hit can't skip the finale
            NPC.life = 1;
            if (State != Attack.Desperation && State != Attack.Dying)
                StartDesperation();
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0 || State != Attack.Dying)
                return;

            SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
            Burst(150, 14f);
        }

        private void Burst(int amount, float speed)
        {
            if (Main.dedServ)
                return;

            for (int i = 0; i < amount; i++)
            {
                int type = i % 3 == 0 ? DustID.Smoke : DustID.DungeonSpirit;
                Dust dust = Dust.NewDustPerfect(NPC.Center, type, Main.rand.NextVector2Circular(speed, speed), 0, default, 2f);
                dust.noGravity = true;
            }
        }

        // Purely visual, so these can never hurt anyone
        private void DrawHalo(SpriteBatch spriteBatch, Vector2 screenPos)
        {
            if (Timer < HaloAppear)
                return;

            Texture2D texture = ModContent.Request<Texture2D>("godlessexpanse/Content/Bosses/DreamAnomaly/DreamDiamond").Value;
            float rise = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((Timer - HaloAppear) / 90f, 0f, 1f));
            Vector2 center = NPC.Center + new Vector2(0f, MathHelper.Lerp(800f, 280f, rise));

            for (int i = 0; i < HaloCount; i++)
            {
                float strike = (Timer - StrikeStart - i * StrikeGap) / StrikeTravel;
                if (strike >= 1f)
                    continue; // Already hit

                float angle = MathHelper.TwoPi * i / HaloCount + Timer * 0.06f;
                Vector2 position = center + new Vector2((float)Math.Cos(angle) * 240f, (float)Math.Sin(angle) * 70f);
                bool lockedOn = Timer > StrikeStart - 30;
                float rotation = lockedOn ? (NPC.Center - position).ToRotation() + MathHelper.PiOver2 : 0f;

                if (strike > 0f)
                    position = Vector2.Lerp(position, NPC.Center, strike * strike);

                spriteBatch.Draw(texture, position - screenPos, null, Color.White * 0.5f, rotation,
                    texture.Size() / 2f, DreamAnomalyStats.ArtScale, SpriteEffects.None, 0f);
            }
        }
    }
}
