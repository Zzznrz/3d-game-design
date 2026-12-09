using UnityEngine;
using UnityEngine.SceneManagement;
// 负责从开始菜单进入游戏地图。
public class MainMenuSceneLoader : MonoBehaviour
{
    // 这个方法会由 Start 按钮的 On Click 事件调用。
    public void OpenGameMap()
    {
        // 按场景名称加载 GameMap，替换当前的 MainMenu 场景。
        SceneManager.LoadScene("OulaHarbor");
    }
}
