using UnityEngine;
using System.Collections;

public class EnemySpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private GameObject spawnType;
    [SerializeField] private float spawnDelay;

    Global Global;

    IEnumerator SpawnEnemies()
    {
        while(true)
        {
            if (Global.inShop)
            {
                yield return null;
                continue;
            }
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (spawnPoints[i] != null && !Global.inShop)
                {
                    Instantiate(spawnType, spawnPoints[i].transform.position, Quaternion.identity);
                    yield return new WaitForSeconds(spawnDelay);
                }
            }
        }
    }
    void Start()
    {
        Global = GameObject.Find("player").GetComponent<Global>();
        StartCoroutine(SpawnEnemies());
    }
}