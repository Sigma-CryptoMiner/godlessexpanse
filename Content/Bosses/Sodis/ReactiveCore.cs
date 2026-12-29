using godlessexpanse.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis;

    public class ReactiveCore : SodisItem
    {
        public override void SetStaticDefaults() => ItemID.Sets.SortingPriorityBossSpawns[Type] = 19;

        public override void SetDefaults()
        {
            Material(0);
            Item.maxStack = 1;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = Terraria.ID.SoundID.Item44;
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<SodisBoss>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int type = ModContent.NPCType<SodisBoss>();
                if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, type);
                else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
            if (!ModContent.TryFind("CalamityMod/DubiousPlating", out ModItem plating) ||
                !ModContent.TryFind("CalamityMod/MysteriousCircuitry", out ModItem circuit) ||
                !Mod.TryFind("EssericBar", out ModItem esseric) ||
                !Mod.TryFind("Esserforge", out ModTile esserforge))
            {
                Mod.Logger.Warn("Reactive Core recipe skipped: check the internal names EssericBar and Esserforge in Materials.cs");
                return;
            }
            CreateRecipe().AddIngredient(plating.Type, 10).AddIngredient(circuit.Type, 10)
                .AddIngredient(esseric.Type, 5).AddTile(esserforge.Type).Register();
        }
    }
