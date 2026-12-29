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

namespace godlessexpanse.Content.Tiles;

public abstract class AbyssOreTile : ModTile
{
    protected abstract int Power { get; }
    protected abstract int Drop { get; }
    protected abstract Color MapColor { get; }

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        MinPick = Power;
        MineResist = 4f;
        HitSound = SoundID.Tink;
        DustType = DustID.Torch;
        RegisterItemDrop(Drop);
        AddMapEntry(MapColor, CreateMapEntryName());
    }

    public override bool CanExplode(int i, int j) => false;
}
