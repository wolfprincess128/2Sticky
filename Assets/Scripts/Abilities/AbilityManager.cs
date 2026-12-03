using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public static AbilityManager Instance;
    public Ability[] Abilities = new Ability[3];
    public GameObject[] abilitiesPrefab = new GameObject[3];
    public GameObject[] pickupPrefab = new GameObject[3];
    private AbilityFiring weapon;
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
    private void Start()
    {
        weapon = GameObject.Find("player").GetComponent<AbilityFiring>();

        for (int i = 0; i < Abilities.Length; i++)
        {
            GameObject instance = Instantiate(abilitiesPrefab[i], new Vector3(0,1000,0), Quaternion.identity);
            Abilities[i] = instance.GetComponent<Ability>();
        }
    }
    public void SwitchWeapon(int _index)
    {
        weapon.ability = Abilities[_index];
    }
}