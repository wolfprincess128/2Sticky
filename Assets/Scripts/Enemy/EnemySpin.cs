using UnityEngine;

public class EnemySpin : EnemyBase
{
    [SerializeField] private float teleportDistance = 2f;

    public override void TakeDamage(float _damage)
    {
        Vector3 direction = (transform.position - playerTransform.position).normalized;
        Vector3 teleportPosition = playerTransform.position - direction * teleportDistance;
        agent.Warp(teleportPosition);
        base.TakeDamage(_damage);
    }
}