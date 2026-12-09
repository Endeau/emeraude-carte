using HarmonyLib;

namespace EmeraudeCarte
{
    // Données de la table : version, taille, une case explorée par booléen, puis les épingles.
    // On garde l'exploration et on écrit zéro épingle. À la lecture, le jeu retire de lui-même
    // les épingles des autres joueurs absentes de la table : la carte se vide de leurs épingles.
    static class MapTable
    {
        const int SharedMapVersion = 3;

        internal static byte[] WithoutPins(byte[] data)
        {
            var source = new ZPackage(data);
            source.ReadInt();
            int size = source.ReadInt();
            var result = new ZPackage();
            result.Write(SharedMapVersion);
            result.Write(size);
            for (int i = 0; i < size; i++) result.Write(source.ReadBool());
            result.Write(0);
            return result.GetArray();
        }
    }

    [HarmonyPatch(typeof(Minimap), nameof(Minimap.GetSharedMapData))]
    static class WritePatch
    {
        static void Postfix(ref byte[] __result)
        {
            if (!Plugin.SharePins.Value) __result = MapTable.WithoutPins(__result);
        }
    }

    [HarmonyPatch(typeof(Minimap), nameof(Minimap.AddSharedMapData))]
    static class ReadPatch
    {
        static void Prefix(ref byte[] dataArray)
        {
            if (!Plugin.SharePins.Value) dataArray = MapTable.WithoutPins(dataArray);
        }
    }
}
