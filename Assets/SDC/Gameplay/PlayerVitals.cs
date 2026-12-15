using UnityEngine;
using UnityEngine.UI;
public class PlayerVitals : MonoBehaviour
{
    // 在 Inspector 里分别拖入现有的血条和恐惧条
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider fearBar;
    //血条黑色部分为已经损失的血量上限
    [SerializeField] private RectTransform lockedHealth;

    // 玩家刚进入地图时，最多可以拥有100血
    private int maxHealth = 100;
    // 进入游戏地图满血，恐惧为零
    private int health = 100;
    private int fear = 0;

    private void Start()
    {
        // 进入地图时，把玩家的初始血量和恐惧值显示在HUD上。
        RefreshBars();
    }

    // 敌人每成功命中一次就调用一次，同时传入伤害和敌人的名字。
    public void TakeHit(int damage, string enemyName)
    {
        //玩家已经死亡或本次伤害无效时，跳过这次受击
        if (health == 0 || damage <= 0) return;

        //血量最低为0，每次命中增加1/4 恐惧， 最高为100.
        health = Mathf.Max(0,health - damage);
        fear = fear + 25;

        //恐惧值满时触发一次惩罚，然后从零累计。
        if(fear >= 100)
        {
            fear = 0;
            maxHealth = Mathf.Max(0, maxHealth - 10);
        }
        //血量上限耗尽时直接死亡，让血条归零。
        if(maxHealth == 0)
        {
            health = 0;
            Debug.Log("血量上限耗尽");
        }

        // 如果上限还有剩余，但当前血量被打光，就记录敌人
        else if(health == 0)
        {
            Debug.Log($"被{enemyName}击败");
        }
        // 同步两个状态条。
        RefreshBars();

        
    }

    //把玩家当前数值显示到HUD上。
    private void RefreshBars()
    {
        //先更新血量上限，再显示当前血量
        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        // 深灰色从当前上限的位置开始，一直覆盖到血条最右端。
        // 例如上限为 90 时，深灰色覆盖 90% 到 100%。
        float capRatio = Mathf.Clamp01(maxHealth / 100f);
        lockedHealth.anchorMin = new Vector2(capRatio, 0f);
        lockedHealth.anchorMax = Vector2.one;
        lockedHealth.offsetMin = Vector2.zero;
        lockedHealth.offsetMax = Vector2.zero;

        //恐惧条上限为100，只更新当前值。
        fearBar.value = fear;
    }

    //在运行模式下，可以从组件里模拟一次攻击。
    [ContextMenu("测试受击一次")]
    private void TestHit()
    {
        if (Application.isPlaying)
        {
            TakeHit(10, "测试敌人");
        }
    }
}
