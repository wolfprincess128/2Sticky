using UnityEngine;
using System.Collections;

public abstract class PowerUp : MonoBehaviour
{
    public string Name;
    public float Duration;
    public int Price;
    private float originalDuration;
    public bool isActive;

    public void CountDown()
    {
        originalDuration = Duration;
        doEffect();
        Duration -= Time.deltaTime;

    if (Duration <= 0)
    {
        Duration = originalDuration;
        isActive = false;
        Debug.Log(Name + " is not active");
        endEffect();
    }
    }
    protected virtual void doEffect()
    {

    }

    protected virtual void endEffect()
    {
        
    }
}