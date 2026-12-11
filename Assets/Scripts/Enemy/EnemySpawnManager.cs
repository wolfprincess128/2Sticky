using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawnManager : MonoBehaviour
{
    public static Dictionary<EnemyType, EnemyStats> enemyDataMap = new Dictionary<EnemyType, EnemyStats>();
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private GameObject[] spawnType;
    [SerializeField] private float spawnDelay;
    [SerializeField] private int maxEnemies = 3;
    [SerializeField] private float waveDelay = 5f;
    public int wave = 1;
    private List<GameObject> enemies = new List<GameObject>();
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
            int currentEnemies = 0;
            while (currentEnemies < maxEnemies)
            {
               if (Global.Instance.inShop)
                {
                    yield return null;
                    continue;
                } 
            
                for (int i = 0; i < spawnPoints.Length; i++)
                {
                    if ((currentEnemies >= maxEnemies))
                    {
                        break;
                    }
                    if (spawnPoints[i] != null)
                    {
                        GameObject Enemy = Instantiate(spawnType[i], spawnPoints[i].transform.position, Quaternion.identity);
                        enemies.Add(Enemy);
                        currentEnemies++;
                        yield return new WaitForSeconds(spawnDelay);
                    }
                }
            }
            while (enemies.Count > 0)
            {
                enemies.RemoveAll(enemy => enemy == null);
                yield return null;
            }
            wave++;
            yield return new WaitForSeconds(waveDelay);
        }
    }
        void Start()
    {
        enemystats = EnemyCsvReader.Read("Assets/StreamingAssets/EnemyStats.csv");

        for (int i = 0; i < enemystats.Count; i++)
        {
            enemyDataMap.Add(enemystats[i].EnemyType, enemystats[i]);
        }

        StartCoroutine(SpawnEnemies());
    }
}