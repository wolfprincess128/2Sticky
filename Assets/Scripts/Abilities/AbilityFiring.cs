using UnityEngine;
using System.Collections;


public class AbilityFiring : MonoBehaviour
{
    [SerializeField] private Ability ability;
    private Global Global;
    void Start()
    {
        Global = GameObject.Find("player").GetComponent<Global>();
        StartCoroutine(ProjectileFire());
    }

    IEnumerator ProjectileFire()
    {
        while(true)
        {
            if (!Global.inShop)
            {
                GameObject projectile = Instantiate(ability.projectile, transform.position, transform.rotation);
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                Audiomanager.Instance.PlayClip(ability.projectileSound);
                rb.AddForce(transform.forward * ability.projectileSpeed, ForceMode.Impulse);
            }

                yield return new WaitForSeconds(ability.projectileRate);
            }
    }
}
 
