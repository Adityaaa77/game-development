using UnityEngine;

// ══════════════════════════════════════════════════════════════════
//  SymbolData  — ScriptableObject defining one slot symbol
// ══════════════════════════════════════════════════════════════════

/// <summary>
/// Create via  Assets ▶ Create ▶ SlotGame ▶ Symbol Data
///
/// Each asset represents one type of symbol (Cherry, Bell, Seven, Wild, Bonus …).
/// Configure payout multipliers and set isBonus to flag the bonus-trigger symbol.
/// </summary>
[CreateAssetMenu(fileName = "New Symbol", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [Header("Identification")]
    public string symbolName = "Symbol";

    [Header("Visuals")]
    public Sprite sprite;

    [Header("Payouts (× bet per spin)")]
    [Tooltip("Multiplier when all three reels show this symbol.")]
    public float jackpotMultiplier  = 10f;

    [Tooltip("Multiplier when exactly two reels show this symbol.")]
    public float partialMultiplier  = 1.5f;

    [Header("Bonus")]
    [Tooltip("If true, a three-of-a-kind triggers the bonus feature.")]
    public bool isBonus = false;
}


// ══════════════════════════════════════════════════════════════════
//  SymbolDatabase  — runtime registry for all symbols
// ══════════════════════════════════════════════════════════════════

/// <summary>
/// Singleton that holds the ordered list of SymbolData assets used by all reels.
///
/// Usage
/// ─────
/// 1. Attach this script to a persistent GameObject (e.g. "GameConfig").
/// 2. Drag all SymbolData assets into the <c>symbols</c> list in the Inspector,
///    in the order you want them to appear on the reel strip.
/// </summary>
public class SymbolDatabase : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Singleton
    // ──────────────────────────────────────────────────────────────
    public static SymbolDatabase Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("All symbols in reel order (index 0 = top)")]
    [SerializeField] private SymbolData[] symbols;

    // ──────────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────────

    /// <summary>Total number of unique symbols.</summary>
    public int SymbolCount => symbols.Length;

    /// <summary>Returns the SymbolData at the given index (wraps safely).</summary>
    public SymbolData GetSymbol(int index)
    {
        Debug.Assert(symbols != null && symbols.Length > 0,
            "[SymbolDatabase] No symbols assigned!");

        return symbols[index % symbols.Length];
    }

    /// <summary>Returns the index of the first symbol matching <paramref name="symbolName"/>.</summary>
    public int GetIndexByName(string symbolName)
    {
        for (int i = 0; i < symbols.Length; i++)
            if (symbols[i].symbolName == symbolName) return i;

        Debug.LogWarning($"[SymbolDatabase] Symbol '{symbolName}' not found.");
        return 0;
    }
}
