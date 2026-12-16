using UnityEngine;

public enum MaterialQuality { Green, Blue, Purple, Red, Currency }

[CreateAssetMenu(menuName = "SDC/Catalog Item")]
public class MaterialCatalogItem : ScriptableObject
{
    public string itemId;
    public string displayName;
    public MaterialQuality quality;
    public string qualityName;
    public Color qualityColor;
    public Sprite icon;
    [Min(0)] public int value;
    [TextArea] public string description;
}
