using UnityEngine;

public class ElectricitySpecial : SpecialBase
{
    [Header("Paramètres du Bouclier")]
    [Tooltip("Durée de l'invincibilité (en secondes)")]
    public float duration = 5f;

    [Header("Ajustements Visuels")]
    [Tooltip("Ajuste la taille du bouclier (1 = taille de base, 1.5 = plus grand, etc.)")]
    public float shieldScale = 1.5f;

    [Tooltip("Décale le bouclier par rapport au point central du joueur (ex: Y=1 pour le remonter)")]
    public Vector3 centerOffset = new Vector3(0f, 1f, 0f);

    protected override void Execute()
    {
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.length > 0)
            {
                anim.speed = stateInfo.length / duration;
            }
        }

        if (playerHealth != null)
        {
            transform.SetParent(playerHealth.transform);
            transform.localPosition = centerOffset;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one * shieldScale;
            
            playerHealth.isInvulnerable = true; 

            ElementHandler elementHandler = playerHealth.GetComponent<ElementHandler>();
            if (elementHandler != null)
            {
                elementHandler.CleanseEffects();
                Debug.Log("Le bouclier électrique a purgé toutes les altérations d'état !");
            }
        }

        Destroy(gameObject, duration);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.isInvulnerable = false;
        }
    }
}