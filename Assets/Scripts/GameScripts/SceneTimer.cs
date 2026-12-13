using TMPro;
using UnityEngine;

public class SceneTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float durationSeconds = 120f;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameOver gameOver;

    private float timeRemaining;
    private bool hasEnded;

    private void Start()
    {
        if (gameOver == null)
        {
            gameOver = FindFirstObjectByType<GameOver>();
        }

        timeRemaining = durationSeconds;
        hasEnded = false;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (hasEnded) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            hasEnded = true;
            UpdateTimerDisplay();

            if (gameOver != null)
            {
                gameOver.EndGame();
            }
            return;
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}