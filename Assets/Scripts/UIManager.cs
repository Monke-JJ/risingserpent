using UnityEngine;
using TMPro;

/// <summary>
/// Handles the live score readout and the game over panel.
/// Attach to a Canvas GameObject called "UIManager" and wire up the
/// TMP_Text and panel fields in the Inspector.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text bestScoreText;
    public TMP_Text streakText;
    public TMP_Text newBestBadge; // optional: show/hide a "NEW BEST!" label

    void Awake()
    {
        Instance = this;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.isGameOver && scoreText != null)
        {
            scoreText.text = GameManager.Instance.CurrentScore().ToString();
        }
    }

    public void ShowGameOver(int finalScore, int best, bool isNewBest, int streak)
    {
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + finalScore;
        bestScoreText.text = "Best: " + best;
        streakText.text = "Day streak: " + streak;
        if (newBestBadge != null) newBestBadge.gameObject.SetActive(isNewBest);
    }

    public void OnRestartButton()
    {
        GameManager.Instance.RestartGame();
    }
}
