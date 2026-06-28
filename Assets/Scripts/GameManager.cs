using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton game manager.
/// Tracks game-over count (for adaptive difficulty) and secret parts collected.
/// TriggerGameOver() restarts the current scene after a delay.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    public float gameOverDelay = 1.5f;

    [Header("Runtime State (read-only)")]
    public int gameOverCount        = 0;
    public int secretPartsCollected = 0;

    private bool isGameOver;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        gameOverCount++;
        Debug.LogWarning($"[GameManager] GAME OVER #{gameOverCount}");
        StartCoroutine(RestartAfterDelay());
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(gameOverDelay);
        isGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CollectSecretPart()
    {
        secretPartsCollected = Mathf.Min(3, secretPartsCollected + 1);
        Debug.Log($"[GameManager] Secret parts: {secretPartsCollected}/3");
    }
}
