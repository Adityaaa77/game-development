using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ReelSymbol — represents a single symbol cell inside a reel strip.
///
/// Responsibilities
/// ─────────────────
/// • Holds a reference to an Image component that displays the sprite.
/// • Exposes helpers used by ReelController to reposition and re-skin cells
///   as they scroll through the visible window.
/// </summary>
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
public class ReelSymbol : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Optional glow effect (assign in Prefab)")]
    [SerializeField] private GameObject highlightOverlay;   // shown during win

    // ──────────────────────────────────────────────────────────────
    //  Components
    // ──────────────────────────────────────────────────────────────
    private RectTransform _rect;
    private Image         _image;

    // ──────────────────────────────────────────────────────────────
    //  Current data
    // ──────────────────────────────────────────────────────────────
    public SymbolData CurrentSymbol { get; private set; }

    // ──────────────────────────────────────────────────────────────
    //  Unity lifecycle
    // ──────────────────────────────────────────────────────────────
    private void Awake()
    {
        _rect  = GetComponent<RectTransform>();
        _image = GetComponent<Image>();

        SetHighlight(false);
    }

    // ──────────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────────

    /// <summary>Assigns a new SymbolData and updates the sprite.</summary>
    public void SetSymbol(SymbolData data)
    {
        CurrentSymbol    = data;
        _image.sprite    = data.sprite;
        _image.color     = Color.white;         // reset any tint
    }

    /// <summary>Moves this cell to a vertical position within the reel strip.</summary>
    public void SetLocalY(float y)
    {
        Vector2 pos = _rect.anchoredPosition;
        pos.y       = y;
        _rect.anchoredPosition = pos;
    }

    /// <summary>Enables or disables the win highlight overlay.</summary>
    public void SetHighlight(bool active)
    {
        if (highlightOverlay != null)
            highlightOverlay.SetActive(active);
    }
}
