using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseShow : MonoBehaviour
{
private bool menuInput;
private bool menuActive;
[SerializeField] private GameObject Menu;
[SerializeField] private GameObject OtherMenus;
[SerializeField] private TMP_Text title;

void Start()
{
    title.text = "2Sticky:2Crunk";
}
 void Update()
    {
        if (Global.Instance.isDead)
        {
            OtherMenus.SetActive(false);
            Menu.SetActive(true);  
            Time.timeScale = 0f;
            title.text = "Blacked Out!";
            return;
        }
        menuInput = Input.GetKeyDown(KeyCode.Escape);
        if (menuInput)
        {
            if (!menuActive)
            {
                Menu.SetActive(true);  
                Time.timeScale = 0f;
            }
            else
            {
                Menu.SetActive(false);
                Time.timeScale = 1f;
            }
        menuActive= !menuActive;
        }
    }
}
