using HarmonyLib;
using WandNPelago.CopyPastas;

namespace WandNPelago.Patches;

[PatchAll]
public static class SavePatch
{
    public static string BasePath = "";
    public static string OverridePath = "";
    
    [HarmonyPatch(typeof(SaveDataManager), "Start"), HarmonyPostfix]
    public static void Test(ref string ___path)
    {
        var file = Path.GetFileName(___path);
        if (BasePath is "") BasePath = ___path;
        if (OverridePath is not "" && file.StartsWith("savefile"))
        {
            ___path = $"{OverridePath}/{file}";
            if (!Directory.Exists(___path)) Directory.CreateDirectory(OverridePath);
        }
    }
}