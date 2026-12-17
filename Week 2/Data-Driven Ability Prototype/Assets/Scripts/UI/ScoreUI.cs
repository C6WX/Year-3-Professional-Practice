using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void Awake()
    {
        if (scoreText == null)
        {
            scoreText = GetComponent<TMP_Text>();
        }
    }

    public void UpdateScore(ScoreController scoreController)
    {
        if (scoreText != null && scoreController != null)
        {
            scoreText.text = $"Score: {scoreController.Score}";
        }
    }
}