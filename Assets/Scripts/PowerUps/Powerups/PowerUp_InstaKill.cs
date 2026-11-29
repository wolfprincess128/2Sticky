using UnityEngine;

public class PowerUp_InstaKill : PowerUp
{
    
    protected override void doEffect()
    {
        EnemyBase.isOneShot = true;
    }

    protected override void endEffect()
    {
        EnemyBase.isOneShot = false;
    }
}
