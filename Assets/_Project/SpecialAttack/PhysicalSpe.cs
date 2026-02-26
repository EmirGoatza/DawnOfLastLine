using UnityEngine;

public class PhysicalSpe : SpecialBase
{
    [Header("Paramètres de l'attaque de zone")]
    public float attackRadius = 5f;
    public float lifetime = 1.5f;

    [Header("Cibles")]
    public LayerMask targetLayers;

    protected override void Execute()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRadius, targetLayers);
        
        foreach (Collider hitCollider in hitColliders)
        {
            Health targetHealth = hitCollider.GetComponentInParent<Health>();
            
            if (targetHealth != null)
            {
                Enemy enemyScript = hitCollider.GetComponentInParent<Enemy>();

                damageInfo.damageAmount /= 2.0f;
                
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(damageInfo);
                }
                else
                {
                    targetHealth.TakeDamage(damageInfo);
                }

                if (playerStats != null && playerStats.omnivampirisme > 0 && playerHealth != null)
                {
                    float healAmount = targetHealth.DamageToTake(damageInfo) * (playerStats.omnivampirisme / 100f);
                    playerHealth.Heal(healAmount);
                }
            }
        }

        Destroy(gameObject, lifetime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.5f);
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}