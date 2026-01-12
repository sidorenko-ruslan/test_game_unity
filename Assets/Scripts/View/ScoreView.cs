using UnityEngine;
using TMPro;

public class ScoreView
{
    [SerializeField] private TMP_Text scoreText;

    public void UpdateScore(int value)
    {
        scoreText.text = $"Score: {value}";
    }
}
