using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public int score = 0;
    public GameObject firstStar;
    public GameObject secondStar;
    public GameObject thirdStar;
    public GameObject fourthStar;
    public GameObject fifthStar;

    void Start()
    {
        int currentHighScore = HighScoreStore.HighScore;

        if (currentHighScore >= 10)
        {
            firstStar.SetActive(true);
        }

        if (currentHighScore >= 50)
        {
            secondStar.SetActive(true);
        }

        if (currentHighScore >= 100)
        {
            thirdStar.SetActive(true);
        }

        if (currentHighScore >= 200)
        {
            fourthStar.SetActive(true);
        }

        if (currentHighScore >= 400)
        {
            fifthStar.SetActive(true);
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit"); 
        Application.Quit();    
    }
}
