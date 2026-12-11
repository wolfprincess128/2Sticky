using UnityEngine;
using System.Collections;
public enum EnemyType
{
    regular,
    split,
    spin
}
public abstract class EnemyBase : MonoBehaviour
{
    protected float enemyHealth = 20f;
    protected float enemyBaseSpeed = 2.5f;
    protected int enemyPointAward = 20;
    protected int enemyPointDeduct = 20;
    protected int enemyDamage;
    [SerializeField] protected float enemySlowSpeed = 0.75f;
    protected float enemyAttackDistance;
    public static bool isOneShot;
    public static bool isSlowEffect;
    [SerializeField] protected GameObject Explosion;
    [SerializeField] protected GameObject Poison;
    [SerializeField] protected EnemyType enemytype;

    protected Transform playerTransform;
    protected PlayerHealth Health;
    protected UnityEngine.AI.NavMeshAgent agent;
    protected PowerUpDropper powerup;

    protected virtual void Start()
    {
        playerTransform = GameObject.Find("player").GetComponent<Transform>();
        Health = GameObject.Find("player").GetComponent<PlayerHealth>();
        agent = this.gameObject.GetComponent<UnityEngine.AI.NavMeshAgent>();
        powerup = this.gameObject.GetComponent<PowerUpDropper>();
        if (EnemySpawnManager.enemyDataMap.TryGetValue(enemytype, out EnemyStats stats))
        {
            enemyHealth = stats.enemyHealth;
            enemyAttackDistance = stats.enemyAttackDistance;
            enemyBaseSpeed = stats.enemySpeed;
            enemyDamage = (int)stats.enemyDamage;
            enemyPointAward = (int)stats.enemyPoints;
        }
        if (UnityEngine.AI.NavMesh.SamplePosition(transform.position, out UnityEngine.AI.NavMeshHit hit, 5.0f, UnityEngine.AI.NavMesh.AllAreas))
        {
        agent.Warp(hit.position);
        }
    }
    protected virtual void Update()
    {
        if (Global.Instance.inShop)
        {
            agent.SetDestination(transform.position);
            Rigidbody rb = this.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;

        }
        else
        {
            agent.SetDestination(playerTransform.position);
        }
        HandleSpeed();
        float distance = DistanceToPlayer();
        if (distance <= enemyAttackDistance)
        {
            Health.takeDamage(enemyDamage);
            ScoreManager.Instance.SubtractScore(enemyPointDeduct);
            Destroy(this.gameObject);
        }
    }
    protected float DistanceToPlayer() 
    {
        return Vector3.Distance(transform.position, playerTransform.position);
    }
    void HandleSpeed()
    {
        if (isSlowEffect)
        {
            agent.speed = enemySlowSpeed;
        }
        else
        {
            agent.speed = enemyBaseSpeed;
        }
    }

    public virtual void TakeDamage(float _damage)
    {
       enemyHealth -= _damage;

       if (enemyHealth <= 0f || isOneShot)
       {
            Die();
       } 
    }

    protected virtual void Die()
    {
        ScoreManager.Instance.AddScore(enemyPointAward);
        powerup.RollPowerup();
        Destroy(this.gameObject);
    }

    public void DoPoison(float _length,float _damage)
    {
        StartCoroutine(TakePoison(_length,_damage));
    }

    private IEnumerator TakePoison(float _length,float _damage)
    {
        float timer = 0f;

        while (timer < _length)
        {
            if (this != null)
            {
            TakeDamage(_damage);
            Explosion.transform.parent = null;
            if (Poison != null) Poison.SetActive(true);
            yield return new WaitForSeconds(1f);
            timer++;
            if (Poison != null) Poison.SetActive(false);
            }
        }
    }
    public void DoKnockback(float _force, float _time)
    {
        Rigidbody rb = this.GetComponent<Rigidbody>();
        rb.AddForce(-transform.forward * _force, ForceMode.Impulse);
        StartCoroutine(EndKnockback(rb, _time));
    }

    private IEnumerator EndKnockback(Rigidbody rb , float _time)
    {
       yield return new WaitForSeconds(_time);
       rb.linearVelocity = Vector3.zero;
    }
}
