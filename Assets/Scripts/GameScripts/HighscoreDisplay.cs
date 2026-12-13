using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class HighScoreDisplay : MonoBehaviour
{
    [SerializeField] private string prefix = "Highscore: ";

    private TextMeshProUGUI label;

    private void OnEnable()
    {
        if (label == null) label = GetComponent<TextMeshProUGUI>();

        HighScoreStore.OnHighScoreChanged += Refresh;
        Refresh(HighScoreStore.HighScore);
    }

    private void OnDisable()
    {
        HighScoreStore.OnHighScoreChanged -= Refresh;
    }

    private void Refresh(int value)
    {
        if (label != null)
        {
            label.text = prefix + value.ToString();
        }
    }
}