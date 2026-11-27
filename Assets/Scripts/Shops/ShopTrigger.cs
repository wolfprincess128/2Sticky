using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private Camera camShop;
    private Camera camMain;
    private BarManager Bar;

    [SerializeField] private int shopIndex;

    private void Start()
    {
        camMain = GameObject.Find("Camera").GetComponent<Camera>();
        Bar = GameObject.Find("UserInterface").GetComponent<BarManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Global.Instance.inShop = true;
            camMain.enabled = false;
            camShop.enabled = true;
            Bar.openBar(shopIndex);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Global.Instance.inShop = false;
            camMain.enabled = true;
            camShop.enabled = false;
            Bar.closeBar();
        }
    }
}
