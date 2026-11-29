using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float HP = 5;
    public int maxHP = 5;
    public bool isInvincible;
    UiHealth UI;
    void Start()
    {
        UI = GameObject.Find("UserInterface").GetComponent<UiHealth>();
    }
    public void takeDamage(int _damage)
    {
        if (!isInvincible)
        {
            HP = HP - _damage;
            UI.UpdateHealthUI(HP, maxHP);
        }
        if (HP <= 0)
        {
            Global.Instance.isDead = true;
            
        }
    }
}
