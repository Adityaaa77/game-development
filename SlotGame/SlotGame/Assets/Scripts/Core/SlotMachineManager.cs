using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// SlotMachineManager — central controller for the slot machine.
/// Orchestrates spin flow: validates bet → triggers reel spins →
/// evaluates outcome → applies payout / bonus.
/// </summary>
public class SlotMachineManager : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector references
    // ──────────────────────────────────────────────────────────────
    [Header("Reels")]
    [SerializeField] private ReelController[] reels;          // Left, Centre, Right

    [Header("Game Settings")]
    [SerializeField] private int startingCredits  = 1000;
    [SerializeField] private int betPerSpin       = 10;
    [SerializeField] private float reelStopDelay  = 0.4f;    // seconds between each reel stopping

    [Header("Events — wired in Inspector or via code")]
    public UnityEvent<int>    onCreditsChanged;               // new credit total
    public UnityEvent<int>    onWin;                          // payout amount
    public UnityEvent         onLose;
    public UnityEvent         onBonusTriggered;
    public UnityEvent         onSpinStarted;
    public UnityEvent         onSpinFinished;

    // ──────────────────────────────────────────────────────────────
    //  Private state
    // ──────────────────────────────────────────────────────────────
    private int  _credits;
    private bool _isSpinning;

    // ──────────────────────────────────────────────────────────────
    //  Unity lifecycle
    // ──────────────────────────────────────────────────────────────
    private void Awake()
    {
        Debug.Assert(reels != null && reels.Length == 3,
            "[SlotMachineManager] Exactly 3 ReelControllers must be assigned.");

        _credits = startingCredits;
    }

    private void Start()
    {
        onCreditsChanged?.Invoke(_credits);
    }

    // ──────────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────────

    /// <summary>Called by the Spin button UI element.</summary>
    public void RequestSpin()
    {
        if (_isSpinning)
        {
            Debug.Log("[SlotMachineManager] Spin already in progress — ignoring request.");
            return;
        }

        if (_credits < betPerSpin)
        {
            Debug.Log("[SlotMachineManager] Insufficient credits.");
            return;
        }

        DeductBet();
        StartCoroutine(SpinSequence());
    }

    /// <summary>Adds credits (e.g. from a "buy credits" flow or test harness).</summary>
    public void AddCredits(int amount)
    {
        _credits += amount;
        onCreditsChanged?.Invoke(_credits);
    }

    // ──────────────────────────────────────────────────────────────
    //  Core spin flow
    // ──────────────────────────────────────────────────────────────
    private IEnumerator SpinSequence()
    {
        _isSpinning = true;
        onSpinStarted?.Invoke();

        // 1. Determine final symbols via RNG before animation starts
        //    (guarantees outcome is independent of timing).
        int[] results = GenerateResults();

        // 2. Start all reels spinning simultaneously.
        foreach (var reel in reels)
            reel.StartSpin();

        // 3. Stop reels one at a time for dramatic effect.
        for (int i = 0; i < reels.Length; i++)
        {
            yield return new WaitForSeconds(reelStopDelay);
            yield return StartCoroutine(reels[i].StopSpin(results[i]));
        }

        // 4. Evaluate & pay out.
        EvaluateOutcome(results);

        _isSpinning = false;
        onSpinFinished?.Invoke();
    }

    // ──────────────────────────────────────────────────────────────
    //  RNG — uses Unity's Random (seeded by OS entropy at runtime)
    // ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns one random symbol index per reel.
    /// Centralised here so weighting / bonus logic can be injected easily.
    /// </summary>
    private int[] GenerateResults()
    {
        int symbolCount = SymbolDatabase.Instance.SymbolCount;
        int[] results   = new int[reels.Length];

        for (int i = 0; i < reels.Length; i++)
            results[i] = Random.Range(0, symbolCount);

        return results;
    }

    // ──────────────────────────────────────────────────────────────
    //  Win evaluation
    // ──────────────────────────────────────────────────────────────
    private void EvaluateOutcome(int[] results)
    {
        // ── Jackpot: all three identical ─────────────────────────
        if (results[0] == results[1] && results[1] == results[2])
        {
            SymbolData symbol  = SymbolDatabase.Instance.GetSymbol(results[0]);
            int        payout  = CalculatePayout(symbol, true);

            ApplyPayout(payout);
            onWin?.Invoke(payout);

            // Bonus symbol check
            if (symbol.isBonus)
                onBonusTriggered?.Invoke();

            Debug.Log($"[SlotMachineManager] JACKPOT! Symbol={symbol.symbolName} Payout={payout}");
            return;
        }

        // ── Partial: two matching ────────────────────────────────
        int partialPayout = CheckPartialMatch(results);
        if (partialPayout > 0)
        {
            ApplyPayout(partialPayout);
            onWin?.Invoke(partialPayout);
            Debug.Log($"[SlotMachineManager] Partial match. Payout={partialPayout}");
            return;
        }

        // ── No match ─────────────────────────────────────────────
        onLose?.Invoke();
        Debug.Log("[SlotMachineManager] No match. Better luck next time!");
    }

    /// <summary>
    /// Checks for any two-symbol match and returns a small consolation payout,
    /// or 0 if there is no partial match.
    /// </summary>
    private int CheckPartialMatch(int[] results)
    {
        for (int i = 0; i < results.Length; i++)
        {
            for (int j = i + 1; j < results.Length; j++)
            {
                if (results[i] == results[j])
                {
                    SymbolData symbol = SymbolDatabase.Instance.GetSymbol(results[i]);
                    return CalculatePayout(symbol, false);
                }
            }
        }
        return 0;
    }

    /// <param name="jackpot">true = all-three match multiplier; false = two-match multiplier</param>
    private int CalculatePayout(SymbolData symbol, bool jackpot)
    {
        float multiplier = jackpot ? symbol.jackpotMultiplier : symbol.partialMultiplier;
        return Mathf.RoundToInt(betPerSpin * multiplier);
    }

    // ──────────────────────────────────────────────────────────────
    //  Credit helpers
    // ──────────────────────────────────────────────────────────────
    private void DeductBet()
    {
        _credits -= betPerSpin;
        onCreditsChanged?.Invoke(_credits);
    }

    private void ApplyPayout(int amount)
    {
        _credits += amount;
        onCreditsChanged?.Invoke(_credits);
    }
}
