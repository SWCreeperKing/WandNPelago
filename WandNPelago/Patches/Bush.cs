using HarmonyLib;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class Bush
{
    [HarmonyPatch(typeof(WateringBush), "WaterTheBush"), HarmonyPostfix]
    public static void WaterBush(WateringBush __instance, bool sendNetwork)
        => WandClient.SendLocation(WandClient.MapLocation($"bush_{__instance.bushID}"));
}