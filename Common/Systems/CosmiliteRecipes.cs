using godlessexpanse.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Common.Systems;

    public class CosmiliteRecipes : ModSystem
    {
        public override void AddRecipes()
        {
            if (!ModContent.TryFind("CalamityMod/CosmiliteBar", out ModItem bar) ||
                !ModContent.TryFind("CalamityMod/CosmicAnvil", out ModTile anvil))
                return;

            Recipe.Create(bar.Type)
                .AddIngredient<CosmiliteSlag>(5).AddIngredient(ItemID.LunarBar).AddTile(anvil.Type).Register();

            string[] weapons = { "MawOfInfinity", "TheObliterator", "ThreadOfEradication", "HyperdeathRiftScepter",
                "VoidEaterMarionette", "DimensionTearingDisk", "CosmicDischarge" };
            foreach (string name in weapons)
            {
                if (ModContent.TryFind("CalamityMod/" + name, out ModItem weapon))
                    Recipe.Create(weapon.Type).AddIngredient(bar.Type, 10).AddTile(anvil.Type).Register();
                else
                    Mod.Logger.Warn("Devourer of Gods weapon not found: " + name);
            }
        }
    }
