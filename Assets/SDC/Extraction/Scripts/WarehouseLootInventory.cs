using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WarehouseLootInventory : MonoBehaviour
{
    public Transform content;
    public InventoryDetailUI detail;
    public MaterialCatalogItem[] catalog;
    public int firstLootSlot;
    public Color emptyColor;
    private Font font;

    private void OnEnable()
    {
        StartCoroutine(RefreshAfterGrid());
    }

    private IEnumerator RefreshAfterGrid()
    {
        yield return null;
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
            slots[index].Setup(material, entry.amount, detail);
            slots[index].GetComponent<Image>().color = material.qualityColor;
            Quantity(slots[index].transform).text = "x" + entry.amount;
            index++;
        }
        for (; index < slots.Length; index++)
        {
            slots[index].Setup(null, 0, detail);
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

}
