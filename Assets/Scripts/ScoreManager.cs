using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public float totalScore;
    public float currentscore;
    public float multiplier;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void AddScore(int _amount)
    {
        currentscore += _amount * multiplier;
        UpdateTotal();
    }
    public void SubtractScore(int _amount)
    {
        currentscore -= _amount;
        UpdateTotal();
    }
    private void UpdateTotal()
    {
        if (currentscore < 0) currentscore = 0;
        if (currentscore > totalScore) totalScore = currentscore;
    }
}

