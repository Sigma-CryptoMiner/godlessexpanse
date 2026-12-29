using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

public class EntropicSkull : ModItem
{
    public override LocalizedText Tooltip => this.GetLocalization("Tooltip", () =>
        "Calls the Hollow Spawn\nOnce it has ascended, left click calls its ascended form and right click calls the Spawn\nNot consumable");

    public override void SetStaticDefaults() => ItemID.Sets.SortingPriorityBossSpawns[Type] = 20;

    public override void SetDefaults()
    {
        Item.width = 53;
        Item.height = 56;
        Item.useTime = Item.useAnimation = 40;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.rare = ItemRarityID.Purple;
        Item.consumable = false;
    }

    public override bool AltFunctionUse(Player player) => true;

    public override bool CanUseItem(Player player) =>
        !NPC.AnyNPCs(ModContent.NPCType<HollowSpawn>()) &&
        !NPC.AnyNPCs(ModContent.NPCType<HollowAscended>());

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
            return true;

        bool ascended = NoxusProgress.SpawnDefeated && player.altFunctionUse != 2;
        int type = ascended ? ModContent.NPCType<HollowAscended>() : ModContent.NPCType<HollowSpawn>();

        SoundEngine.PlaySound(SoundID.Roar, player.Center);
        if (Main.netMode != NetmodeID.MultiplayerClient)
            NPC.SpawnOnPlayer(player.whoAmI, type);
        else
            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        return true;
    }

    public override void AddRecipes()
    {
        Mod calamity = ModLoader.GetMod("CalamityMod");
        CreateRecipe()
            .AddIngredient(calamity, "ShadowspecBar", 5)
            .AddIngredient(ItemID.ObsidianSkull)
            .AddTile(calamity, "DraedonsForge")
            .Register();
    }
}
