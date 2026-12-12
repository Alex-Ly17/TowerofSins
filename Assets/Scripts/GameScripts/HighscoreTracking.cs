using UnityEngine;

public class HighscoreTracking : MonoBehaviour
{

    public int highScore = 0;
    public const string HighScoreKey = "HighScore";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    public void CheckHighScore(int currentScore)
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;

            // Update the value in memory
            PlayerPrefs.SetInt(HighScoreKey, highScore);

            // Write the data to disk immediately so it isn't lost if the game crashes
            PlayerPrefs.Save();
        }
    }
}
