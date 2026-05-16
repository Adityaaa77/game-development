using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIController — drives all HUD elements: credit display, win banner,
/// spin button state, and win-line flash animation.
///
/// Wire-up
/// ───────
/// • Assign each serialized field in the Inspector.
/// • Subscribe to SlotMachineManager events in the Inspector (or via code).
/// </summary>
public class UIController : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("HUD Text")]
    [SerializeField] private TMP_Text creditsLabel;   // "CREDITS: 1000"
    [SerializeField] private TMP_Text winAmountLabel; // hidden when 0

    [Header("Buttons")]
    [SerializeField] private Button   spinButton;

    [Header("Win Banner")]
    [SerializeField] private GameObject winBannerRoot;         // parent to show/hide
    [SerializeField] private TMP_Text   winBannerAmountLabel;  // large win amount
    [SerializeField] private Animator   winBannerAnimator;     // plays "WinPulse" trigger

    [Header("Bonus Banner")]
    [SerializeField] private GameObject bonusBannerRoot;

    [Header("Win Line Highlight")]
    [SerializeField] private Image[]    winLineImages;  // horizontal line sprites per reel row
    [SerializeField] private Color      winLineColor    = new Color(1f, 0.85f, 0f, 1f);
    [SerializeField] private float      winLineBlinkDuration = 2f;
    [SerializeField] private float      winLineBlinkInterval = 0.2f;

    // ──────────────────────────────────────────────────────────────
    //  Unity lifecycle
    // ──────────────────────────────────────────────────────────────
    private void Awake()
    {
        HideWinBanner();
        HideBonusBanner();
        SetWinLineVisible(false);
    }

    // ──────────────────────────────────────────────────────────────
    //  Event handlers — connect these to SlotMachineManager events
    // ──────────────────────────────────────────────────────────────

    /// <summary>Called by SlotMachineManager.onCreditsChanged.</summary>
    public void OnCreditsChanged(int newCredits)
    {
        if (creditsLabel != null)
            creditsLabel.text = $"CREDITS\n{newCredits:N0}";
    }

    /// <summary>Called by SlotMachineManager.onSpinStarted.</summary>
    public void OnSpinStarted()
    {
        SetSpinButtonInteractable(false);
        HideWinBanner();
        HideBonusBanner();
        SetWinLineVisible(false);

        if (winAmountLabel != null)
            winAmountLabel.gameObject.SetActive(false);
    }

    /// <summary>Called by SlotMachineManager.onSpinFinished.</summary>
    public void OnSpinFinished()
    {
        SetSpinButtonInteractable(true);
    }

    /// <summary>Called by SlotMachineManager.onWin.</summary>
    public void OnWin(int amount)
    {
        ShowWinBanner(amount);
        StartCoroutine(BlinkWinLines());
    }

    /// <summary>Called by SlotMachineManager.onLose.</summary>
    public void OnLose()
    {
        // Optionally shake the reel frame or play a "miss" sound here.
    }

    /// <summary>Called by SlotMachineManager.onBonusTriggered.</summary>
    public void OnBonusTriggered()
    {
        if (bonusBannerRoot != null)
            bonusBannerRoot.SetActive(true);
    }

    // ──────────────────────────────────────────────────────────────
    //  Private helpers
    // ──────────────────────────────────────────────────────────────
    private void ShowWinBanner(int amount)
    {
        if (winBannerRoot != null)
            winBannerRoot.SetActive(true);

        if (winBannerAmountLabel != null)
            winBannerAmountLabel.text = $"+{amount:N0}";

        if (winBannerAnimator != null)
            winBannerAnimator.SetTrigger("WinPulse");
    }

    private void HideWinBanner()
    {
        if (winBannerRoot != null)
            winBannerRoot.SetActive(false);
    }

    private void HideBonusBanner()
    {
        if (bonusBannerRoot != null)
            bonusBannerRoot.SetActive(false);
    }

    private void SetSpinButtonInteractable(bool interactable)
    {
        if (spinButton != null)
            spinButton.interactable = interactable;
    }

    private void SetWinLineVisible(bool visible)
    {
        foreach (var line in winLineImages)
            if (line != null) line.gameObject.SetActive(visible);
    }

    private IEnumerator BlinkWinLines()
    {
        float elapsed = 0f;
        bool  on      = true;

        while (elapsed < winLineBlinkDuration)
        {
            SetWinLineVisible(on);

            // Set colour for "on" state
            if (on)
                foreach (var line in winLineImages)
                    if (line != null) line.color = winLineColor;

            on       = !on;
            elapsed  += winLineBlinkInterval;
            yield return new WaitForSeconds(winLineBlinkInterval);
        }

        SetWinLineVisible(false);
    }
}
