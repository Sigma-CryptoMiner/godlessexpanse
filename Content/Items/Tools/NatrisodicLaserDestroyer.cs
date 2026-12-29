using godlessexpanse.Content.Tiles;
using System.Collections.Generic;
using godlessexpanse.Content.Items.Materials;
using Terraria.Localization;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public class NatrisodicLaserDestroyer : TripleTool
{
    protected override int Power => 1400;
    protected override float HitsPerSecond => 19f;

    public override void SetDefaults() => SetupTool(1400, 100);

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        var keys = DestroyerLaserPlayer.LaserKey.GetAssignedKeys();
        string key = keys.Count > 0 ? keys[0] : Language.GetTextValue("Mods.godlessexpanse.Common.Unbound");
        tooltips.Add(new TooltipLine(Mod, "Laser", Language.GetTextValue("Mods.godlessexpanse.Common.LaserHint", key)));
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<NatrisodicBar>(10)
        .AddIngredient<StiriaticStriker>()
        .AddTile<EsserforgeTile>()
        .Register();
}
