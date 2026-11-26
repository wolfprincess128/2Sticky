using UnityEngine;
using UnityEngine.InputSystem;

public class PowerUpManager : MonoBehaviour
{
    private PowerUp[] powerUps = new PowerUp[6];
    public int[] powerupCount = new int[6];
    private PlayerController Player;
    private PlayerHealth playerHP;
    private PowerUpUIManager powerupUI;
    private BarManager BarUI;
    private CameraController camFOV;
    public AudioClip drinkSound;
    void Start()
    {
        Player = GameObject.Find("player").GetComponent<PlayerController>();
        playerHP = GameObject.Find("player").GetComponent<PlayerHealth>();
        powerupUI = GameObject.Find("UserInterface").GetComponent<PowerUpUIManager>();
        camFOV = GameObject.Find("Camera").GetComponent<CameraController>();
        BarUI = GameObject.Find("UserInterface").GetComponent<BarManager>();
        powerupUI.populateUI();

        powerUps[0] = new PowerUp("water", 1, 200);
        powerUps[1] = new PowerUp("Rum and Whine", 7, 300);
        powerUps[2] = new PowerUp("10 for £5 shots", 7, 300);
        powerUps[3] = new PowerUp("Straight Vodka", 3, 300);
        powerUps[4] = new PowerUp("Ego Martini", 10, 1000);
        powerUps[5] = new PowerUp("Lights Out", 1, 3000);
    }
    void Update()
    {
        HandleCountdowns();
        HandlePowerupSelection();
        HandlePowerUpEffects();
        HandlePowerUpUI();
    }
    private void HandlePowerUpUI()
    {
        for (int i = 0; i < powerupCount.Length; i++)
        {
            if (powerupCount[i] > 0)
            {
                powerupUI.UpdatePowerUps(i,powerupCount[i].ToString() + " " +powerUps[i].powerupName);
            }
        }
    }
    public void HandleShopNames()
    {
        for (int i = 0; i < powerupCount.Length; i++)
        {
            BarUI.SetNames(i,powerUps[i].powerupName,powerUps[i].powerupPrice);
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

    private void HandlePowerUpEffects()
    {
        for (int i = 0; i < powerUps.Length; i++)
        {
            switch(i)
            {
                case 0:
                    //
                    break;
                case 1:
                    Player.isSpeedEffect = powerUps[i].isActive;
                    break;
                case 2:
                    EnemyBlob.isSlowEffect = powerUps[i].isActive;
                    break;
                case 3:
                   playerHP.isInvincible = powerUps[i].isActive;
                    break;
                case 4:
                    //
                    break;
                case 5:
                    //
                    break;
                
                default:
                    Debug.Log("no power up with index " + i);
                    break;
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
                powerUps[_Index].isActive = true;
                powerupCount[_Index]--;
                Audiomanager.Instance.PlayClip(drinkSound);
                Debug.Log("Your Powerup is !!! Active!!!");
                powerupUI.UpdatePowerUps(_Index,"");
            }

    }

}
