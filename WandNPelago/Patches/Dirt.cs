using HarmonyLib;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class Dirt
{
    // [HarmonyPatch(typeof(DirtyArea), "ForceSetClean"), HarmonyPostfix]
    [HarmonyPatch(typeof(BroomManager), "SendFloorCompleted"), HarmonyPostfix]
    public static void CleanDirt(int rendererID)
        => WandClient.SendLocation(WandClient.MapLocation($"dirt_{rendererID}]"));

    [HarmonyPatch(typeof(PictureCleaningManager), "SendPictureCompleted"), HarmonyPostfix]
    public static void CleanPicture(int rendererID)
        => WandClient.SendLocation(WandClient.MapLocation($"pic_{rendererID}"));
}