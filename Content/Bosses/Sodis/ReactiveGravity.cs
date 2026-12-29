using Terraria;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis
{
    // Active for every player while Sodis is alive: half flight time, no platforms, hooks or mounts.
    public class ReactiveGravity : ModBuff
    {
        public override string Texture => SodisUtil.Path + "ReactiveGravity";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class ReactiveGravityPlayer : ModPlayer
    {
        private bool Grounded => Player.HasBuff<ReactiveGravity>();

        public override void Load() => On_Player.DryCollision += IgnorePlatforms;

        // Platforms stop counting as ground. Sodis' temporary blocks are not tiles, so they still work.
        private static void IgnorePlatforms(On_Player.orig_DryCollision orig, Player self, bool fallThrough, bool ignorePlats)
        {
            if (self.HasBuff<ReactiveGravity>())
                fallThrough = ignorePlats = true;
            orig(self, fallThrough, ignorePlats);
        }

        public override void PreUpdateBuffs()
        {
            if (NPC.AnyNPCs(ModContent.NPCType<SodisBoss>()))
                Player.AddBuff(ModContent.BuffType<ReactiveGravity>(), 2);
        }

        public override void SetControls()
        {
            if (Grounded) Player.controlHook = false;
        }

        public override void PostUpdateMiscEffects()
        {
            if (!Grounded) return;
            if (Player.mount.Active) Player.mount.Dismount(Player);
            if (Player.grappling[0] >= 0) Player.RemoveAllGrapplingHooks();
        }

        // Runs after accessories have set the flight values.
        public override void PostUpdateEquips()
        {
            if (!Grounded) return;
            Player.empressBrooch = false; // Soaring Insignia would give infinite flight
            Player.wingTimeMax /= 2;
            Player.rocketTimeMax /= 2;
            if (Player.wingTime > Player.wingTimeMax) Player.wingTime = Player.wingTimeMax;
        }
    }

    public class ReactiveGravityHooks : GlobalProjectile
    {
        public override bool? CanUseGrapple(int type, Player player) =>
            player.HasBuff<ReactiveGravity>() ? false : null;
    }
}
