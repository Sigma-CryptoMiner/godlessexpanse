using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;

namespace godlessexpanse.Content.Bosses.Plenum
{
	public class Plenum : ModNPC
	{
		private const int size = 1;
		private const int particleSize = 12;

		public override void SetStaticDefaults()
		{
			SetDefaults();
			NPCID.Sets.MustAlwaysDraw[NPC.type] = true;
		}
		
		public override void SetDefaults()
		{
			NPC.aiStyle = 120;
			NPC.lifeMax = 19607844;
			NPC.damage = 300;
			NPC.defense = 200;
			NPC.knockBackResist = 0f;
			NPC.dontTakeDamage = false;
			NPC.height = 3;
			NPC.value = Item.buyPrice(30, 50, 0, 0);
			NPC.npcSlots = 50f;
			NPC.boss = true;
			NPC.scale = 1;
			NPC.lavaImmune = true;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.HitSound = SoundID.NPCHit55;
			NPC.DeathSound = SoundID.NPCDeath59;
			NPC.alpha = 0;
			for (int k = 0; k < NPC.buffImmune.Length; k++)
			{
				NPC.buffImmune[k] = true;
			}
					if (!Main.dedServ) {
				Music = MusicLoader.GetMusicSlot(Mod, "Content/Music/plenumtheme");
		}
	}
}}