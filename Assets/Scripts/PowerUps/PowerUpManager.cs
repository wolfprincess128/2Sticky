using UnityEngine;
using UnityEngine.InputSystem;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;
    public PowerUp[] powerUps = new PowerUp[6];
    public int[] powerupCount = new int[6];
    public GameObject[] powerupPrefab = new GameObject[6];
    private PlayerController Player;
    private PowerUpUIManager powerupUI;
    private CameraController camFOV;
    public AudioClip drinkSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
           Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Player = GameObject.Find("player").GetComponent<PlayerController>();
        powerupUI = GameObject.Find("UserInterface").GetComponent<PowerUpUIManager>();
        camFOV = GameObject.Find("Camera").GetComponent<CameraController>();
        powerupUI.populateUI();
        for (int i = 0; i < powerUps.Length; i++)
        {
            GameObject instance = Instantiate(powerupPrefab[i], new Vector3(0,1000,0), Quaternion.identity);
            powerUps[i] = instance.GetComponent<PowerUp>();
        }
    }
    void Update()
    {
        HandleCountdowns();
        HandlePowerupSelection();
        HandlePowerUpUI();
    }
    private void HandlePowerUpUI()
    {
        for (int i = 0; i < powerupCount.Length; i++)
        {
            if (powerupCount[i] > 0)
            {
                powerupUI.UpdatePowerUps(i,powerupCount[i].ToString() + " " +powerUps[i].Name);
            }
        }
    }
    private void HandleCountdowns()
    {
        for (int i = 0; i < powerUps.Length; i++)
        {
            if (powerUps[i].isActive == true)
            {
                powerUps[i].CountDown();
            }
        }
    }
    private void HandlePowerupSelection()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            ActvatePowerup(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            ActvatePowerup(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            ActvatePowerup(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            ActvatePowerup(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            ActvatePowerup(4);
        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            ActvatePowerup(5);
    }
    private void ActvatePowerup(int _Index)
    {
        if (powerUps[_Index].isActive == false && powerupCount[_Index] > 0)
            {  
                if (_Index == 0) camFOV.resetFOV();
                else camFOV.SwitchFOV();
                powerUps[_Index].Activate();
                powerupCount[_Index]--;
                Audiomanager.Instance.PlayClip(drinkSound);
                Debug.Log("Your Powerup is !!! Active!!!");
                powerupUI.UpdatePowerUps(_Index,"");
            }

    }

}
