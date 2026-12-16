using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HarborInteraction : MonoBehaviour
{
    public HarborExplorer player;
    public BackpackUI backpack;
    public Text prompt;
    public string searchPrompt;
    public string extractionPrompt;
    public HarborLootUI lootUI;
    private HarborInteractable[] targets;

    private void Start()
    {
        targets = FindObjectsByType<HarborInteractable>();
        prompt.font = Font.CreateDynamicFontFromOSFont(
            new[] { "PingFang SC", "Microsoft YaHei", "Noto Sans CJK SC", "Arial" }, 30);
        if (backpack.header != null) backpack.header.font = prompt.font;
    }

    private void Update()
    {
        if (player == null || backpack == null) return;
        var target = backpack.IsOpen ? null : FindNearest();
        prompt.gameObject.SetActive(target != null);
        if (target == null) return;
        prompt.text = target.label + "  " + (target.extraction ? extractionPrompt : searchPrompt);
        var keyboard = Keyboard.current;
        var pressed = keyboard != null && keyboard.fKey.wasPressedThisFrame;
        var mouse = Mouse.current;
        if (!pressed && target.extraction && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            var ray = Cursor.lockState == CursorLockMode.Locked
                ? player.followCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f))
                : player.followCamera.ScreenPointToRay(mouse.position.ReadValue());
            pressed = Physics.Raycast(ray, out var hit, 6f, ~(1 << 2))
                && hit.transform.IsChildOf(target.transform);
        }
        if (!pressed) return;
        if (target.extraction) Extract();
        else OpenChest(target);
    }

    public HarborInteractable FindNearest()
    {
        HarborInteractable nearest = null;
        var distance = float.MaxValue;
        foreach (var target in targets)
        {
            if (target == null || !target.gameObject.activeInHierarchy) continue;
            var delta = target.transform.position - player.transform.position;
            if (Mathf.Abs(delta.y) > 1.5f) continue;
            var length = delta.magnitude;
            if (length > target.interactionDistance || length >= distance) continue;
            var start = player.transform.position + Vector3.up * 1.3f;
            var end = target.transform.position + target.focusOffset;
            if (Physics.Linecast(start, end, out var hit, ~(1 << 2))
                && !hit.transform.IsChildOf(target.transform)) continue;
            nearest = target;
            distance = length;
        }
        return nearest;
    }

    public void OpenChest(HarborInteractable target)
    {
        backpack.Open();
        if (backpack.header != null) backpack.header.text = target.label;
        var chest = target.GetComponent<HarborLootChest>();
        if (lootUI != null && chest != null) lootUI.Open(chest);
        prompt.gameObject.SetActive(false);
    }

    public void Extract()
    {
        FindFirstObjectByType<HarborSfx>()?.PlayExtractionSuccess();
        RunLootBag.Deposit();
        LobbyInventoryReturn.openOnArrival = true;
        SceneManager.LoadScene("MainMenu");
    }
}
