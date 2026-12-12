using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public GameObject GameOverUI;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    [SerializeField] public PlayerHealthManager playerHealthManager;
    [SerializeField] public GameSystem gameSystem;
    [SerializeField] public HighscoreTracking highscoreTracking;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerHealthManager = playerObj.GetComponent<PlayerHealthManager>();
        gameSystem = playerObj.GetComponent<GameSystem>();
        highscoreTracking = playerObj.GetComponent<HighscoreTracking>();
    }

    public void EndGame()
    {
        GameOverUI.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        highscoreTracking.CheckHighScore(gameSystem.score);

        scoreText.text = "Score: " + gameSystem.score.ToString();
        highScoreText.text = "Highscore: " + highscoreTracking.highScore.ToString();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Always reset time before changing scenes
        SceneManager.LoadScene("MainMenu");
    }
}
