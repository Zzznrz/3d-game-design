using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HarborDeath : MonoBehaviour
{
    Material sparks;

    void Awake()
    {
        RunLootBag.Items.Clear();
        LobbyInventoryReturn.openOnArrival = false;
        var interaction = FindAnyObjectByType<HarborInteraction>();
        interaction.enabled = false;
        interaction.backpack.Close();
        interaction.backpack.enabled = false;
        interaction.prompt.gameObject.SetActive(false);
        var player = GetComponent<HarborExplorer>();
        player.inputBlocked = true;
        player.enabled = false;
        GetComponent<HarborCombat>().enabled = false;
        foreach (var audio in GetComponents<AudioSource>()) audio.Stop();
        FindFirstObjectByType<HarborMusic>()?.PlayDeath();
        foreach (var renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = false;
        foreach (var enemy in FindObjectsByType<EmemyChase>()) enemy.enabled = false;
        foreach (var shot in FindObjectsByType<HarborPulse>()) Destroy(shot.gameObject);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        var dust = new GameObject("Dissolve").AddComponent<ParticleSystem>();
        dust.Stop();
        dust.transform.position = transform.position + Vector3.up;
        var main = dust.main;
        main.loop = false;
        main.startSize = new ParticleSystem.MinMaxCurve(.015f,.055f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(.2f,.85f);
        main.startSpeed = .85f;
        main.gravityModifier = -.2f;
        var shape = dust.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(.5f,1.65f,.35f);
        sparks = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        sparks.color = new Color(3,.05f,.02f);
        dust.GetComponent<Renderer>().sharedMaterial = sparks;
        dust.Emit(220);
        yield return new WaitForSecondsRealtime(.55f);

        var canvas = new GameObject("Defeat",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .5f;
        var shade = new GameObject("Black",typeof(Image)).GetComponent<Image>();
        shade.transform.SetParent(canvas.transform,false);
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        shade.rectTransform.sizeDelta = Vector2.zero;
        shade.color = Color.black;
        var title = Label(canvas.transform,"You Dead",124,48);
        title.color = new Color(.83f,.018f,.025f);
        title.fontStyle = FontStyle.Bold;
        var back = Label(canvas.transform,"Return to Main Menu",28,-110);
        back.rectTransform.sizeDelta = new Vector2(350,70);
        var button = back.gameObject.AddComponent<Button>();
        button.targetGraphic = back;
        var colors = button.colors;
        colors.highlightedColor = new Color(1,.35f,.32f);
        button.colors = colors;
        button.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
    }

    Text Label(Transform parent,string label,int size,int y)
    {
        var text = new GameObject(label,typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(parent,false);
        text.font = Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman","Liberation Serif","Arial"},size);
        text.fontSize = size;
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.rectTransform.sizeDelta = new Vector2(800,210);
        text.rectTransform.anchoredPosition = new Vector2(0,y);
        return text;
    }

    void OnDestroy()
    {
        Destroy(sparks);
    }
}
