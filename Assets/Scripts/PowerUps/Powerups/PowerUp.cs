
using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    public string Name;
    public float Duration;
    public int Price;
    public bool isActive;

    private float originalDuration;
    private float timer;

    protected virtual void Awake()
    {
        originalDuration = Duration;
    }

    public void Activate()
    {
        timer = originalDuration;
        isActive = true;
    }

    public void CountDown()
    {
        if (!isActive) return;

        doEffect();

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 0;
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
