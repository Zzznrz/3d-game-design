using UnityEngine;
using UnityEngine.UI;

public class HarborGauge : MaskableGraphic
{
    Slider source;
    int segments;
    static readonly Color32 Ink = new Color32(10,12,18,250);

    public static void Create(Slider slider, string label, int row, Color32 tint, int ticks)
    {
        var group = slider.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = false;
        var gauge = new GameObject(label + " Gauge",typeof(RectTransform),typeof(CanvasRenderer)).AddComponent<HarborGauge>();
        var rect = gauge.rectTransform;
        rect.SetParent(slider.transform.parent,false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(44-row*7,-36-row*30);
        rect.sizeDelta = new Vector2(234-row*24,26);
        gauge.source = slider;
        gauge.raycastTarget = false;
        gauge.color = tint;
        gauge.segments = ticks;
        slider.onValueChanged.AddListener(_ => gauge.SetVerticesDirty());
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (!source) return;
        float w = rectTransform.rect.width;
        Strip(mesh,0,w-8,0,26,8,Ink);
        float width = w-16;
        Strip(mesh,5,width,4,18,6,new Color32(56,61,73,255));
        float fill = width * Mathf.Clamp01(source.value / 100);
        if (fill > 0)
        {
            Strip(mesh,5,fill,4,18,6,color);
            Strip(mesh,10,fill,4,3,1,new Color32(255,255,255,85));
        }
        for (int i=1;i<segments;i++)
            Strip(mesh,4+width*i/segments,2,4,18,6,Ink);
    }

    static void Strip(VertexHelper mesh,float x,float width,float y,float height,float skew,Color32 tint)
    {
        int i = mesh.currentVertCount;
        mesh.AddVert(new Vector3(x+skew,-y),tint,Vector2.zero);
        mesh.AddVert(new Vector3(x+skew+width,-y),tint,Vector2.zero);
        mesh.AddVert(new Vector3(x+width,-y-height),tint,Vector2.zero);
        mesh.AddVert(new Vector3(x,-y-height),tint,Vector2.zero);
        mesh.AddTriangle(i,i+1,i+2);
        mesh.AddTriangle(i,i+2,i+3);
    }
}
