using Terraria;
using Terraria.ID;

namespace godlessexpanse.Content.Items.Tools;

// Left click mines and chops, right click hammers.
public abstract class TripleTool : AbyssPick
{
    protected abstract int Power { get; }
    protected abstract float HitsPerSecond { get; }
    private float timing;

    public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

    protected void SetupTool(int damage, int reach)
    {
        Setup(Power, damage, 4, 4);
        Item.tileBoost = reach;
        ShowAllPowers();
    }

    // The game shows axe power as five times this number.
    private void ShowAllPowers()
    {
        Item.pick = Power;
        Item.axe = Power / 5;
        Item.hammer = Power;
    }

    public override bool AltFunctionUse(Player player) => true;

    public override bool CanUseItem(Player player)
    {
        ShowAllPowers();
        if (player.altFunctionUse == 2) Item.pick = Item.axe = 0;
        else Item.hammer = 0;

        // Uses must last a whole number of ticks, so mix lengths to average the right rate.
        timing += 60f / HitsPerSecond;
        int ticks = (int)timing;
        timing -= ticks;
        Item.useTime = Item.useAnimation = ticks;
        return true;
    }

    public override void UpdateInventory(Player player)
    {
        if (player.itemAnimation == 0) ShowAllPowers();
    }
}
