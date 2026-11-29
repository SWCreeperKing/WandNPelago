using HarmonyLib;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class SolveShelfPatch
{
    [HarmonyPatch(typeof(AbilityProgressionManager), "OnGroupSolved"), HarmonyPostfix]
    public static void Solved(ItemLockGroup group, ItemSetData solvedSet)
    {
        var name = WandClient.Submap.GetValueOrDefault(solvedSet.setName, solvedSet.setName);
        WandClient.SendLocation($"Complete: {name}");
    }
}