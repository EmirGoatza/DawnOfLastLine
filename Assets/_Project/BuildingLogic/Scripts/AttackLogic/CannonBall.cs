using System;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public GameObject explosionVFX;
    public float range;
    public float damageAmount;
    
    private bool isArmed = false;

    private void Start()
    {
        Invoke(nameof(Arm), 0.2f);
        Destroy(gameObject, 10f);
    }

    private void Arm()
    {
        isArmed = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isArmed) return;
        if (other.GetComponent<CannonBall>() != null) return;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, range);
        Debug.Log($"Cannonball hit: {other.gameObject.name}");
        foreach (Collider col in colliders)
        {
            if (col.gameObject.CompareTag("Enemy"))
            {
                Health health = col.gameObject.GetComponent<Health>();
                if (health != null)
                {
                    DamageHandler.DamageInfo info;
                    info.damageAmount =  damageAmount;
                    info.elementType = ElementStates.ElementType.Physical;
                    health.TakeDamage(info);
                }
            }
        }

        GameObject vfx = Instantiate(explosionVFX,  transform.position, transform.rotation);
        //vfx.transform.localScale = new Vector3(range, range, range);
        Destroy(vfx, 2.1f); 
        Destroy(gameObject);
    }
}
