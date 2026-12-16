using UnityEngine;
using UnityEngine.UI;

public class MainMenuUISfx : MonoBehaviour
{
    [SerializeField] AudioClip clickSound;
    [SerializeField, Range(0f, 1f)] float volume = .55f;
    AudioSource source;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            button.onClick.AddListener(PlayClick);
    }

    void PlayClick()
    {
        if (clickSound) AudioSource.PlayClipAtPoint(clickSound, Vector3.zero, volume);
    }
}
