using UnityEngine;

public class PowerUpComponent : MonoBehaviour
{
    [SerializeField] private int referenceIndex;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PowerUpManager.Instance.powerupCount[referenceIndex]++;
            Destroy(gameObject);
        }
    }
}
