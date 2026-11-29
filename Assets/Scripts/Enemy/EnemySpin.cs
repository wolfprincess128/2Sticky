using UnityEngine;

public class EnemySpin : EnemyBase
{
    [SerializeField] private float teleportDistance = 5f;

    public override void TakeDamage(float _damage)
    {
        // Get direction from player to enemy
        Vector3 direction = (transform.position - playerTransform.position).normalized;

        // Calculate opposite position
        Vector3 teleportPosition = playerTransform.position - direction * teleportDistance;

        // Teleport enemy
        agent.Warp(teleportPosition);

        // Apply normal damage
        base.TakeDamage(_damage);
    }
}