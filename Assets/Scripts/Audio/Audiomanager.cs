using UnityEngine;

public class Audiomanager : MonoBehaviour
{
    public static Audiomanager Instance;
    private AudioSource audiosource;

    void Awake()
    {
        if(Instance != null)
        {
            if(Instance != this)
            {
                Destroy(this);
                return;
            }
        }
        Instance = this;
        DontDestroyOnLoad(Instance);
    }

    void Start()
    {
        audiosource = GetComponent<AudioSource>();
    }
        public void PlayClip(AudioClip clip)
    {
        audiosource.PlayOneShot(clip);
    }
}
