using System.Collections.Generic;
using UnityEngine;

public class HarborLootChest : MonoBehaviour
{
    public MaterialCatalogItem[] catalog;
    public GameObject[] searchEffects;
    public Renderer[] indicatorLights;
    public Material searchedLightMaterial;
    public List<LootStack> contents = new List<LootStack>();
    public bool IsSearched { get; private set; }
    private bool generated;

    private void Start()
    {
        Generate();
    }

    public void Generate()
    {
        if (generated) return;
        generated = true;
        Add(Find("Coins"), Random.Range(20, 81));
        var medicine = Random.Range(0, 2) == 0 ? "Health" : "Mana";
        medicine += Random.Range(0, 2) == 0 ? "Green" : "Blue";
        Add(Find(medicine), 1);
        var count = Random.Range(2, 5);
        for (var i = 0; i < count; i++) Add(RollMaterial(), 1);
    }

    private MaterialCatalogItem Find(string id)
    {
        foreach (var item in catalog)
            if (item.itemId == id) return item;
        return null;
    }

    private MaterialCatalogItem RollMaterial()
    {
        var roll = Random.Range(0, 100);
        var quality = roll < 55 ? MaterialQuality.Green
            : roll < 85 ? MaterialQuality.Blue
            : roll < 97 ? MaterialQuality.Purple : MaterialQuality.Red;
        var pool = new List<MaterialCatalogItem>();
        foreach (var item in catalog)
            if (item.quality == quality) pool.Add(item);
        return pool[Random.Range(0, pool.Count)];
    }

    private void Add(MaterialCatalogItem item, int amount)
    {
        if (item == null) return;
        foreach (var stack in contents)
        {
            if (stack.item != item) continue;
            stack.amount += amount;
            return;
        }
        contents.Add(new LootStack(item, amount));
    }

    public void Search()
    {
        Generate();
        if (IsSearched) return;
        IsSearched = true;
        foreach (var effect in searchEffects)
            if (effect != null) effect.SetActive(false);
        foreach (var light in indicatorLights)
            if (light != null) light.sharedMaterial = searchedLightMaterial;
    }
}
