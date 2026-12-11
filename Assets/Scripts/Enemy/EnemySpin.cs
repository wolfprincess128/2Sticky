using UnityEngine;

public class EnemySpin : EnemyBase
{
    [SerializeField] private float teleportDistance = 5f;

    public override void TakeDamage(float _damage)
    {
        Vector3 targetPos = playerTransform.position - playerTransform.forward * teleportDistance;
        if (UnityEngine.AI.NavMesh.Raycast(playerTransform.position, targetPos, out UnityEngine.AI.NavMeshHit hit, UnityEngine.AI.NavMesh.AllAreas))
            targetPos = hit.position;
        agent.Warp(targetPos);
        base.TakeDamage(_damage);
    }
}