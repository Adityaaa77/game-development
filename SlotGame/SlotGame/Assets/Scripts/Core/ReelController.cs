using System.Collections;
using UnityEngine;

/// <summary>
/// ReelController — manages the visual spin of a single reel column.
///
/// Architecture
/// ───────────────────────────────────────────────────────────────
/// • The reel is a vertical strip of symbol sprites parented under this
///   GameObject.  On each frame the strip scrolls downward; when a
///   symbol exits the bottom it is recycled to the top, creating the
///   classic "spinning drum" illusion.
/// • When StopSpin() is called the reel decelerates (ease-out) and
///   snaps to the requested symbol index in the centre slot.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ReelController : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Layout")]
    [Tooltip("Height (px) of one symbol cell.")]
    [SerializeField] private float symbolHeight = 150f;

    [Tooltip("How many symbol cells are visible in the reel window.")]
    [SerializeField] private int visibleSymbols = 3;

    [Header("Animation")]
    [SerializeField] private float spinSpeedMax    = 2400f;  // px / sec at full speed
    [SerializeField] private float accelerationTime = 0.25f; // seconds to reach full speed
    [SerializeField] private float decelerationTime = 0.35f; // seconds to stop from full speed
    [SerializeField] private AnimationCurve decelerationCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    [Header("Symbol items — ordered top-to-bottom in the strip")]
    [SerializeField] private ReelSymbol[] reelSymbols;       // assign prefabs in Inspector

    // ──────────────────────────────────────────────────────────────
    //  Private state
    // ──────────────────────────────────────────────────────────────
    private bool  _spinning;
    private float _currentSpeed;   // px / sec (positive = downward scroll)
    private float _stripOffset;    // accumulated scroll offset in px

    private int   _totalStrip;     // total height of the symbol strip
    private float _targetOffset;   // scroll position to align the winning symbol

    // ──────────────────────────────────────────────────────────────
    //  Unity lifecycle
    // ──────────────────────────────────────────────────────────────
    private void Awake()
    {
        Debug.Assert(reelSymbols != null && reelSymbols.Length > 0,
            $"[ReelController:{name}] reelSymbols array is empty!");

        _totalStrip = reelSymbols.Length * (int)symbolHeight;
        RefreshSymbolVisuals();
    }

    private void Update()
    {
        if (!_spinning) return;

        // Advance strip and wrap
        _stripOffset = (_stripOffset + _currentSpeed * Time.deltaTime) % _totalStrip;
        ApplyStripPosition();
    }

    // ──────────────────────────────────────────────────────────────
    //  Public API (called by SlotMachineManager)
    // ──────────────────────────────────────────────────────────────

    /// <summary>Begins the spin — accelerates to full speed.</summary>
    public void StartSpin()
    {
        _spinning = true;
        StartCoroutine(Accelerate());
    }

    /// <summary>
    /// Decelerates and lands on <paramref name="targetSymbolIndex"/>.
    /// Yields until the reel has fully stopped.
    /// </summary>
    public IEnumerator StopSpin(int targetSymbolIndex)
    {
        // Calculate the offset at which the target symbol sits centred in the window
        float targetPos = CalculateTargetOffset(targetSymbolIndex);

        // Ensure we always overshoot forward (never reverse)
        float extraRotations = _totalStrip * Mathf.Ceil(
            (_currentSpeed * decelerationTime) / _totalStrip + 1f);

        float decelerationDistance = extraRotations + targetPos - _stripOffset;
        if (decelerationDistance < 0) decelerationDistance += _totalStrip;

        float startOffset = _stripOffset;
        float elapsed     = 0f;

        while (elapsed < decelerationTime)
        {
            elapsed      += Time.deltaTime;
            float t       = Mathf.Clamp01(elapsed / decelerationTime);
            float eased   = decelerationCurve.Evaluate(t);

            // Lerp speed from max → 0 following the curve
            _currentSpeed = Mathf.Lerp(spinSpeedMax, 0f, eased);

            // Also directly drive the position so we land exactly on target
            _stripOffset  = (startOffset + decelerationDistance * t) % _totalStrip;
            ApplyStripPosition();

            yield return null;
        }

        // Snap perfectly
        _stripOffset  = targetPos % _totalStrip;
        _currentSpeed = 0f;
        _spinning     = false;
        ApplyStripPosition();

        // Update displayed symbols so the centred cell shows the winner
        RefreshSymbolVisuals();
        SnapToSymbol(targetSymbolIndex);
    }

    // ──────────────────────────────────────────────────────────────
    //  Private helpers
    // ──────────────────────────────────────────────────────────────

    private IEnumerator Accelerate()
    {
        float elapsed = 0f;
        while (elapsed < accelerationTime)
        {
            elapsed       += Time.deltaTime;
            _currentSpeed  = Mathf.Lerp(0f, spinSpeedMax,
                                Mathf.Clamp01(elapsed / accelerationTime));
            yield return null;
        }
        _currentSpeed = spinSpeedMax;
    }

    /// <summary>
    /// Moves all child symbol RectTransforms according to _stripOffset,
    /// recycling any that go out of the visible window.
    /// </summary>
    private void ApplyStripPosition()
    {
        for (int i = 0; i < reelSymbols.Length; i++)
        {
            float yPos = (i * symbolHeight - _stripOffset) % _totalStrip;
            if (yPos < -symbolHeight) yPos += _totalStrip; // wrap top-to-bottom

            reelSymbols[i].SetLocalY(yPos);
        }
    }

    /// <summary>
    /// Returns the strip offset (px) that places <paramref name="symbolIndex"/>
    /// in the centre visible slot.
    /// </summary>
    private float CalculateTargetOffset(int symbolIndex)
    {
        int centreSlot = visibleSymbols / 2;
        float centreY  = centreSlot * symbolHeight;
        return (symbolIndex * symbolHeight - centreY + _totalStrip) % _totalStrip;
    }

    /// <summary>Refreshes every symbol sprite from the SymbolDatabase.</summary>
    private void RefreshSymbolVisuals()
    {
        for (int i = 0; i < reelSymbols.Length; i++)
        {
            int symbolIndex = i % SymbolDatabase.Instance.SymbolCount;
            reelSymbols[i].SetSymbol(SymbolDatabase.Instance.GetSymbol(symbolIndex));
        }
    }

    /// <summary>Instantly positions the strip so <paramref name="symbolIndex"/> is centred.</summary>
    private void SnapToSymbol(int symbolIndex)
    {
        int centreSlot  = visibleSymbols / 2;
        int startIndex  = (symbolIndex - centreSlot + reelSymbols.Length) % reelSymbols.Length;

        for (int slot = 0; slot < visibleSymbols; slot++)
        {
            int src = (startIndex + slot) % reelSymbols.Length;
            int db  = (symbolIndex - centreSlot + slot + SymbolDatabase.Instance.SymbolCount)
                      % SymbolDatabase.Instance.SymbolCount;
            reelSymbols[src].SetSymbol(SymbolDatabase.Instance.GetSymbol(db));
            reelSymbols[src].SetLocalY(slot * symbolHeight);
        }
    }
}
