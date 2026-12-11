using UnityEngine;

public struct EnemyStats
{
   public EnemyType EnemyType;
   public string enemyName;
   public float enemyHealth;
   public float enemySpeed;
   public float enemyDamage;
   public float enemyAttackDistance;
   public float enemyPoints;

   public EnemyStats(EnemyType _type, string _name, float _health, float _speed, float _damage, float _attackdist, float _points)
   {
        EnemyType = _type;
        enemyName = _name;
        enemyHealth = _health;
        enemySpeed = _speed;
        enemyDamage = _damage;
        enemyAttackDistance = _attackdist;
        enemyPoints = _points;
   }
}
