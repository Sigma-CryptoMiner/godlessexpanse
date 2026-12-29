using godlessexpanse.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.Bosses.Noxus;

public class EntropicHeart : ModItem
{
    public override LocalizedText Tooltip => this.GetLocalization("Tooltip", () =>
        "Permanently increases maximum life by 50\nCan only be used once");

    public override void SetDefaults()
    {
        Item.CloneDefaults(ItemID.LifeFruit);
        Item.rare = ItemRarityID.Purple;
    }

    public override bool CanUseItem(Player player) => !player.GetModPlayer<HeartPlayer>().Used;

    public override bool? UseItem(Player player)
    {
        player.GetModPlayer<HeartPlayer>().Used = true;
        player.statLife += 50;
        if (player.whoAmI == Main.myPlayer)
            player.HealEffect(50);
        return true;
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.LifeFruit)
        .AddIngredient<EntropyCrystal>(5)
        .AddTile<EsserforgeTile>()
        .Register();
}

public class HeartPlayer : ModPlayer
{
    public bool Used;

    public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
    {
        health = StatModifier.Default;
        mana = StatModifier.Default;
        if (Used)
            health.Base += 50;
    }

    public override void SaveData(TagCompound tag) => tag["EntropicHeart"] = Used;
    public override void LoadData(TagCompound tag) => Used = tag.GetBool("EntropicHeart");
}
