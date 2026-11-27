using UnityEngine;
using UnityEngine.SceneManagement;
public class ShopButton : MonoBehaviour
{
    public GameObject returnItem;
    private Transform playerTransform;
    private BarManager bar;
    public int cost;
    public int index;
    [SerializeField] private AudioClip buySound;
    [SerializeField] private AudioClip cantBuySound;
    void Start()
    {
        playerTransform = GameObject.Find("player").GetComponent<Transform>();
        bar = GameObject.Find("UserInterface").GetComponent<BarManager>();
    }
    public void BuyPowerUp()
    {
        if (returnItem == null)
        {
            Audiomanager.Instance.PlayClip(buySound);
            bar.ShowDialogue(index);
            return;
        }
        if (ScoreManager.Instance.currentscore >= cost)
        {
            ScoreManager.Instance.currentscore -= cost;
            Audiomanager.Instance.PlayClip(buySound);
            Instantiate(returnItem, playerTransform.position, Quaternion.identity);
        }
        else
        {
            Audiomanager.Instance.PlayClip(cantBuySound);
            bar.ShowDialogue(4);
        }
    }
}
