using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MaterialCatalogUI : MonoBehaviour
{
    public MaterialCatalogItem[] items = new MaterialCatalogItem[0];
    public Image detailIcon;
    public Image qualityStripe;
    public Text itemName;
    public Text itemQuality;
    public Text itemDescription;
    public Outline[] cardOutlines;
    public ScrollRect itemScroll;

    private void Awake()
    {
        var font = Font.CreateDynamicFontFromOSFont(
            new[] { "Arial", "Liberation Sans", "Segoe UI" }, 32);
        foreach (var text in GetComponentsInChildren<Text>(true)) text.font = font;
    }

    private void OnEnable()
    {
        if (itemScroll != null) itemScroll.verticalNormalizedPosition = 1f;
        if (items.Length > 0) Show(0);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Show(int index)
    {
        if (index < 0 || index >= items.Length || items[index] == null) return;
        var item = items[index];
        detailIcon.sprite = item.icon;
        itemName.text = item.displayName;
        itemQuality.text = item.qualityName;
        itemQuality.color = item.qualityColor;
        itemDescription.text = item.description;
        qualityStripe.color = item.qualityColor;
        for (var i = 0; i < cardOutlines.Length; i++)
            cardOutlines[i].effectDistance = Vector2.one * (i == index ? 4f : 1.5f);
    }
}
