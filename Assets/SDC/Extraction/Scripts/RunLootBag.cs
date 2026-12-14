using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LootStack
{
    public MaterialCatalogItem item;
    public int amount;

    public LootStack(MaterialCatalogItem item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}

[Serializable]
public class StoredLoot
{
    public string itemId;
    public int amount;
}

[Serializable]
public class StoredLootList
{
    public List<StoredLoot> items = new List<StoredLoot>();
}

public static class RunLootBag
{
    public const string SaveKey = "SDC.WarehouseLoot.v1";
    public static readonly List<LootStack> Items = new List<LootStack>();

    public static void Add(MaterialCatalogItem item, int amount)
    {
        foreach (var stack in Items)
        {
            if (stack.item != item) continue;
            stack.amount += amount;
            return;
        }
        Items.Add(new LootStack(item, amount));
    }

    public static StoredLootList LoadWarehouse()
    {
        var json = PlayerPrefs.GetString(SaveKey, "");
        return string.IsNullOrEmpty(json) ? new StoredLootList() : JsonUtility.FromJson<StoredLootList>(json);
    }

    public static void Deposit()
    {
        var saved = LoadWarehouse();
        foreach (var stack in Items)
        {
            StoredLoot entry = null;
            foreach (var stored in saved.items)
                if (stored.itemId == stack.item.itemId) entry = stored;
            if (entry == null)
            {
                entry = new StoredLoot { itemId = stack.item.itemId };
                saved.items.Add(entry);
            }
            entry.amount += stack.amount;
        }
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(saved));
        PlayerPrefs.Save();
        Items.Clear();
    }
}
