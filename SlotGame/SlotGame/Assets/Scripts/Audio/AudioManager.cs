using UnityEngine;

/// <summary>
/// AudioManager — centralised sound playback for the slot machine.
///
/// Usage
/// ─────
/// Call AudioManager.Instance.PlaySpin(), PlayWin(), etc. from any script.
/// All clips are assigned in the Inspector; the manager is a persistent singleton.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Singleton
    // ──────────────────────────────────────────────────────────────
    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _source = GetComponent<AudioSource>();
    }

    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Clips")]
    [SerializeField] private AudioClip clipSpinStart;
    [SerializeField] private AudioClip clipReelStop;
    [SerializeField] private AudioClip clipWin;
    [SerializeField] private AudioClip clipJackpot;
    [SerializeField] private AudioClip clipBonus;
    [SerializeField] private AudioClip clipButtonClick;

    [Header("Background Music")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] [Range(0f, 1f)] private float bgmVolume = 0.35f;

    private AudioSource _source;
    private AudioSource _bgmSource;

    // ──────────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────────
    public void PlaySpinStart()    => PlayOneShot(clipSpinStart);
    public void PlayReelStop()     => PlayOneShot(clipReelStop);
    public void PlayWin()          => PlayOneShot(clipWin);
    public void PlayJackpot()      => PlayOneShot(clipJackpot);
    public void PlayBonus()        => PlayOneShot(clipBonus);
    public void PlayButtonClick()  => PlayOneShot(clipButtonClick);

    /// <summary>Starts looping background music (called from GameInitialiser).</summary>
    public void StartBGM()
    {
        if (bgmClip == null) return;

        if (_bgmSource == null)
        {
            _bgmSource        = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop   = true;
            _bgmSource.volume = bgmVolume;
        }

        _bgmSource.clip = bgmClip;
        _bgmSource.Play();
    }

    public void StopBGM()
    {
        _bgmSource?.Stop();
    }

    // ──────────────────────────────────────────────────────────────
    //  Private helpers
    // ──────────────────────────────────────────────────────────────
    private void PlayOneShot(AudioClip clip)
    {
        if (clip != null)
            _source.PlayOneShot(clip);
    }
}
