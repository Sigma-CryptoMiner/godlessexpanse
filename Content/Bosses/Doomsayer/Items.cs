using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Doomsayer;

public class SparklyDoomsayerSigil : ModItem
{
    public override LocalizedText Tooltip => this.GetLocalization("Tooltip", () =>
        "Summons the Ancient Doomsayer\nNot consumable");

    public override void SetStaticDefaults() => ItemID.Sets.SortingPriorityBossSpawns[Type] = 19;

    public override void SetDefaults()
    {
        Item.width = Item.height = 43;
        Item.useTime = Item.useAnimation = 40;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.rare = ItemRarityID.Purple;
        Item.consumable = false;
    }

    public override void AddRecipes()
    {
        Mod calamity = ModLoader.GetMod("CalamityMod");
        CreateRecipe()
            .AddIngredient(ItemID.CelestialSigil)
            .AddIngredient(calamity, "AscendantSpiritEssence", 5)
            .AddTile(calamity, "CosmicAnvil")
            .Register();
    }

    public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<AncientDoomsayer>());

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
            return true;

        int type = ModContent.NPCType<AncientDoomsayer>();
        SoundEngine.PlaySound(SoundID.Roar, player.Center);
        if (Main.netMode != NetmodeID.MultiplayerClient)
            NPC.SpawnOnPlayer(player.whoAmI, type);
        else
            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        return true;
    }
}

// Ingredient for the Core items.
public class MaskShard : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 32;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Purple;
        Item.value = Item.sellPrice(gold: 3);
    }
}
