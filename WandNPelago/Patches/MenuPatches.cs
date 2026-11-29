using HarmonyLib;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class MenuPatches
{
    [HarmonyPatch(typeof(SelectGameModePage), "Refresh"), HarmonyPrefix]
    public static void Refresh(SelectGameModePage __instance)
    {
        __instance.SetMap((int)WandClient.ChosenMap);
        __instance.SetCustomRules(true);
    }
}