using UnityEngine;

public class EnemySplit : EnemyBase
{
    [SerializeField] EnemyBlob enemyToSplit;

    protected override void Die()
    {
        Instantiate(enemyToSplit, transform.position, Quaternion.identity);
        Instantiate(enemyToSplit, transform.position, Quaternion.identity);
        base.Die();
    }
}
