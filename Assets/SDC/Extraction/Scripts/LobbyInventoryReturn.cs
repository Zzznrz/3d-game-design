using UnityEngine;

public class LobbyInventoryReturn : MonoBehaviour
{
    public static bool openOnArrival;
    public GameObject inventoryPanel;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (!openOnArrival) return;
        openOnArrival = false;
        inventoryPanel.SetActive(true);
    }
}
