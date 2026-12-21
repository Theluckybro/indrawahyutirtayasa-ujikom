using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private const int MinScore = 0;

    private int _score;

    public event Action<int> OnScoreChanged;

    public int Score
    {
        get { return _score; }
    }
    
    public void AddScore(int amount)
    {
        SetScore(_score + amount);
    }

    public void ReduceScore(int amount)
    {
        SetScore(_score - amount);
    }

    private void SetScore(int value)
    {
        _score = Mathf.Max(value, MinScore);
        Debug.Log($"[ScoreManager] Score: {_score}");
        OnScoreChanged?.Invoke(_score);
    }
}
