using Archipelago.MultiClient.Net.Models;

namespace WandNPelago.Archipelago;

public static class ItemHandler
{
    public static HashSet<string> ItemsUnlocked = [];
    public static bool UpdateItems;

    public static void HandleItem(ItemInfo item)
    {
        if (item.ItemName is "Dust Bnuy") return;
        ItemsUnlocked.Add(item.ItemName);
        UpdateItems = true;
    }
}