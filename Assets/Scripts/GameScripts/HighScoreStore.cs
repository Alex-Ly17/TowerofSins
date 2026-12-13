using System;
using UnityEngine;

public class HighScoreStore
{
    private const string HighScoreKey = "HighScore";

    public static event Action<int> OnHighScoreChanged;

    public static int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);

    public static bool TrySetHighScore(int newScore)
    {
        if (newScore <= HighScore) return false;

        PlayerPrefs.SetInt(HighScoreKey, newScore);
        PlayerPrefs.Save();
        OnHighScoreChanged?.Invoke(newScore);
        return true;
    }

    public static void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
        PlayerPrefs.Save();
        OnHighScoreChanged?.Invoke(0);
    }
}