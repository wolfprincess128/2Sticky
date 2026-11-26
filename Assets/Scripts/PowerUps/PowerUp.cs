using UnityEngine;

public class PowerUp
{
    public string powerupName;
    public float powerupDuration;
    public int powerupPrice;
    public bool isActive;
    private float originalDuration;

    public PowerUp()
    {
        powerupName = "Test Powerup";
        powerupDuration = 10;
    }

    public PowerUp(string _name, float _duration, int _price)
    {
        powerupName = _name;
        powerupDuration = _duration;
        originalDuration = _duration;
        powerupPrice = _price;
    }
    public void CountDown()
    {
        powerupDuration -= Time.deltaTime;
        if (powerupDuration <= 0)
        {
            powerupDuration = originalDuration;
            isActive = false;
            Debug.Log(powerupName+" is not active");
        }
    }
}
