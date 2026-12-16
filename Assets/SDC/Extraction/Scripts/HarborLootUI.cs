using UnityEngine;
using UnityEngine.UI;

public class HarborLootUI : MonoBehaviour
{
    public BackpackUI backpack;
    public GameObject window;
    public Text title;
    public Text emptyMessage;
    public Text bagEmptyMessage;
    public Button takeAllButton;
    public Button[] chestButtons;
    public Image[] chestIcons;
    public Image[] chestBackgrounds;
    public Text[] chestNames;
    public Text[] chestAmounts;
    public GameObject[] bagRows;
    public Image[] bagIcons;
    public Image[] bagBackgrounds;
    public Text[] bagNames;
    public Text[] bagAmounts;
    private HarborLootChest currentChest;
    HarborSfx sfx;

    private void Start()
    {
        sfx = FindFirstObjectByType<HarborSfx>();
        RunLootBag.Items.Clear();
        var font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI", "Liberation Sans" }, 30);
        foreach (var text in window.GetComponentsInChildren<Text>(true)) text.font = font;
        window.SetActive(false);
    }

    private void Update()
    {
        if (!backpack.IsOpen)
        {
            window.SetActive(false);
            currentChest = null;
        }
        else if (!window.activeSelf) Open(null);
    }

    public void Open(HarborLootChest chest)
    {
        currentChest = chest;
        if (chest != null)
        {
            chest.Search();
            sfx?.PlayChestOpen();
        }
        window.SetActive(true);
        Refresh();
    }

    public void Take(int index)
    {
        if (currentChest == null || index >= currentChest.contents.Count) return;
        var stack = currentChest.contents[index];
        RunLootBag.Add(stack.item, stack.amount);
        sfx?.PlayItemPickup();
        currentChest.contents.RemoveAt(index);
        Refresh();
    }

    public void TakeAll()
    {
        if (currentChest == null) return;
        foreach (var stack in currentChest.contents) RunLootBag.Add(stack.item, stack.amount);
        sfx?.PlayReward();
        currentChest.contents.Clear();
        Refresh();
    }

    public void Close()
    {
        backpack.Close();
        window.SetActive(false);
        currentChest = null;
    }

    private void Refresh()
    {
        title.text = currentChest == null ? "Backpack" : currentChest.GetComponent<HarborInteractable>().label;
        var count = currentChest == null ? 0 : currentChest.contents.Count;
        emptyMessage.gameObject.SetActive(count == 0);
        emptyMessage.text = currentChest == null ? "Open a crate to search for loot." : "Empty - no items left.";
        takeAllButton.interactable = count > 0;
        bagEmptyMessage.gameObject.SetActive(RunLootBag.Items.Count == 0);
        for (var i = 0; i < chestButtons.Length; i++)
        {
            chestButtons[i].gameObject.SetActive(i < count);
            if (i >= count) continue;
            var stack = currentChest.contents[i];
            chestIcons[i].sprite = stack.item.icon;
            chestNames[i].text = stack.item.displayName;
            chestAmounts[i].text = "x" + stack.amount;
            chestBackgrounds[i].color = Color.Lerp(new Color(.04f, .12f, .2f), stack.item.qualityColor, .48f);
        }
        for (var i = 0; i < bagRows.Length; i++)
        {
            bagRows[i].SetActive(i < RunLootBag.Items.Count);
            if (i >= RunLootBag.Items.Count) continue;
            var stack = RunLootBag.Items[i];
            bagIcons[i].sprite = stack.item.icon;
            bagNames[i].text = stack.item.displayName;
            bagAmounts[i].text = "x" + stack.amount;
            bagBackgrounds[i].color = Color.Lerp(new Color(.04f, .12f, .2f), stack.item.qualityColor, .35f);
        }
    }
}
