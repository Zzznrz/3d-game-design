using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BackpackUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    public Text header;
    private HarborExplorer explorer;
    private CursorLockMode previousLockMode;
    private bool previousCursorVisible;
    public GameObject Panel => inventoryPanel;
    public bool IsOpen => inventoryPanel != null && inventoryPanel.activeSelf;

    private void Start()
    {
        explorer = FindFirstObjectByType<HarborExplorer>();
        inventoryPanel.SetActive(false);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.tabKey.wasPressedThisFrame)
        {
            if (IsOpen) Close();
            else Open();
        }
        else if (IsOpen && keyboard.escapeKey.wasPressedThisFrame) Close();
    }

    public void Open()
    {
        if (IsOpen) return;
        previousLockMode = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        inventoryPanel.SetActive(true);
        if (header != null) header.text = "\u4ed3\u5e93";
        if (explorer != null) explorer.inputBlocked = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Close()
    {
        if (!IsOpen) return;
        inventoryPanel.SetActive(false);
        if (explorer != null) explorer.inputBlocked = false;
        Cursor.lockState = previousLockMode;
        Cursor.visible = previousCursorVisible;
    }
}
