using UnityEngine;

public class HarborMusic : MonoBehaviour
{
    [SerializeField] AudioClip explorationMusic;
    [SerializeField] AudioClip combatMusic;
    [SerializeField] AudioClip deathMusic;
    [SerializeField, Range(0f, 1f)] float explorationVolume = .3f;
    [SerializeField, Range(0f, 1f)] float combatVolume = .3f;
    [SerializeField, Range(0f, 1f)] float deathVolume = .35f;
    [SerializeField] float fadeSpeed = 2.5f;

    AudioSource explorationSource;
    AudioSource combatSource;
    AudioSource deathSource;
    bool inCombat;
    bool isDead;

    void Awake()
    {
        explorationSource = CreateSource("Exploration Music", explorationMusic);
        combatSource = CreateSource("Combat Music", combatMusic);
        deathSource = CreateSource("Death Music", deathMusic);
        explorationSource.volume = explorationVolume;
        explorationSource.Play();
    }

    void Update()
    {
        var explorationTarget = isDead ? 0f : (inCombat ? 0f : explorationVolume);
        var combatTarget = isDead ? 0f : (inCombat ? combatVolume : 0f);
        var deathTarget = isDead ? deathVolume : 0f;
        explorationSource.volume = Mathf.MoveTowards(explorationSource.volume, explorationTarget, fadeSpeed * Time.deltaTime);
        combatSource.volume = Mathf.MoveTowards(combatSource.volume, combatTarget, fadeSpeed * Time.deltaTime);
        deathSource.volume = Mathf.MoveTowards(deathSource.volume, deathTarget, fadeSpeed * Time.deltaTime);

        if (!inCombat && combatSource.volume <= .001f && combatSource.isPlaying)
            combatSource.Stop();
    }

    public void EnterCombat()
    {
        inCombat = true;
        if (!combatSource.isPlaying)
            combatSource.Play();
    }

    public void ExitCombat()
    {
        inCombat = false;
        if (!explorationSource.isPlaying)
            explorationSource.Play();
    }

    public void PlayDeath()
    {
        isDead = true;
        inCombat = false;
        if (!deathSource.isPlaying)
            deathSource.Play();
    }

    AudioSource CreateSource(string sourceName, AudioClip clip)
    {
        var sourceObject = new GameObject(sourceName);
        sourceObject.transform.SetParent(transform, false);
        var source = sourceObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }
}
