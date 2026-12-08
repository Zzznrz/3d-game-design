using UnityEngine;
// 项目使用新版输入系统时，引用对应的键盘功能。
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
// 管理背包的打开和关闭，挂在一直启用的 Player HUD 上。
public class BackpackUI : MonoBehaviour
{
    // 在 Inspector 中拖入场景里的 Inventory Panel。
    [SerializeField] private GameObject inventoryPanel;

    //保存打开背包前的鼠标状态，关闭时恢复。
    private CursorLockMode previousLockMode;
    private bool previousCursorVisible;

    private void Start()
    {
        //开始游戏时默认隐藏背包。
        inventoryPanel.SetActive(false);
    }

    private void Update()
    {
        // 根据项目使用的输入系统，检测是否按下 Tab。
#if ENABLE_INPUT_SYSTEM
        bool pressedTab = Keyboard.current != null
            && Keyboard.current.tabKey.wasPressedThisFrame;
#else
        bool pressedTab = Input.GetKeyDown(KeyCode.Tab);
#endif

        // 按下 Tab 时，在打开和关闭之间切换。
        if (pressedTab)
        {
            if (inventoryPanel.activeSelf)
                Close();
            else
                Open();
        }
    }

    public void Open()
    {
        // 记录鼠标原来的状态
        previousLockMode = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        // 显示背包，并释放鼠标，方便点击物品。
        inventoryPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Close()
    {
        // 隐藏背包，并恢复之前的鼠标状态
        inventoryPanel.SetActive(false);
        Cursor.lockState = previousLockMode;
        Cursor.visible = previousCursorVisible;

    }
}
