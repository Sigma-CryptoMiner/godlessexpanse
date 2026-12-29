using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Bosses.Noxus;

// To change the art, overwrite HollowAscended.png (vertical strip) and set Frames and SetSize.
public class HollowAscended : HollowSpawn
{
    protected override int Frames => 1;
    protected override Point SetSize => new(465, 417);
    protected override int Life => 2_500_000;
    protected override int FanSize => 9;
    protected override float DashSpeed => 40f;

    public override void AI()
    {
        if (NPC.ai[3] == 1f && NPC.localAI[0] == 0f && !Main.dedServ)
        {
            NPC.localAI[0] = 1f;
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                NPC.Center, Vector2.UnitY, 24f, 6f, 40, 2500f, "HollowShatter"));
            for (int i = 0; i < 150; i++)
            {
                Dust dust = Dust.NewDustPerfect(NPC.Center, i % 2 == 0 ? DustID.PurpleTorch : DustID.IceTorch,
                    Main.rand.NextVector2Circular(22f, 22f), 0, default, 2.5f);
                dust.noGravity = true;
            }
        }
        base.AI();
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot) =>
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EntropyCrystal>(), 1, 25, 35));

    public override void BossLoot(ref int potionType) =>
        potionType = ModLoader.GetMod("CalamityMod").Find<ModItem>("OmegaHealingPotion").Type;
}
