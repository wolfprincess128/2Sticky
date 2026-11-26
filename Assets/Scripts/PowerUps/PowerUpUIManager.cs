using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerUpUIManager : MonoBehaviour
{

    [SerializeField] private GameObject powerupPanel;
    [SerializeField] private GameObject powerupPrefab;
    [SerializeField] private GameObject[] powerupCatalogue = new GameObject[6];

    public void populateUI()
    {
        for (int i = 0; i < powerupCatalogue.Length; i++)
        {
            powerupCatalogue[i] = Instantiate(powerupPrefab, powerupPanel.transform, false);
            RectTransform buttonTranform = powerupCatalogue[i].GetComponent<RectTransform>();
            buttonTranform.anchoredPosition += new Vector2(0, (-buttonTranform.sizeDelta.y * i));
            TMP_Text name = powerupCatalogue[i].GetComponent<TMP_Text>();
            name.text = "";
        }
    }

    public void UpdatePowerUps(int _index, string _name)
    {
        TMP_Text name = powerupCatalogue[_index].GetComponent<TMP_Text>();
        name.text = _name;
    }
}
