using System.Collections;
using UnityEngine;

/// <summary>
/// WinAnimator — adds juice to win moments.
///
/// Features
/// ─────────
/// • Screen shake (camera or RectTransform punch)
/// • Symbol pulse scale on winning cells
/// • Coin-burst particle trigger (if a ParticleSystem is assigned)
///
/// Attach to any persistent GameObject; call methods via event binding.
/// </summary>
public class WinAnimator : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Reel Frame (punched on win)")]
    [SerializeField] private RectTransform reelFrameRect;

    [Header("Coin burst particle")]
    [SerializeField] private ParticleSystem coinBurst;

    [Header("Shake settings")]
    [SerializeField] private float shakeMagnitude = 12f;
    [SerializeField] private float shakeDuration  = 0.45f;

    [Header("Symbol scale pulse")]
    [SerializeField] private float pulseScale    = 1.25f;
    [SerializeField] private float pulseDuration = 0.2f;

    // ──────────────────────────────────────────────────────────────
    //  Public API — wire to SlotMachineManager events
    // ──────────────────────────────────────────────────────────────

    /// <summary>Called on any win.</summary>
    public void PlayWinEffect(int amount)
    {
        if (reelFrameRect != null)
            StartCoroutine(ShakeRect(reelFrameRect));

        coinBurst?.Play();
    }

    /// <summary>Pulses the scale of a specific ReelSymbol (call per winning cell).</summary>
    public void PulseSymbol(ReelSymbol symbol)
    {
        if (symbol != null)
            StartCoroutine(PulseTransform(symbol.transform));
    }

    // ──────────────────────────────────────────────────────────────
    //  Coroutines
    // ──────────────────────────────────────────────────────────────
    private IEnumerator ShakeRect(RectTransform rect)
    {
        Vector2 origin  = rect.anchoredPosition;
        float   elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float diminish = 1f - (elapsed / shakeDuration);  // fades out

            rect.anchoredPosition = origin + Random.insideUnitCircle * shakeMagnitude * diminish;
            elapsed += Time.deltaTime;
            yield return null;
        }

        rect.anchoredPosition = origin;
    }

    private IEnumerator PulseTransform(Transform t)
    {
        Vector3 original = t.localScale;
        Vector3 target   = original * pulseScale;

        // Scale up
        float elapsed = 0f;
        while (elapsed < pulseDuration)
        {
            t.localScale  = Vector3.Lerp(original, target, elapsed / pulseDuration);
            elapsed      += Time.deltaTime;
            yield return null;
        }

        // Scale back down
        elapsed = 0f;
        while (elapsed < pulseDuration)
        {
            t.localScale  = Vector3.Lerp(target, original, elapsed / pulseDuration);
            elapsed      += Time.deltaTime;
            yield return null;
        }

        t.localScale = original;
    }
}
