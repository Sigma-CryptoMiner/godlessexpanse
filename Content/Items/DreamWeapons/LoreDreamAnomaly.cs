using CalamityMod.Items.LoreItems;
using CalamityMod.Rarities;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.DreamWeapons
{
    public class LoreDreamAnomaly : LoreItem, IDreamGlow
    {
        public override void SetDefaults()
        {
            Item.scale = 0.5f; // Art is 2x its in-game size
            Item.width = 60;
            Item.height = 60;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<Turquoise>();
        }
    }
}
