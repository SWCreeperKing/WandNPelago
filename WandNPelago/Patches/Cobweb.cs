using HarmonyLib;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class Cobweb
{
    [HarmonyPatch(typeof(SpiderwebMesh), "CleanWeb"), HarmonyPostfix]
    public static void CleanWeb(SpiderwebMesh __instance)
        => WandClient.SendLocation(WandClient.MapLocation($"web_{__instance.webID}"));
}