using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Refs")]
    [SerializeField] TMP_Text coinsText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] Image collapseFG;       // barra amarilla
    [SerializeField] Button undoButton;

    void Awake()
    {
        if (Instance == null) Instance = this;
        undoButton.onClick.AddListener(OnUndoClicked);
    }

    public void SetCoins(int value) => coinsText.text = $"Coins: {value}";
    public void SetLevel(int lv) => levelText.text = $"Level {lv}";
    public void SetCollapse(float t) => collapseFG.fillAmount = t;   // 0-1

    void OnUndoClicked()
    {
        if (GameManager.Instance.TryUndo(3)) return;

        // Si falla, pide anuncio reward
        AdsManager.Instance.ShowRewarded(() =>
        {
            GameManager.Instance.GiveUndoCredit(1);
            GameManager.Instance.TryUndo(3);
        });
    }


    // ---------- Game Over ----------
    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;

    public void ShowGameOver() => gameOverPanel.SetActive(true);
    public void HideGameOver() => gameOverPanel.SetActive(false);
}
