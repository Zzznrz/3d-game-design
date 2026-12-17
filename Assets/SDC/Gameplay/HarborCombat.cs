using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HarborCombat : MonoBehaviour
{
    HarborExplorer player;
    Slider energy;
    PlayerVitals vitals;
    AudioSource effects, charging;
    AudioClip report, burst;
    HarborSfx sfx;
    HarborRifle rifle;
    EmemyChase locked;
    float nextShot;
    float held;
    GameObject orb;
    CharacterController controller;
    float aimUntil;
    float warningUntil;

    void Start()
    {
        player = GetComponent<HarborExplorer>();
        vitals = GetComponent<PlayerVitals>();
        sfx = FindFirstObjectByType<HarborSfx>();
        energy = GameObject.Find("Imagination Bar").GetComponent<Slider>();
        effects = gameObject.AddComponent<AudioSource>();
        charging = gameObject.AddComponent<AudioSource>();
        report = Resources.Load<AudioClip>("PortAudio/Report");
        burst = Resources.Load<AudioClip>("PortAudio/Burst");
        charging.clip = Resources.Load<AudioClip>("PortAudio/Charge");
        charging.loop = true;
        effects.volume = .5f;
        charging.volume = .225f;
        energy.interactable = false;
        energy.value = 100;
        HarborGauge.Create(GameObject.Find("Health Bar").GetComponent<Slider>(), "HP", 0, new Color32(255,83,87,255), 5);
        HarborGauge.Create(energy, "MP", 1, new Color32(47,179,255,255), 5);
        HarborGauge.Create(GameObject.Find("Fear Bar").GetComponent<Slider>(), "FEAR", 2, new Color32(199,146,255,255), 1);
        rifle = gameObject.AddComponent<HarborRifle>();
        rifle.Setup(player);
        controller = GetComponent<CharacterController>();
        orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.GetComponent<Collider>().enabled = false;
        orb.transform.SetParent(transform);
        var glow = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        glow.color = new Color(.1f,2,5);
        orb.GetComponent<Renderer>().sharedMaterial = glow;
        orb.SetActive(false);
    }

    void LateUpdate()
    {
        var keys = Keyboard.current;
        var mouse = Mouse.current;
        bool active = !player.inputBlocked && Cursor.lockState == CursorLockMode.Locked
            && keys != null && mouse != null;
        rifle.JumpPose(!controller.isGrounded, player.VerticalSpeed);
        if (!active)
        {
            charging.Stop();
            orb.SetActive(false);
            held = 0;
            rifle.Pose(false, player.visual.forward);
            return;
        }
        if (locked && !locked.isActiveAndEnabled) locked = null;
        if (keys.qKey.wasPressedThisFrame) locked = locked ? null : SelectTarget();
        if (keys.hKey.wasPressedThisFrame && !orb.activeSelf) vitals.UseMedicine();
        if (keys.mKey.wasPressedThisFrame && !orb.activeSelf) Drink();
        if (mouse.rightButton.wasPressedThisFrame)
        {
            if (energy.value >= 20)
            {
                orb.SetActive(true);
                charging.pitch = .7f;
                charging.Play();
            }
            else warningUntil = Time.time + 1;
        }
        bool special = orb.activeSelf && mouse.rightButton.wasReleasedThisFrame;
        bool fire = !orb.activeSelf && mouse.leftButton.isPressed;
        if (orb.activeSelf && mouse.rightButton.isPressed) held += Time.deltaTime;
        float charge = Mathf.Min(Mathf.Clamp01((held-.2f)/1.5f), (energy.value-20)/20f);
        charge = Mathf.Max(0,charge);
        var camera = player.followCamera.transform;
        if (orb.activeSelf || fire) aimUntil = Time.time + .45f;
        var aim = locked ? (locked.Center - transform.position - Vector3.up).normalized : camera.forward;
        if (Time.time < aimUntil) player.visual.rotation = Quaternion.Euler(0, Quaternion.LookRotation(aim).eulerAngles.y, 0);
        rifle.Pose(Time.time < aimUntil, aim);
        if (orb.activeSelf)
        {
            charging.pitch = .7f + charge * 1.4f;
            orb.transform.position = rifle.tip.position;
            orb.transform.localScale = Vector3.one * (.32f + charge * .48f);
        }
        if (!special && (!fire || Time.time < nextShot)) return;
        if (special)
        {
            effects.PlayOneShot(burst, .68f + charge * .25f);
            energy.value -= 20 + Mathf.RoundToInt(charge * 20);
            charging.Stop();
            orb.SetActive(false);
            held = 0;
        }
        else
        {
            effects.PlayOneShot(report, .7f);
            nextShot = Time.time + .15f;
        }
        var target = camera.position + camera.forward * 100;
        float nearest = 100;
        foreach (var hit in Physics.RaycastAll(camera.position, camera.forward, 100, ~(1 << 2), QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(transform) || hit.distance >= nearest) continue;
            nearest = hit.distance;
            target = hit.point;
        }
        var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shot.GetComponent<Collider>().enabled = false;
        shot.transform.position = rifle.tip.position;
        vitals.MarkCombat();
        shot.AddComponent<HarborPulse>().Launch(target, special, transform, charge, false, locked);
    }

    EmemyChase SelectTarget()
    {
        var camera = player.followCamera;
        EmemyChase best = null;
        float score = float.MaxValue;
        foreach (var enemy in FindObjectsByType<EmemyChase>())
        {
            var point = camera.WorldToViewportPoint(enemy.Center);
            if (point.z <= 0 || point.x < 0 || point.x > 1 || point.y < 0 || point.y > 1) continue;
            if (Vector3.Distance(transform.position, enemy.Center) > 90) continue;
            if (Physics.Linecast(camera.transform.position, enemy.Center, out var hit, ~4, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(enemy.transform)) continue;
            float distance = new Vector2((point.x-.5f)*camera.aspect, point.y-.5f).sqrMagnitude;
            if (distance >= score) continue;
            score = distance;
            best = enemy;
        }
        return best;
    }

    void OnDestroy()
    {
        if (orb) Destroy(orb.GetComponent<Renderer>().sharedMaterial);
    }

    void Drink()
    {
        if (energy.value >= 100) return;
        var items = RunLootBag.Items;
        var stack = items.Find(s => s.item.itemId == "ManaGreen") ?? items.Find(s => s.item.itemId == "ManaBlue");
        if (stack == null) return;
        energy.value += stack.item.itemId == "ManaGreen" ? 20 : 40;
        if (--stack.amount == 0) items.Remove(stack);
        sfx?.PlayEnergyRestore();
    }

    void OnGUI()
    {
        if (!player || player.inputBlocked || Cursor.lockState != CursorLockMode.Locked) return;
        int x = Screen.width / 2, y = Screen.height / 2;
        GUI.DrawTexture(new Rect(x-2,y-2,4,4), Texture2D.whiteTexture);
        if (locked)
        {
            var point = player.followCamera.WorldToScreenPoint(locked.Center);
            if (point.z > 0)
            {
                GUI.color = new Color(1,.35f,.18f);
                GUI.Box(new Rect(point.x-32, Screen.height-point.y-39,64,24),"LOCKED");
                GUI.color = Color.white;
            }
        }
        if (Time.time < warningUntil) GUI.Label(new Rect(x-55,y+20,220,25), "Low energy [M]");
    }
}
