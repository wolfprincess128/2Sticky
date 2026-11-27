using UnityEngine;

public class PowerUp_Invincible : PowerUp
{
    protected override void doEffect()
    {
        PlayerHealth playerHP;
        playerHP = GameObject.Find("player").GetComponent<PlayerHealth>();
        playerHP.isInvincible = true;
    }

    protected override void endEffect()
    {
        PlayerHealth playerHP;
        playerHP = GameObject.Find("player").GetComponent<PlayerHealth>();
        playerHP.isInvincible = false;
    }
}
