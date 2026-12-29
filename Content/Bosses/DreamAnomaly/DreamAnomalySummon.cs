using System.Reflection;
using CalamityMod.Items.SummonItems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // Lets the Mark of Providence (formerly Rune of Kos) work in the Hallowed Desert.
    // Deliberately adds no tooltip, recipe note or message.
    public class DreamAnomalySummon : GlobalItem
    {
        private delegate bool OrigCanUse(MarkofProvidence self, Player player);
        private delegate bool HookCanUse(OrigCanUse orig, MarkofProvidence self, Player player);

        public override void Load()
        {
            // A GlobalItem can't overrule Calamity's "false", so the method itself is hooked.
            // tModLoader removes the hook automatically on unload.
            MethodInfo method = typeof(MarkofProvidence).GetMethod(nameof(MarkofProvidence.CanUseItem));
            MonoModHooks.Add(method, (HookCanUse)CanUseHook);
        }

        private static bool CanUseHook(OrigCanUse orig, MarkofProvidence self, Player player)
        {
            if (InSecretSpot(player))
                return !NPC.AnyNPCs(ModContent.NPCType<DreamAnomaly>());

            return orig(self, player);
        }

        private static bool InSecretSpot(Player player) =>
            player.ZoneDesert && player.ZoneHallow &&
            !player.ZoneDungeon && !player.ZoneSkyHeight && !player.ZoneUnderworldHeight;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            entity.type == ModContent.ItemType<MarkofProvidence>();

        public override bool? UseItem(Item item, Player player)
        {
            if (!InSecretSpot(player))
                return null;

            int type = ModContent.NPCType<DreamAnomaly>();
            if (player.whoAmI == Main.myPlayer && !NPC.AnyNPCs(type))
            {
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, -1, -1, null, player.whoAmI, type);
                else
                    NPC.SpawnOnPlayer(player.whoAmI, type);
            }
            return true;
        }
    }
}
