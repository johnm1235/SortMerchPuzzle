using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

  //  int coins;

    void Awake() { if (Instance == null) Instance = this; }

    // ---------- VARIABLES BÁSICAS ----------
    [Header("Progress")]
    public int currentLevel = 1;
    public int coins = 0;

    // Para la barra de colapso
    public int maxBlocksBeforeOverflow = 24;   // 4 columnas × 6 filas

    // Historial de movimientos para Undo muy simple
    int undoCredits = 0;

    // ---------- MÉTODOS DE PERSISTENCIA ----------

    int columnsCleared = 0; // nº columnas limpias en el nivel actual
    [SerializeField] int clearsPerLevel = 5; // nº columnas limpias para subir
    [SerializeField] float baseDelay = 2f;   // delay inicial del spawner

    void Save() { PlayerPrefs.SetInt("Coins", coins); PlayerPrefs.SetInt("Level", currentLevel); }
    void Load() { coins = PlayerPrefs.GetInt("Coins", 0); currentLevel = PlayerPrefs.GetInt("Level", 1); }


    // ---------- UNDO SENCILLO ----------
    public bool TryUndo(int moves)
    {
        if (undoCredits <= 0) return false;
        // Aquí pondrías tu lógica real de deshacer
        undoCredits--;
        Debug.Log($"↩️ Undo. Quedan {undoCredits}");
        return true;
    }

    public void GiveUndoCredit(int amount) => undoCredits += amount;


    void Start()
    {
        Load();
        Spawner.Instance.UpdateSpawnDelay(GetSpawnDelay());
        UIManager.Instance.SetLevel(currentLevel);
        UIManager.Instance.SetCoins(coins);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UIManager.Instance.SetCoins(coins);
    }

    public void UpdateCollapseBar(int totalBlocksPlaced)
    {
        float t = totalBlocksPlaced / (float)maxBlocksBeforeOverflow;
       // UIManager.Instance.SetCollapse(t);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync("Game");
    }

    public void ReturnHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync("MainMenu");
    }

    public void GameOver()
    {
        UIManager.Instance.ShowGameOver();
        AdsManager.Instance.ShowInterstitial();   // anuncio intersticial
        Save();
        Time.timeScale = 0f;                      // pausa juego
    }

    public float GetSpawnDelay()
    {
        return baseDelay * Mathf.Pow(0.9f, currentLevel / 5f); // 10 % más rápido cada 5 niveles
    }

    public void OnColumnCleared()
    {
        columnsCleared++;
        if (columnsCleared >= clearsPerLevel)
        {
            columnsCleared = 0;
            currentLevel++;
            UIManager.Instance.SetLevel(currentLevel);
            Spawner.Instance.UpdateSpawnDelay(GetSpawnDelay());
            Save();
        }
    }

}
