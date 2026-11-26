using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopTrigger : MonoBehaviour
{
    private Camera camShop;
    private Camera camMain;
    private Global Global;
    private BarManager Bar;

    private void Start()
    {
        camShop = GameObject.Find("ShopCam").GetComponent<Camera>();
        camMain = GameObject.Find("Camera").GetComponent<Camera>();
        Global = GameObject.Find("player").GetComponent<Global>();
        Bar = GameObject.Find("UserInterface").GetComponent<BarManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Global.inShop = true;
            camMain.enabled = false;
            camShop.enabled = true;
            Bar.openBar();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Global.inShop = false;
            camMain.enabled = true;
            camShop.enabled = false;
            Bar.closeBar();
        }
    }
}
