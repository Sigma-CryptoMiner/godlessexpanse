using System.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace godlessexpanse.Content.Bosses.Noxus;

public class NoxusProgress : ModSystem
{
    public static bool SpawnDefeated;

    public override void ClearWorld() => SpawnDefeated = false;
    public override void SaveWorldData(TagCompound tag) => tag["SpawnDefeated"] = SpawnDefeated;
    public override void LoadWorldData(TagCompound tag) => SpawnDefeated = tag.GetBool("SpawnDefeated");
    public override void NetSend(BinaryWriter writer) => writer.Write(SpawnDefeated);
    public override void NetReceive(BinaryReader reader) => SpawnDefeated = reader.ReadBoolean();
}
