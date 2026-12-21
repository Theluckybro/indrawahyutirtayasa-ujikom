using TMPro;
using UnityEngine;

public class GameplayHUD : MonoBehaviour
{
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;

    private int _lastShownSecond = -1;

    private void OnEnable()
    {
        _scoreManager.OnScoreChanged += UpdateScoreText;
        _gameManager.OnTimeChanged += UpdateTimerText;
    }

    private void OnDisable()
    {
        _scoreManager.OnScoreChanged -= UpdateScoreText;
        _gameManager.OnTimeChanged -= UpdateTimerText;
    }

    private void Start()
    {
        UpdateScoreText(_scoreManager.Score);
    }

    private void UpdateScoreText(int score)
    {
        _scoreText.text = $"Score: {score}";
    }

    private void UpdateTimerText(float remainingTime)
    {
        int second = Mathf.CeilToInt(remainingTime);
        bool isSameSecond = second == _lastShownSecond;
        if (isSameSecond)
        {
            return;
        }

        _lastShownSecond = second;
        _timerText.text = $"Timer: {second}";
    }
}
    