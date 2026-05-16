using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// BonusFeatureManager — handles the optional bonus round.
///
/// Bonus Round Flow
/// ─────────────────────────────────────────────────────────────────
/// 1. SlotMachineManager fires onBonusTriggered when three Bonus symbols land.
/// 2. This manager activates a "pick-a-box" mini-game overlay (wire up bonusPanel).
/// 3. The player taps one of <see cref="bonusBoxCount"/> boxes.
/// 4. A random prize multiplier is awarded and credited back via onBonusPayout.
///
/// You can swap the mini-game logic by overriding <see cref="RunBonusRoutine"/>.
/// </summary>
public class BonusFeatureManager : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Bonus Panel (assign a UI overlay GameObject)")]
    [SerializeField] private GameObject bonusPanel;

    [Header("Prize configuration")]
    [SerializeField] private int bonusBoxCount          = 5;
    [SerializeField] private int minBonusMultiplier     = 5;
    [SerializeField] private int maxBonusMultiplier     = 50;   // inclusive
    [SerializeField] private int baseBetForBonus        = 10;   // mirrors SlotMachineManager.betPerSpin

    [Header("Events")]
    public UnityEvent<int> onBonusPayout;                       // payout amount
    public UnityEvent      onBonusComplete;

    // ──────────────────────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────────────────────
    private bool   _bonusActive;
    private int    _pendingSelection = -1;  // set by UI button callbacks

    // ──────────────────────────────────────────────────────────────
    //  Entry point — call via SlotMachineManager.onBonusTriggered
    // ──────────────────────────────────────────────────────────────
    public void TriggerBonus()
    {
        if (_bonusActive)
        {
            Debug.LogWarning("[BonusFeatureManager] Bonus already active.");
            return;
        }
        StartCoroutine(RunBonusRoutine());
    }

    // ──────────────────────────────────────────────────────────────
    //  Bonus routine
    // ──────────────────────────────────────────────────────────────
    protected virtual IEnumerator RunBonusRoutine()
    {
        _bonusActive      = true;
        _pendingSelection = -1;

        // Show the bonus overlay
        if (bonusPanel != null)
            bonusPanel.SetActive(true);

        Debug.Log("[BonusFeatureManager] Bonus round started! Pick a box.");

        // Wait until a box is chosen (set via SelectBox)
        yield return new WaitUntil(() => _pendingSelection >= 0);

        // Resolve the prize
        int multiplier = Random.Range(minBonusMultiplier, maxBonusMultiplier + 1);
        int payout     = baseBetForBonus * multiplier;

        Debug.Log($"[BonusFeatureManager] Box {_pendingSelection} chosen. " +
                  $"Multiplier={multiplier}× Payout={payout}");

        onBonusPayout?.Invoke(payout);

        // Brief pause before hiding
        yield return new WaitForSeconds(1.5f);

        if (bonusPanel != null)
            bonusPanel.SetActive(false);

        _bonusActive = false;
        onBonusComplete?.Invoke();
    }

    // ──────────────────────────────────────────────────────────────
    //  Called by individual box UI buttons
    // ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Wire each box button's OnClick to this method, passing the box index (0-based).
    /// Example Inspector binding:  SelectBox (int) → 0, 1, 2 …
    /// </summary>
    public void SelectBox(int boxIndex)
    {
        if (!_bonusActive)
        {
            Debug.LogWarning("[BonusFeatureManager] No bonus active.");
            return;
        }
        _pendingSelection = boxIndex;
    }

    // ──────────────────────────────────────────────────────────────
    //  Read-only property for UI
    // ──────────────────────────────────────────────────────────────
    public bool IsBonusActive => _bonusActive;
    public int  BoxCount      => bonusBoxCount;
}
