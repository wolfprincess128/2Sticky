using UnityEngine;
using UnityEngine.SceneManagement;
public class ShopButton : MonoBehaviour
{
    public GameObject powerUp;
    private ScoreManager score;
    private Transform playerTransform;
    public int cost;
    [SerializeField] private AudioClip buySound;
    [SerializeField] private AudioClip cantBuySound;
    void Start()
    {
        score = GameObject.Find("player").GetComponent<ScoreManager>();
        playerTransform = GameObject.Find("player").GetComponent<Transform>();
    }
    public void BuyPowerUp()
    {
        if (score.currentscore >= cost)
        {
            score.currentscore -= cost;
            Audiomanager.Instance.PlayClip(buySound);
            Instantiate(powerUp, playerTransform.position, Quaternion.identity);
        }
        else
        {
            Audiomanager.Instance.PlayClip(cantBuySound);
            Debug.Log("ur broke omfg");
        }
    }
}
