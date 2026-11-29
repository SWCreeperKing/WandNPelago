using JetBrains.Annotations;
using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WandNPelago.Archipelago;
using WandNPelago.CopyPastas;
using WandNPelago.Patches;
using ItemHandler = WandNPelago.Archipelago.ItemHandler;

[assembly: MelonInfo(typeof(WandNPelago.Core), "WandNPelago", "0.1.0", "SW_CreeperKing", null)]
[assembly: MelonGame("OnSkullGames", "Wand _ Order Tidy up the magic shop!")]

namespace WandNPelago;

// save files: `SaveDataManager.path`
public class Core : MelonMod
{
    public const string DataFolder = "Mods/SW_CreeperKing.WandNPelago/Data";
    public static MelonLogger.Instance Log;
    public static bool UseInspector = true;
    public static Inspector Inspector = new();
    public static string Scene;
    public static APGui APGui = new();
    // [CanBeNull] public static GameObject MainMenu;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;

        if (UseInspector)
        {
            Inspector.AddedText = component =>
            {
                return component switch
                {
                    Button b => string.Join('\n', b.onClick.GetCalls()), WateringBush bush => $"ID: [{bush.bushID}]",
                    InteractableUsable usable => string.Join('\n', usable.OnUse.GetCalls()), ItemSetData isd =>
                        $"Name: [{isd.setName}]\nId: [{isd.SetId}]\nany order: [{isd.allowAnyOrder}]\ngroup: [{isd.spawnGroupTag}]",
                    ItemLockGroup ilg =>
                        $"group: [{ilg.groupId}]\n[\n{string.Join('\n', ilg.GetSetsToCheck().Select(i => $"  [{i.setName}]-[{i.SetId}]-[{i.allowAnyOrder}]-[{i.spawnGroupTag}]\n]"))}",
                    _ => "",
                };
            };
        }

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
        if (UseInspector) Inspector.Render();
        // if (Scene is "MenuSceneTrial" && MainMenu is not null && MainMenu.activeInHierarchy) APGui.Render();
        if (Scene is "MenuSceneTrial") APGui.Render();
    }

    public override void OnUpdate()
    {
        KeyRegistry.Update();
        if (Scene is "MenuSceneTrial" or "ZONE_01_INTRO") return;
        WandClient.Update();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Scene = sceneName;
        try { Singleton<SaveDataManager>.instance.periodicAutosaveInterval = 180; }
        catch { }

        Log.Msg($"Scene: [{sceneName}]");
        // MainMenu = sceneName is "MenuSceneTrial" ? GameObject.Find("MainMenu/MainMenuScripts/Canvas/MainMenuPage")
        //     : null;
        if (sceneName is "MenuSceneTrial")
        {
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/LeftSidePanel/VerticalLayoutGroup/MapSelectButton"
            ).SetActive(false);
            GameObject.Find(
                "MainMenu/MainMenuScripts/Canvas/SelectGameModeSingle/MainPanel/RightSidePanel/VerticalLayoutGroup (1)"
            ).SetActive(false);
        }
        if (sceneName is "MenuSceneTrial" or "ZONE_01_INTRO") return;
        ItemHandler.UpdateItems = true;
        // var items = Object.FindObjectsByType<ItemSetData>();
        //
        // foreach (var item in items)
        // {
        //     item.gameObject.SetActive(item.setName.Contains("Cups"));
        // }

        // if (!Directory.Exists("GameData")) return;

        // if (!File.Exists($"GameData/{sceneName}.txt"))
        // {
        //     var items = Object.FindObjectsByType<ItemSetData>();
        //     if (items.Length != 0) { File.WriteAllLines($"GameData/{sceneName}.txt", items.Select(i => i.setName)); }
        // }

        // if (!File.Exists($"GameData/LOCKS_{sceneName}.txt"))
        // {
        //     var locks = Object.FindObjectsByType<ItemLockGroup>();
        //     if (locks.Length != 0)
        //     {
        //         HashSet<string> hash =
        //         [
        //             .. locks.Select(l
        //                 => $"{l.gameObject.GetParent().name}\t{string.Join(',', l.GetSetsToCheck().Select(set => set.setName))}"
        //             )
        //         ];
        //         File.WriteAllLines($"GameData/LOCKS_{sceneName}.txt", hash);
        //     }
        // }
    }

    public static void OverrideSaveFile(string path = "")
    {
        SavePatch.OverridePath = path;
        SceneManager.LoadScene("MenuSceneTrial");
    }
}

// checks:
// WateringBush
// DirtyArea
// SpiderwebMesh
// ItemSetSpawnManager
// - ItemLockGroup
// - ItemSetData
// - ItemSetManager
//  - InteractableObject
//   - ItemLock - place item
//  - ItemSetMember