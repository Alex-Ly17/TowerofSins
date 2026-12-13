using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public GameObject GameOverUI;
    public GameObject UI;
    public TextMeshProUGUI scoreText;
    public GameSystem gameSystem;
    public GameObject firstStar;
    public GameObject secondStar;
    public GameObject thirdStar;
    public GameObject fourthStar;
    public GameObject fifthStar;

    private bool isGameOver;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            gameSystem = playerObj.GetComponent<GameSystem>();
        }
    }

    public void EndGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (gameSystem != null)
        {
            HighScoreStore.TrySetHighScore(gameSystem.score);

            if (scoreText != null)
                scoreText.text = "Score: " + gameSystem.score.ToString();
        }

        if (gameSystem.score >= 10)
        {
            firstStar.SetActive(true);
        }

        if (gameSystem.score >= 50)
        {
            secondStar.SetActive(true);
        }

        if (gameSystem.score >= 100)
        {
            thirdStar.SetActive(true);
        }

        if (gameSystem.score >= 200)
        {
            fourthStar.SetActive(true);
        }

        if (gameSystem.score >= 400)
        {
            fifthStar.SetActive(true);
        }

        if (GameOverUI != null) GameOverUI.SetActive(true);
        if (UI != null) UI.SetActive(false);

        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }
}