using UnityEngine;

public struct EnemyStats
{
   string enemyName;
   float enemyHealth;
   float enemySpeed;
   float enemyDamage;
   float enemyAttackDistance;

   public EnemyStats(string _name, float _health, float _speed, float _damage, float _attackdist)
   {
        enemyName = _name;
        enemyHealth = _health;
        enemySpeed = _speed;
        enemyDamage = _damage;
        enemyAttackDistance = _attackdist;
   }
}
