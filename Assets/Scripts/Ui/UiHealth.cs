using UnityEngine;
using TMPro;

public class UiHealth : MonoBehaviour
{
    [SerializeField] private RectTransform healthbar;
    [SerializeField] private TMP_Text healthText;

    public void UpdateHealthUI(float _health, int _maxhealth)
    {
        healthText.text = _health + "/" + _maxhealth;
        float healthPercentage = _health / _maxhealth;
        healthbar.offsetMax = new Vector2(healthbar.offsetMax.x, -200f * (1f - healthPercentage));
    }
}