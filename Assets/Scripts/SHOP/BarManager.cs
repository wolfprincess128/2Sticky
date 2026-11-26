using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BarManager : MonoBehaviour
{
    [SerializeField] private GameObject barUI;
    [SerializeField] private GameObject[] powerupCatalogue = new GameObject[6];
    [SerializeField] private GameObject[] powerups = new GameObject[6];
    [SerializeField] private GameObject powerupPrefab;
    private PowerUpManager powerupmanager;
    private Transform playerTransform;
    void Start()
    {
        powerupmanager = GameObject.Find("PowerUpManager").GetComponent<PowerUpManager>();
        populateShop();
        closeBar();
    }

    private void populateShop()
    {
        for (int i = 0; i < powerupCatalogue.Length; i++)
        {
            powerupCatalogue[i] = Instantiate(powerupPrefab, barUI.transform, false);
            RectTransform buttonTranform = powerupCatalogue[i].GetComponent<RectTransform>();
            buttonTranform.anchoredPosition += new Vector2(0, (-buttonTranform.sizeDelta.y * i));
            ShopButton buttonAction = powerupCatalogue[i].GetComponent<ShopButton>();
            buttonAction.powerUp = powerups[i];
            TMP_Text name = powerupCatalogue[i].transform.GetChild(0).GetComponent<TMP_Text>();
            name.text = "";
        }
        powerupmanager.HandleShopNames();
    }

    public void SetNames(int _index, string _name, int _price)
    {
            TMP_Text name = powerupCatalogue[_index].transform.GetChild(0).GetComponent<TMP_Text>();
            string namestring = _name + " for " + _price.ToString() + " pennies";
            name.text = namestring;
            SetPrices(_index, _price);
    }
    private void SetPrices(int _index, int _price)
    {
        ShopButton buttonAction = powerupCatalogue[_index].GetComponent<ShopButton>();
        buttonAction.cost = _price;
    }

    public void openBar()
    {
        barUI.SetActive(true);
    }

    public void closeBar()
    {
        barUI.SetActive(false);
    }
}
