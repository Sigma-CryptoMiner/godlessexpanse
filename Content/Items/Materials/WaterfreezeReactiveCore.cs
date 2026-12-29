namespace godlessexpanse.Content.Items.Materials;

public class WaterfreezeReactiveCore : SodisItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;
    public override void SetDefaults() => Material(150);
}
