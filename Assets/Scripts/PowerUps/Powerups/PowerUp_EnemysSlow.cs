using UnityEngine;

public class PowerUp_EnemySlow : PowerUp
{
    protected override void doEffect()
    {
        EnemyBase.isSlowEffect = true;
    }

    protected override void endEffect()
    {
        EnemyBase.isSlowEffect = false;
    }
}
