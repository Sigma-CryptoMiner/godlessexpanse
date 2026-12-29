using godlessexpanse.Content.Bosses.DreamAnomaly;
using CalamityMod;
using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class DreamPlayer : ModPlayer
    {
        public int StaffCooldown;
        public bool BirdMinion;

        public override void ResetEffects() => BirdMinion = false;

        public override void PostUpdateMiscEffects()
        {
            if (StaffCooldown > 0)
                StaffCooldown--;

            // Infinite flight during the desperation phase
            int boss = NPC.FindFirstNPC(ModContent.NPCType<DreamAnomaly>());
            if (boss != -1 && ((DreamAnomaly)Main.npc[boss].ModNPC).IsDesperate && Player.Distance(Main.npc[boss].Center) < 8000f)
            {
                Player.Calamity().infiniteFlight = true;
                Player.rocketTime = Player.rocketTimeMax;
            }
        }
    }
}
