using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] float timeLimit = 60f;
    [SerializeField] int pointsPerMatch = 10;

    public float TimeLeft { get; private set; }
    public float TimeLimit => timeLimit;
    public int Score { get; private set; }
    public int TimeBonus { get; private set; }
    public bool IsOver { get; private set; }

    public event Action<int> ScoreChanged;
    public event Action<bool> RoundEnded;   // true = won

    void Awake()
    {
        Instance = this;
        TimeLeft = timeLimit;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (IsOver) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndRound(false);
        }
    }

    public void AddMatch()
    {
        if (IsOver) return;
        Score += pointsPerMatch;
        ScoreChanged?.Invoke(Score);
    }

    public void ReachedFinish()
    {
        if (IsOver) return;

        // little reward for being quick
        TimeBonus = Mathf.CeilToInt(TimeLeft);
        Score += TimeBonus;
        ScoreChanged?.Invoke(Score);
        EndRound(true);
    }

    void EndRound(bool won)
    {
        IsOver = true;
        Blip.Play(won ? Blip.Sound.Win : Blip.Sound.Lose);
        RoundEnded?.Invoke(won);
    }

    public void RunAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
