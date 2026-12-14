using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WarehouseLootInventory : MonoBehaviour
{
    public Transform content;
    public InventoryDetailUI detail;
    public MaterialCatalogItem[] catalog;
    public int firstLootSlot;
    public Color emptyColor;
    private readonly List<InventoryItemData> displayedItems = new List<InventoryItemData>();
    private Font font;

    private void OnEnable()
    {
        StartCoroutine(RefreshAfterGrid());
    }

    private IEnumerator RefreshAfterGrid()
    {
        yield return null;
        foreach (var item in displayedItems) Destroy(item);
        displayedItems.Clear();
        var saved = RunLootBag.LoadWarehouse();
        var slots = content.GetComponentsInChildren<InventorySlotUI>();
        if (font == null) font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI" }, 24);
        var index = firstLootSlot;
        foreach (var entry in saved.items)
        {
            MaterialCatalogItem material = null;
            foreach (var item in catalog)
                if (item.itemId == entry.itemId) material = item;
            if (material == null || entry.amount <= 0 || index >= slots.Length) continue;
            var display = ScriptableObject.CreateInstance<InventoryItemData>();
            display.itemName = material.displayName;
            display.icon = material.icon;
            display.description = material.description + "\n\nOwned: " + entry.amount;
            displayedItems.Add(display);
            slots[index].Setup(display, detail);
            slots[index].GetComponent<Image>().color = material.qualityColor;
            Quantity(slots[index].transform).text = "x" + entry.amount;
            index++;
        }
        for (; index < slots.Length; index++)
        {
            slots[index].Setup(null, detail);
            slots[index].GetComponent<Image>().color = emptyColor;
            var label = slots[index].transform.Find("Loot Quantity");
            if (label != null) label.GetComponent<Text>().text = "";
        }
    }

    private Text Quantity(Transform slot)
    {
        var existing = slot.Find("Loot Quantity");
        if (existing != null) return existing.GetComponent<Text>();
        var go = new GameObject("Loot Quantity", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(slot, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-5, 4);
        rect.sizeDelta = new Vector2(85, 26);
        var text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = 22;
        text.alignment = TextAnchor.LowerRight;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void OnDestroy()
    {
        foreach (var item in displayedItems) Destroy(item);
    }
}
