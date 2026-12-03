using UnityEngine;
using System.Collections;


public class AbilityFiring : MonoBehaviour
{
    public Ability ability;
    void Start()
    {
        StartCoroutine(ProjectileFire());
    }

    IEnumerator ProjectileFire()
    {
        while(true)
        {
            if (!Global.Instance.inShop)
            {                
                GameObject projectile = Instantiate(ability.projectile, transform.position, transform.rotation);
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                rb.AddForce(transform.forward * ability.projectileSpeed, ForceMode.Impulse);
                Destroy(projectile, 10);
            }

                yield return new WaitForSeconds(ability.projectileRate);
            }
    }
}
 
