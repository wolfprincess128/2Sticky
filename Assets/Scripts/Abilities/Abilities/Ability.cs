using UnityEngine;
using System.Collections;

public abstract class Ability : MonoBehaviour
{
    public float projectileDamage;
    public GameObject projectile;
    public float projectileSpeed;
    public float projectileRate;
    private bool hasHitEnemy;
    public string Name;
    public int Price;
    
    
    
    private void OnTriggerEnter(Collider other)
    {
        bool damageApplied = ApplyDamage(other.gameObject);

        if (hasHitEnemy)
            return;

        if (damageApplied)
        {
            hasHitEnemy = true;
            ApplyEffect(other.gameObject);
            Destroy(gameObject);
        }
       
    }

    private bool ApplyDamage(GameObject target)
    {
        EnemyBase enemy = target.GetComponent<EnemyBase>();
        if (enemy != null)
        {
            enemy.TakeDamage(projectileDamage);
            return true;
        }
        return false;
    }

    protected virtual void ApplyEffect(GameObject target)
    {

    }
}

