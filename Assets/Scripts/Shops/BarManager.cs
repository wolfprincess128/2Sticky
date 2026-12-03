using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BarManager : MonoBehaviour
{
    [SerializeField] private GameObject[] powerupCatalogue = new GameObject[6];
    [SerializeField] private GameObject[] weaponCatalogue = new GameObject[3];
    [SerializeField] private GameObject[] tutorialCatalogue = new GameObject[4];
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private GameObject barUI;
    [SerializeField] private TMP_Text barTMP;
    public Dialogue[] dialogue = new Dialogue[5];
    public int diaIndex = 0;
    void Start()
    {
        closeBar();
        dialogue[0] = new Dialogue("Free Advice", "This Nightclub is pretty strange. Good Advice? Bring a gun. Ya. Keep yerself out of danger. Ya. We are open till late. And i think the drink might taste 'ok.'", 6f);
        dialogue[1] = new Dialogue("Shop Advice", "Each bar has its own thing. I sell advice for Free!!! :D over in the other areas you can buy guns. and drinks! <br><br>...<br>I DONT HAVE ANY DRINKS HERE!!", 6f);
        dialogue[2] = new Dialogue("Drink Advice", "Drinks help you a lot. But don't drink too many. I'll have to clean you up. UGH. These things are strong and like maybe 4 or 5 knocks you out? so keep yourself topped up with water? <br>I dont like doing my job...<br>I like sitting here.",10f);
        dialogue[3] = new Dialogue("Are you Single?","Hm... <br>Ummm..<br><br>If you can survive the night we can tooootally get a date...<br><br>you little freak.",5f);
        dialogue[4] = new Dialogue(".","You r broke omfg...", 3f);
        barTMP.text = "";
    }

    public void ShowDialogue(int _index)
    {
        StartCoroutine(DoDialogue(_index));
    }
    public IEnumerator DoDialogue(int _index)
    {
        for (int i = 0; i < tutorialCatalogue.Length; i++)
        {
            tutorialCatalogue[i].SetActive(false);
        }
        barTMP.text = dialogue[_index].dialogue;
        yield return new WaitForSeconds(dialogue[_index].displayTime);
        barTMP.text = "";
        for (int i = 0; i < tutorialCatalogue.Length; i++)
        {
            tutorialCatalogue[i].SetActive(true);
        }
    }

    public void openBar(int _shop)
    {
        switch(_shop)
        {
            case 0:
                populateShop(_shop, powerupCatalogue);
                break;
            case 1:
                populateShop(_shop, weaponCatalogue);
                break;
            case 2:
                populateShop(_shop, tutorialCatalogue);
                break;
            default:
                Debug.Log("no shop with index " + _shop);
                break;
        }
        barUI.SetActive(true);
    }
    public void closeBar()
    {
        barUI.SetActive(false);
        barTMP.text = "";
        foreach (Transform child in barUI.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void populateShop(int _shop, GameObject[] catalogue)
    {
        for (int i = 0; i < catalogue.Length; i++)
        {
            catalogue[i] = Instantiate(buttonPrefab, barUI.transform, false);
            RectTransform buttonTranform = catalogue[i].GetComponent<RectTransform>();
            buttonTranform.anchoredPosition += new Vector2(0, (-buttonTranform.sizeDelta.y * i));
        }
        GetDetails(_shop);
    }

    private void GetDetails(int _shop)
    {
        switch(_shop)
        {
            case 0:
                for (int i = 0; i < powerupCatalogue.Length; i++)
                {
                    SetDetails(i, powerupCatalogue,
                    PowerUpManager.Instance.powerUps[i].Name,
                    PowerUpManager.Instance.powerUps[i].Price,
                    PowerUpManager.Instance.powerupPrefab);
                }
                break;
            case 1:
                for (int i = 0; i < weaponCatalogue.Length; i++)
                {
                    SetDetails(i, weaponCatalogue,
                     AbilityManager.Instance.Abilities[i].Name,
                      AbilityManager.Instance.Abilities[i].Price,
                      AbilityManager.Instance.pickupPrefab
                      );
                }
                break;
            case 2:
                for (int i = 0; i < tutorialCatalogue.Length; i++)
                {
                    SetDetails(i, tutorialCatalogue,
                     dialogue[i].Name,
                      dialogue[i].Price,
                      null);
                }
                break;
            default:
                Debug.Log("no shop with index " + _shop);
                break;
        }
    }

    private void SetDetails(int _index, GameObject[] _table, string _name, int _price, GameObject[] _prefabs)
    {
        TMP_Text name = _table[_index].transform.GetChild(0).GetComponent<TMP_Text>();
        name.text =  _name + " for " + _price.ToString() + " pennies";
        ShopButton buttonAction = _table[_index].GetComponent<ShopButton>();
        buttonAction.cost = _price;
        buttonAction.index = _index;
        if (_prefabs != null)
           buttonAction.returnItem = _prefabs[_index];
        
    }
}
