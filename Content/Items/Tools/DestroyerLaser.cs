using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace godlessexpanse.Content.Items.Tools;

public class DestroyerLaserPlayer : ModPlayer
{
    public static ModKeybind LaserKey { get; private set; }
    private int cooldown;

    public override void Load() => LaserKey = KeybindLoader.RegisterKeybind(Mod, "DestroyerLaser", "V");
    public override void Unload() => LaserKey = null;

    public override void PostUpdate()
    {
        if (cooldown > 0) cooldown--;
    }

    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (!LaserKey.JustPressed || cooldown > 0 || Player.dead || Player.CCed ||
            Player.HeldItem.type != ModContent.ItemType<NatrisodicLaserDestroyer>())
            return;

        cooldown = 240; // 4 seconds, counted from firing
        Vector2 aim = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX);
        Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.Center, aim,
            ModContent.ProjectileType<DestroyerLaser>(), Player.GetWeaponDamage(Player.HeldItem) * 3, 4f, Player.whoAmI);
        Terraria.Audio.SoundEngine.PlaySound(SoundID.Zombie104, Player.Center);
    }
}

// velocity holds the beam's direction. It never moves by itself.
public class DestroyerLaser : ModProjectile
{
    private const float Length = 100 * 16;
    private const float Width = 48; // three tiles

    public override string Texture => "godlessexpanse/Content/Bosses/Sodis/Orb";

    public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = (int)Length + 100;

    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.timeLeft = 90;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 10;
    }

    public override bool ShouldUpdatePosition() => false;

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead) { Projectile.Kill(); return; }
        Projectile.Center = player.Center;

        if (Projectile.owner == Main.myPlayer)
        {
            // Swings toward the cursor at a limited speed.
            float wanted = (Main.MouseWorld - player.Center).ToRotation();
            Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(wanted, 0.04f).ToRotationVector2();
            Projectile.netUpdate = true;
            if (Projectile.timeLeft % 3 == 0) Carve();
        }
        Lighting.AddLight(Projectile.Center + Projectile.velocity * 200, 0.8f, 0.8f, 1f);
    }

    private void Carve()
    {
        Vector2 side = Projectile.velocity.RotatedBy(MathHelper.PiOver2);
        for (float along = 32; along < Length; along += 8)
            for (float across = -16; across <= 16; across += 16)
            {
                Point p = (Projectile.Center + Projectile.velocity * along + side * across).ToTileCoordinates();
                if (!WorldGen.InWorld(p.X, p.Y, 5)) continue;
                Tile tile = Main.tile[p.X, p.Y];
                // Chests, item frames and the like are spared so nothing stored is lost.
                if (!tile.HasTile || Main.tileContainer[tile.TileType] || TileEntity.ByPosition.ContainsKey(new Point16(p.X, p.Y)) ||
                    !WorldGen.CanKillTile(p.X, p.Y))
                    continue;
                WorldGen.KillTile(p.X, p.Y);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TileManipulation, number: 0, number2: p.X, number3: p.Y);
            }
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        float point = 0f;
        return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
            Projectile.Center + Projectile.velocity * Length, Width, ref point);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        // Cycles through the four essence colours.
        Color[] colors = { new(40, 140, 240), new(200, 20, 50), new(60, 220, 40), new(135, 50, 230) };
        float at = Main.GlobalTimeWrappedHourly * 4f;
        Color color = Color.Lerp(colors[(int)at % 4], colors[((int)at + 1) % 4], at % 1f);
        float grow = Math.Min(1f, Math.Min((90 - Projectile.timeLeft) / 8f, Projectile.timeLeft / 8f));

        void Line(float thickness, Color c) => Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value,
            Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, Projectile.velocity.ToRotation(),
            new Vector2(0f, 0.5f), new Vector2(Length, thickness * grow), SpriteEffects.None);

        Line(Width, color * 0.5f);
        Line(Width * 0.6f, color);
        Line(Width * 0.25f, Color.White);
        return false;
    }
}
