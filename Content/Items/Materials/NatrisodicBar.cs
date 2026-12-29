using godlessexpanse.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Materials;

    public class NatrisodicBar : SodisItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 52));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }
        public override void SetDefaults() => Material(500);

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<NatrisodicCluster>(5)
            .AddIngredient<BloodredReactiveCore>()
            .AddIngredient<AcidatedReactiveCore>()
            .AddIngredient<NocticReactiveCore>()
            .AddIngredient<WaterfreezeReactiveCore>()
            .AddTile<EsserforgeTile>()
            .Register();
    }
