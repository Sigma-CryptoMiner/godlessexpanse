using godlessexpanse.Content.Bosses.Noxus;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public abstract class AbyssPick : ModItem
{
    protected void Setup(int power, int damage, int useTime, int swing)
    {
        Item.width = Item.height = 60;
        Item.DamageType = DamageClass.Melee;
        Item.damage = damage;
        Item.knockBack = 7f;
        Item.pick = power;
        Item.useTime = useTime;
        Item.useAnimation = swing;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.useTurn = true;
        Item.rare = ItemRarityID.Purple;
        Item.value = Item.sellPrice(gold: 30);
    }
}
