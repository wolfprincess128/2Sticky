using UnityEngine;
public class AbilityComponent : MonoBehaviour
{
    [SerializeField] private int referenceIndex;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            AbilityManager.Instance.SwitchWeapon(referenceIndex);
            Destroy(gameObject);
        }
    }
}
