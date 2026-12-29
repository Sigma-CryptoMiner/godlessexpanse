using godlessexpanse.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Sodis;

public class SodisTreasureBag : ModItem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.BossBag[Type] = true;
        ItemID.Sets.PreHardmodeLikeBossBag[Type] = false;
        Item.ResearchUnlockCount = 3;
    }

    public override void SetDefaults()
    {
        Item.width = Item.height = 32;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.rare = ItemRarityID.Expert;
        Item.expert = true;
    }

    public override bool CanRightClick() => true;

    public override void ModifyItemLoot(ItemLoot itemLoot)
    {
        itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<SodisBoss>()));
        foreach (IItemDropRule rule in SodisLoot.Materials())
            itemLoot.Add(rule);
    }
}

public static class SodisLoot
{
    // Shared by the bag (Expert and Master) and the direct drop (Normal).
    public static IItemDropRule[] Materials() => new[]
    {
        ItemDropRule.Common(ModContent.ItemType<BloodredReactiveCore>(), 1, 20, 20),
        ItemDropRule.Common(ModContent.ItemType<AcidatedReactiveCore>(), 1, 20, 20),
        ItemDropRule.Common(ModContent.ItemType<NocticReactiveCore>(), 1, 20, 20),
        ItemDropRule.Common(ModContent.ItemType<WaterfreezeReactiveCore>(), 1, 20, 20),
        ItemDropRule.ByCondition(new NoClusterLeft(), ModContent.ItemType<NatrisodicCluster>(), 1, 20, 30)
    };
}

// True once the planetoids have formed and every last Natrisodic Cluster tile is gone.
public class NoClusterLeft : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => SodisWorld.clusterMissing;
    public bool CanShowItemDropInUI() => true;
    public string GetConditionDescription() => "Drops if the world has no Natrisodic Cluster left";
}
