using UnityEngine;
using TMPro;

public class UIScoreCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text Score;
    void Update()
    {
        Score.text = "Pennies: " + ScoreManager.Instance.currentscore + "<br>Highest Pennies: " + ScoreManager.Instance.totalScore;
    }
}
