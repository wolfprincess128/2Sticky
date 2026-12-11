using UnityEngine;
using TMPro;

public class UIWaveCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text wave;
    EnemySpawnManager enemySpawnManager;
    void Start()
    {
        enemySpawnManager = GameObject.Find("EnemySpawnManager").GetComponent<EnemySpawnManager>();
    }
    void Update()
    {
        wave.text = "Time: " + enemySpawnManager.wave + "AM";
    }
}
