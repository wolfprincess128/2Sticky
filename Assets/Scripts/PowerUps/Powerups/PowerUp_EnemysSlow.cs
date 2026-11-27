using UnityEngine;

public class PowerUp_EnemySlow : PowerUp
{
    protected override void doEffect()
    {
        EnemyBlob.isSlowEffect = true;
    }

    protected override void endEffect()
    {
        EnemyBlob.isSlowEffect = false;
    }
}
