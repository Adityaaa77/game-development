using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// PaytableController — generates and displays the paytable UI at runtime.
///
/// The paytable panel lists each symbol, its name, and its jackpot /
/// partial-match payout (relative to bet).  Tap the "INFO" button to toggle.
/// </summary>
public class PaytableController : MonoBehaviour
{
    // ──────────────────────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────────────────────
    [Header("Panel root — toggled by the Info button")]
    [SerializeField] private GameObject paytablePanel;

    [Header("Row Prefab (Image + two TMP_Text children)")]
    [SerializeField] private GameObject rowPrefab;

    [Header("Content container (Vertical Layout Group)")]
    [SerializeField] private Transform  contentParent;

    [Header("Bet reference (mirrors SlotMachineManager.betPerSpin)")]
    [SerializeField] private int betPerSpin = 10;

    // ──────────────────────────────────────────────────────────────
    //  Unity lifecycle
    // ──────────────────────────────────────────────────────────────
    private void Start()
    {
        BuildPaytable();
        paytablePanel?.SetActive(false);
    }

    // ──────────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────────
    public void TogglePaytable()
    {
        if (paytablePanel != null)
            paytablePanel.SetActive(!paytablePanel.activeSelf);
    }

    // ──────────────────────────────────────────────────────────────
    //  Build at runtime from SymbolDatabase
    // ──────────────────────────────────────────────────────────────
    private void BuildPaytable()
    {
        if (rowPrefab == null || contentParent == null) return;

        // Clear any designer placeholder rows
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        int count = SymbolDatabase.Instance.SymbolCount;

        for (int i = 0; i < count; i++)
        {
            SymbolData data  = SymbolDatabase.Instance.GetSymbol(i);
            GameObject row   = Instantiate(rowPrefab, contentParent);

            // Symbol icon
            Image icon = row.GetComponentInChildren<Image>();
            if (icon != null) icon.sprite = data.sprite;

            // Labels — expects two TMP_Text children: [0] = name, [1] = payout
            TMP_Text[] labels = row.GetComponentsInChildren<TMP_Text>();
            if (labels.Length >= 2)
            {
                labels[0].text = data.symbolName + (data.isBonus ? "  ⭐" : "");
                int jackpot  = Mathf.RoundToInt(betPerSpin * data.jackpotMultiplier);
                int partial  = Mathf.RoundToInt(betPerSpin * data.partialMultiplier);
                labels[1].text = $"3× = {jackpot}  |  2× = {partial}";
            }
        }
    }
}
