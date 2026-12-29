namespace godlessexpanse.Content.Items.Materials;

public class NocticReactiveCore : SodisItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;
    public override void SetDefaults() => Material(150);
}
