using Archipelago.MultiClient.Net.Enums;
using CreepyUtil.Archipelago;
using CreepyUtil.Archipelago.ApClient;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using WandNPelago.CopyPastas;
using static WandNPelago.Archipelago.ItemHandler;
using Object = UnityEngine.Object;

namespace WandNPelago.Archipelago;

public static class WandClient
{
    public static Dictionary<string, string> ContainerItemMap = [];
    public static Dictionary<string, string> MegaMapIds = [];
    public static Dictionary<string, string> NormalMapIds = [];
    public static Dictionary<string, string> Submap = [];
    public static ApClient Client = new(new TimeSpan(0, 1, 0));
    public static ApData Data = new();
    public static string GameUUID = "";
    public static Map ChosenMap;

    public static void Init()
    {
        if (File.Exists("ApConnection.json"))
        {
            Data = JsonConvert.DeserializeObject<ApData>(File.ReadAllText("ApConnection.json").Replace("\r", ""));
        }

        Client.OnConnectionLost += () => Core.Log.Error("Lost Connection to Ap");

        Client.OnConnectionEvent += _ =>
        {
            try
            {
                ItemsUnlocked.Clear();
                ChosenMap = (Map)(int)(long)Client.SlotData["map"];
                GameUUID = (string)Client.SlotData["uuid"];
                Core.OverrideSaveFile($"{Directory.GetCurrentDirectory()}/Archipelago/{GameUUID}");
                CheckGoal();
            }
            catch (Exception e) { Core.Log.Error(e); }
        };

        Client.ItemHandlerInitialized += handler => { handler.OnItemReceived += (item, _) => HandleItem(item); };

        Client.OnConnectionErrorReceived += (e, _) => Core.Log.Error(e);
    }

    [CanBeNull]
    public static string[] TryConnect(string addressPort, string password, string slotName)
    {
        var addressSplit = addressPort.Split(':');

        if (addressSplit.Length != 2) return ["Address Field is incorrect"];
        if (!int.TryParse(addressSplit[1], out var port)) return ["Port is incorrect"];

        var login = new LoginInfo(port, slotName, addressSplit[0], password);

        return Client.TryConnect(login, "Wand And Order", ItemsHandlingFlags.AllItems);
    }

    public static void SaveFile() => File.WriteAllText("ApConnection.json", JsonConvert.SerializeObject(Data));

    public static void Update()
    {
        try
        {
            if (Client is null) return;
            Client.UpdateConnection();

            if (!Client.IsConnected) return;
            Client.UpdateItemHandler();

            if (!UpdateItems) return;
            Core.Log.Msg("Update Items!");
            foreach (var item in Object.FindObjectsByType<ItemSetData>())
            {
                try
                {
                    var name = Submap.GetValueOrDefault(item.setName, item.setName);
                    var active = ItemsUnlocked.Contains(ContainerItemMap[name]);
                    foreach (var child in item.gameObject.GetChildren())
                    {
                        child.SetActive(active);
                    }
                }
                catch (Exception e) { Core.Log.Error(e); }

                // var go = pc.gameObject;
                // var active =
                //     ItemsUnlocked.Contains($"Unlock {PotionTypeToName[pc.potionCategoryType]} Potions")
                //     && ItemsUnlocked.Contains($"Unlock {PuzzleTypeToName[pc.sortingPuzzleType]} Puzzles");
                //
                // go.GetComponent<MeshRenderer>().enabled = active;
                // go.GetComponent<PotionController>().enabled = active;
                // go.GetComponent<CapsuleCollider>().enabled = active;
                // foreach (var child in go.GetChildren()) child.SetActive(active);
            }
            UpdateItems = false;
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    public static string MapLocation(string id)
    {
        id = $"{Core.Scene}{id}";
        try { return (ChosenMap switch { Map.Normal => NormalMapIds, _ => MegaMapIds })[id]; }
        catch (Exception e)
        {
            Core.Log.Error($"Error with [{ChosenMap}]::[{id}]");
            Core.Log.Error(e);
            return "";
        }
    }

    public static void SendLocation(string loc)
    {
        if (Client is null || !Client.IsConnected) return;
        if (!Client.IsMissingLocation(loc))
        {
            CheckGoal();
            return;
        }
        Client.SendLocation(loc);
        CheckGoal();
    }

    public static void CheckGoal()
    {
        if (Client is null) return;
        if (!Client.IsConnected) return;
        if (Client.MissingLocations.Any()) return;
        Client.TryGoal();
    }
}

public enum Map { Normal, Mega }