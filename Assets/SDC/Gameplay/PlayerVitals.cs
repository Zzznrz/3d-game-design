using UnityEngine;
using UnityEngine.UI;
public class PlayerVitals : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider fearBar;
    [SerializeField] private RectTransform lockedHealth;

    const int maxHealth = 100;
    int health = maxHealth;
    float fear;
    float recoveryTime;
    HarborMusic music;
    HarborSfx sfx;
    bool inCombat;

    public void MarkCombat()
    {
        recoveryTime = Time.time + 5f;
        if (!inCombat)
        {
            inCombat = true;
            music?.EnterCombat();
        }
    }

    void Update()
    {
        if (health <= 0) return;
        if (inCombat && Time.time >= recoveryTime)
        {
            inCombat = false;
            music?.ExitCombat();
        }
        if (fear <= 0) return;
        if (Time.time < recoveryTime) return;
        fear = Mathf.MoveTowards(fear, 0, 20f * Time.deltaTime);
        fearBar.value = fear;
    }

    public void UseMedicine()
    {
        if (health <= 0 || health >= maxHealth) return;
        var items = RunLootBag.Items;
        var stack = items.Find(s => s.item.itemId == "HealthGreen") ?? items.Find(s => s.item.itemId == "HealthBlue");
        if (stack == null) return;
        int amount = stack.item.itemId == "HealthGreen" ? 20 : 40;
        health = Mathf.Min(maxHealth, health + amount);
        if (--stack.amount == 0) items.Remove(stack);
        sfx?.PlayMedicineUse();
        RefreshBars();
    }

    void Start()
    {
        music = FindFirstObjectByType<HarborMusic>();
        sfx = FindFirstObjectByType<HarborSfx>();
        if (lockedHealth) lockedHealth.gameObject.SetActive(false);
        healthBar.maxValue = maxHealth;
        fearBar.maxValue = 100;
        RefreshBars();
    }

    public void TakeHit(int damage, string enemyName)
    {
        if (health == 0 || damage <= 0) return;
        MarkCombat();
        sfx?.PlayPlayerHurt();
        if (fear >= 100)
        {
            damage *= 2;
            fear = 0;
        }
        else fear = 100;

        health = Mathf.Max(0, health - damage);
        RefreshBars();
        if (health == 0) gameObject.AddComponent<HarborDeath>();
    }

    void RefreshBars()
    {
        healthBar.value = health;
        fearBar.value = fear;
    }
}
