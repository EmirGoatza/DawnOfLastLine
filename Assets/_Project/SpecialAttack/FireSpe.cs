using UnityEngine;
using System.Collections;

public class FireSpe : SpecialBase
{
    [Header("Zone de feu (DPS)")]
    public float attackRadius = 6f;
    [Tooltip("Durée totale du sort de zone en secondes")]
    public float duration = 4f;
    [Tooltip("Fréquence d'application des dégâts (ex: 0.5 = dégâts toutes les demi-secondes)")]
    public float tickRate = 0.5f; 

    [Header("Placement par défaut")]
    [Tooltip("Distance d'apparition devant le joueur s'il n'y a pas d'ennemi verrouillé")]
    public float defaultForwardDistance = 10f;

    [Header("Cibles")]
    public LayerMask targetLayers;

    protected override void Execute()
    {
        Vector3 spawnPosition = transform.position;

        if (playerHealth != null)
        {
            EnemyTarget targeting = playerHealth.GetComponent<EnemyTarget>();

            if (targeting != null && targeting.currentTarget != null)
            {
                spawnPosition = targeting.currentTarget.position;
            }
            else
            {
                spawnPosition = playerHealth.transform.position + (playerHealth.transform.forward * defaultForwardDistance);
            }
            
            spawnPosition.y = playerHealth.transform.position.y; 
        }

        transform.position = spawnPosition;

        StartCoroutine(DamageOverTimeRoutine());
    }

    private IEnumerator DamageOverTimeRoutine()
    {
        float timer = 0f;

        // OPTIONNEL : Si vous voulez que chaque "tick" de feu fasse moins mal que les dégâts de base,
        // vous pouvez diviser la valeur de damageInfo.damageAmount ici.
        DamageHandler.DamageInfo tickDamageInfo = damageInfo;
        tickDamageInfo.damageAmount /= 4.0f;
        
        while (timer < duration)
        {
            ApplyAreaDamage(tickDamageInfo);
            
            yield return new WaitForSeconds(tickRate);
            timer += tickRate;
        }

        Destroy(gameObject);
    }

    private void ApplyAreaDamage(DamageHandler.DamageInfo info)
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRadius, targetLayers);
        
        foreach (Collider hitCollider in hitColliders)
        {
            Health targetHealth = hitCollider.GetComponentInParent<Health>();
            
            if (targetHealth != null && targetHealth != playerHealth)
            {
                Enemy enemyScript = hitCollider.GetComponentInParent<Enemy>();
                
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(info);
                }
                else
                {
                    targetHealth.TakeDamage(info);
                }

                if (playerStats != null && playerStats.omnivampirisme > 0 && playerHealth != null)
                {
                    float healAmount = targetHealth.DamageToTake(info) * (playerStats.omnivampirisme / 100f);
                    playerHealth.Heal(healAmount);
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0.4f, 0, 0.4f);
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}