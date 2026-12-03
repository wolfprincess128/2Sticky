using UnityEngine;

public class PowerUp_Speed : PowerUp
{
    protected override void doEffect()
    {
        PlayerController Player;
        Player = GameObject.Find("player").GetComponent<PlayerController>();
        Player.isSpeedEffect = true;
    }

    protected override void endEffect()
    {
        PlayerController Player;
        Player = GameObject.Find("player").GetComponent<PlayerController>();
        Player.isSpeedEffect = false;
    }
}
