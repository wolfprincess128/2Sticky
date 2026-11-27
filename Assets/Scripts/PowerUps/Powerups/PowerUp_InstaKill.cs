using UnityEngine;

public class PowerUp_InstaKill : PowerUp
{
    
    protected override void doEffect()
    {
        EnemyBlob.isOneShot = true;
    }

    protected override void endEffect()
    {
        EnemyBlob.isOneShot = false;
    }
}
