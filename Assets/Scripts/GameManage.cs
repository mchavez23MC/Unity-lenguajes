using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManage : MonoBehaviour
{
    public static GameManage Instance { get; private set; }
    public GameObject gameOverPanel;
    public TMP_Text scoreText;
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver || amount <= 0) return;
        Score += Mathf.Min(amount, int.MaxValue - Score);
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = $"Score: {Score}";
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayDeath();
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Debug.Log("Game Over", this);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        Time.timeScale = 1f;
    }
}
