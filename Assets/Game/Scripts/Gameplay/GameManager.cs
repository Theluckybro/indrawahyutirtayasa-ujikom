using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float _duration = 60f;
    [SerializeField] private AnimalSpawner _spawner;
    [SerializeField] private PlayerController _player;
    [SerializeField] private ScoreManager _scoreManager;

    private float _remainingTime;
    private bool _isGameOver;
    private bool _isPaused;

    public event Action<bool> OnPauseChanged;
    public event Action<float> OnTimeChanged;
    public event Action OnGameOver;
    public float RemainingTime
    {
        get { return _remainingTime; }
    }
    
    private void Start()
    {
        Time.timeScale = 1f;
        _remainingTime = _duration;
        OnTimeChanged?.Invoke(_remainingTime);
        Debug.Log($"[GameManager] Game mulai, durasi {_duration} detik");
    }

    private void Update()
    {
        if (_isGameOver)
        {
            return;
        }

        bool isEscapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (isEscapePressed)
        {
            TogglePause();
        }

        if (_isPaused)
        {
            return;
        }

        _remainingTime = Mathf.Max(_remainingTime - Time.deltaTime, 0f);
        OnTimeChanged?.Invoke(_remainingTime);

        bool isTimeUp = _remainingTime <= 0f;
        if (isTimeUp)
        {
            EndGame();
        }
    }
    
    private void EndGame()
    {
        _isGameOver = true;
        _spawner.StopSpawning();
        _player.enabled = false;
        _player.PlayGameOver();
        _scoreManager.Lock();
        Debug.Log($"[GameManager] Waktu habis, skor akhir: {_scoreManager.Score}");
        OnGameOver?.Invoke();        
    }

    public void PauseGame()
    {
        SetPaused(true);
    }

    public void ResumeGame()
    {
        SetPaused(false);
    }

    private void TogglePause()
    {
        SetPaused(!_isPaused);
    }

    private void SetPaused(bool isPaused)
    {
        _isPaused = isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        _player.enabled = !isPaused;
        OnPauseChanged?.Invoke(isPaused);
    }
}
