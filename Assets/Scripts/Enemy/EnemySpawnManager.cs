using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public enum EnemyType
{
    regular,
    big
}
public class EnemySpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private GameObject[] spawnType;
    [SerializeField] private float spawnDelay;
    [SerializeField] protected EnemyType enemytype;
    List<EnemyStats> enemystats = new List<EnemyStats>();
    IEnumerator SpawnEnemies()
    {
        while(true)
        {
            if (Global.Instance.inShop)
            {
                yield return null;
                continue;
            }
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (spawnPoints[i] != null)
                {
                    Instantiate(spawnType[i], spawnPoints[i].transform.position, Quaternion.identity);
                    yield return new WaitForSeconds(spawnDelay);
                }
            }
        }
    }
        void Start()
    {
        enemystats = EnemyCsvReader.Read("Assets/StreamingAssets/EnemyStats.csv");
        StartCoroutine(SpawnEnemies());
    }
}