using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;
using WandNPelago.Patches;
using ItemHandler = WandNPelago.Archipelago.ItemHandler;

[assembly: MelonInfo(typeof(WandNPelago.Core), "WandNPelago", "0.1.1", "SW_CreeperKing", null)]
[assembly: MelonGame("OnSkullGames", "Wand _ Order Tidy up the magic shop!")]

namespace WandNPelago;

public class Core : MelonMod
{
    public const string DataFolder = "Mods/SW_CreeperKing.WandNPelago/Data";
    public static MelonLogger.Instance Log;
    public static string Scene;
    public static APGui APGui = new();

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;

        WandClient.ContainerItemMap = File.ReadAllLines($"{DataFolder}/containerData.txt").SelectMany(line =>
            {
                var split = line.Split('|');
                return split[1].Split(',').Select(s => (string[])[s, split[0]]);
            }
        ).ToDictionary(arr => arr[0], arr => arr[1]);
        WandClient.NormalMapIds = File.ReadAllLines($"{DataFolder}/normalMapIds.txt").Select(line => line.Split('|'))
                                      .ToDictionary(arr => arr[1], arr => arr[0]);
        WandClient.MegaMapIds = File.ReadAllLines($"{DataFolder}/megaMapIds.txt").Select(line => line.Split('|'))
                                    .ToDictionary(arr => arr[1], arr => arr[0]);
        WandClient.Submap = File.ReadAllLines($"{DataFolder}/submap.txt").Select(line => line.Split('|'))
                                    .ToDictionary(arr => arr[1], arr => arr[0]);

        WandClient.Init();
        HarmonySetup.Init(MelonAssembly.Assembly, HarmonyInstance);

        Log.Msg("Initialized.");
    }

    public override void OnGUI()
    {
        if (Scene is "MenuSceneTrial") APGui.Render();
    }

    public override void OnUpdate()
    {
        if (Scene is "MenuSceneTrial" or "ZONE_01_INTRO") return;
        WandClient.Update();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Scene = sceneName;
        try { Singleton<SaveDataManager>.instance.periodicAutosaveInterval = 180; }
        catch { }

        Log.Msg($"Scene: [{sceneName}]");
        if (sceneName is "MenuSceneTrial")
        {
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/LeftSidePanel/VerticalLayoutGroup/MapSelectButton"
            ).SetActive(false);
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/RightSidePanel/VerticalLayoutGroup (1)"
            ).SetActive(false);
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/RightSidePanel/GameRulesTexts/SelectRules_Text (1)"
            ).SetActive(false);
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/RightSidePanel/GameRulesTexts/SelectRules_Text (4)"
            ).SetActive(false);
        }
        if (sceneName is "MenuSceneTrial" or "ZONE_01_INTRO") return;
        ItemHandler.UpdateItems = true;
    }

    public static void OverrideSaveFile(string path = "")
    {
        SavePatch.OverridePath = path;
        SceneManager.LoadScene("MenuSceneTrial");
    }
}