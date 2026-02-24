using UnityEngine;
using System.Collections.Generic;

public class WaterSpecial : SpecialBase
{
    [Header("Paramètres du Rectangle")]
    [Tooltip("La longueur de l'attaque devant le joueur")]
    public float boxLength = 8f;
    
    [Tooltip("La largeur de l'attaque")]
    public float boxWidth = 4f;

    [Tooltip("La hauteur de la hitbox (pour s'assurer de toucher les ennemis de différentes tailles)")]
    public float boxHeight = 2f;

    private float directionOffsetAngle = 90f;

    [Header("Paramètres Généraux")]
    public float lifetime = 2f;
    public LayerMask targetLayers;

    private HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

    protected override void Execute()
    {
        alreadyHit.Clear();

        Quaternion correctedRotation = Quaternion.Euler(0, directionOffsetAngle, 0) * transform.rotation;
        Vector3 correctedForward = Quaternion.Euler(0, directionOffsetAngle, 0) * transform.forward;

        Vector3 boxCenter = transform.position + correctedForward * (boxLength / 2f);
        
        Vector3 halfExtents = new Vector3(boxWidth / 2f, boxHeight / 2f, boxLength / 2f);

        Collider[] hitColliders = Physics.OverlapBox(boxCenter, halfExtents, correctedRotation, targetLayers);

        foreach (Collider hitCollider in hitColliders)
        {
            ApplyDamage(hitCollider);
        }

        Destroy(gameObject, lifetime);
    }

    private void ApplyDamage(Collider hitCollider)
    {
        GameObject rootObj = hitCollider.transform.root.gameObject;
        if (alreadyHit.Contains(rootObj)) return;
        alreadyHit.Add(rootObj);

        Health targetHealth = hitCollider.GetComponentInParent<Health>();
        
        if (targetHealth != null && targetHealth != playerHealth)
        {
            Enemy enemyScript = hitCollider.GetComponentInParent<Enemy>();
            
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

    void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        
        Quaternion correctedRotation = Quaternion.Euler(0, directionOffsetAngle, 0) * transform.rotation;
        Vector3 correctedForward = Quaternion.Euler(0, directionOffsetAngle, 0) * transform.forward;

        Vector3 boxCenter = transform.position + correctedForward * (boxLength / 2f);
        Vector3 boxSize = new Vector3(boxWidth, boxHeight, boxLength);

        Matrix4x4 oldMatrix = Gizmos.matrix;
        
        Gizmos.matrix = Matrix4x4.TRS(boxCenter, correctedRotation, Vector3.one);
        
        Gizmos.DrawWireCube(Vector3.zero, boxSize);
        
        Gizmos.matrix = oldMatrix;
    }
}