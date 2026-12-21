using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _finalScoreText;

    private void OnEnable()
    {
        _gameManager.OnGameOver += ShowPanel;
    }

    private void OnDisable()
    {
        _gameManager.OnGameOver -= ShowPanel;
    }

    private void Start()
    {
        _panel.SetActive(false);
    }

    private void ShowPanel()
    {
        _finalScoreText.text = $"Final Score: {_scoreManager.Score}";
        _panel.SetActive(true);
    }
}
