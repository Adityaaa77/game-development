using UnityEngine;

/// <summary>
/// GameInitialiser — bootstraps the scene on Start.
///
/// Responsibilities
/// ─────────────────
/// • Starts background music.
/// • Wires optional AudioManager callbacks to SlotMachineManager events
///   (keeps coupling low — audio bridge only; core logic has no audio dependency).
/// • Can be extended to handle save/load, analytics init, etc.
/// </summary>
public class GameInitialiser : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SlotMachineManager slotManager;
    [SerializeField] private bool               playMusicOnStart = true;

    private void Start()
    {
        if (playMusicOnStart && AudioManager.Instance != null)
            AudioManager.Instance.StartBGM();

        WireAudioEvents();
    }

    // ──────────────────────────────────────────────────────────────
    //  Audio bridge
    // ──────────────────────────────────────────────────────────────
    private void WireAudioEvents()
    {
        if (slotManager == null || AudioManager.Instance == null) return;

        slotManager.onSpinStarted.AddListener(AudioManager.Instance.PlaySpinStart);
        slotManager.onWin.AddListener(_ => AudioManager.Instance.PlayWin());
        slotManager.onBonusTriggered.AddListener(AudioManager.Instance.PlayBonus);
    }
}
