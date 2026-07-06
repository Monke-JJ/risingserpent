using UnityEngine;
using UnityEngine.SceneManagement;
using System;

/// <summary>
/// Central game state: score tracking, game over handling, daily seed for
/// consistent level layout across all players on the same day (D1 hook support).
/// Attach to an empty GameObject called "GameManager" in the scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [HideInInspector] public int fruitCount = 0;
    [HideInInspector] public float heightScore = 0f;
    [HideInInspector] public bool isGameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Returns a seed based on today's date (UTC) so every player gets the
    /// same spike/fruit layout on a given day. This is what makes "beat
    /// today's run" / daily leaderboard comparisons fair.
    /// </summary>
    public static int GetDailySeed()
    {
        DateTime today = DateTime.UtcNow.Date;
        return today.Year * 10000 + today.Month * 100 + today.Day;
    }

    public void AddFruit()
    {
        fruitCount++;
    }

    public void UpdateHeightScore(float currentHeight)
    {
        if (currentHeight > heightScore) heightScore = currentHeight;
    }

    public int CurrentScore()
    {
        return Mathf.FloorToInt(heightScore) + fruitCount * 10;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        int totalScore = CurrentScore();
        int best = PlayerPrefs.GetInt("BestScore", 0);
        bool isNewBest = totalScore > best;
        if (isNewBest)
        {
            PlayerPrefs.SetInt("BestScore", totalScore);
        }

        // --- D1 streak tracking ---
        string lastPlayedStr = PlayerPrefs.GetString("LastPlayedDate", "");
        DateTime today = DateTime.UtcNow.Date;
        int streak = PlayerPrefs.GetInt("Streak", 0);

        if (lastPlayedStr != today.ToString("yyyyMMdd"))
        {
            DateTime yesterday = today.AddDays(-1);
            if (lastPlayedStr == yesterday.ToString("yyyyMMdd"))
            {
                streak += 1; // played yesterday too -> streak continues
            }
            else
            {
                streak = 1; // streak broken or first time playing
            }
            PlayerPrefs.SetString("LastPlayedDate", today.ToString("yyyyMMdd"));
            PlayerPrefs.SetInt("Streak", streak);
        }

        PlayerPrefs.Save();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(totalScore, PlayerPrefs.GetInt("BestScore", 0), isNewBest, streak);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
