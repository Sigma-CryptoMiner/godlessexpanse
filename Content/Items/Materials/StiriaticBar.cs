using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using godlessexpanse.Content.Tiles;
using System;
using System.Collections.Generic;
using godlessexpanse.Content.Bosses.Noxus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.DataStructures;

namespace godlessexpanse.Content.Items.Materials;

public class StiriaticBar : AbyssMaterial
{
    public override void SetStaticDefaults()
    {
        Main.RegisterItemAnimation(Type, new StiriaticBarDrawAnimation());
        ItemID.Sets.AnimatesAsSoul[Type] = true;
    }

    // Drawn at full size. The slot would otherwise shrink the 34 pixel wide frame and lose rows of pixels.
    public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
        Color itemColor, Vector2 origin, float scale)
    {
        spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0f, origin, Main.inventoryScale,
            SpriteEffects.None, 0f);
        return false;
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<StiriaticOre>(20)
        .AddIngredient<WyrmTooth>()
        .AddTile<EsserforgeTile>()
        .Register();
}

// 8 frames, 5 ticks each. Unlike DrawAnimationVertical, it shows the whole 32 pixel cell and trims nothing.
public class StiriaticBarDrawAnimation : DrawAnimation
{
    private const int CellHeight = 32;

    public StiriaticBarDrawAnimation()
    {
        FrameCount = 8;
        TicksPerFrame = 5;
    }

    public override void Update()
    {
        if (++FrameCounter < TicksPerFrame) return;
        FrameCounter = 0;
        Frame = (Frame + 1) % FrameCount;
    }

    public override Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
    {
        int frame = frameCounterOverride < 0 ? Frame : frameCounterOverride / TicksPerFrame % FrameCount;
        return new Rectangle(0, frame * CellHeight, texture.Width, CellHeight);
    }
}
