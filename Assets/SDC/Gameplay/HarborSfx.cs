using UnityEngine;
using UnityEngine.UI;

public class HarborSfx : MonoBehaviour
{
    [SerializeField] AudioClip uiClick;
    [SerializeField] AudioClip chestOpen;
    [SerializeField] AudioClip itemPickup;
    [SerializeField] AudioClip medicineUse;
    [SerializeField] AudioClip energyRestore;
    [SerializeField] AudioClip reward;
    [SerializeField] AudioClip playerHurt;
    [SerializeField] AudioClip enemyHit;
    [SerializeField] AudioClip enemyDeath;
    [SerializeField] AudioClip extractionSuccess;
    [SerializeField, Range(0f, 1f)] float volume = .65f;
    [SerializeField] bool bindUiButtons = true;

    AudioSource source;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        if (bindUiButtons)
            foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                button.onClick.AddListener(PlayUIClick);
    }

    public void PlayUIClick() => Play(uiClick);
    public void PlayChestOpen() => Play(chestOpen);
    public void PlayItemPickup() => Play(itemPickup);
    public void PlayMedicineUse() => Play(medicineUse);
    public void PlayEnergyRestore() => Play(energyRestore);
    public void PlayReward() => Play(reward);
    public void PlayPlayerHurt() => Play(playerHurt);
    public void PlayEnemyHit() => Play(enemyHit);
    public void PlayEnemyDeath() => Play(enemyDeath);
    public void PlayExtractionSuccess() => Play(extractionSuccess);

    void Play(AudioClip clip)
    {
        if (clip) source.PlayOneShot(clip, volume);
    }
}
