using UnityEngine;

public class Global : MonoBehaviour
{
    public static Global Instance;

    public bool inShop;
    public bool isPaused;
    public bool isDead;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
