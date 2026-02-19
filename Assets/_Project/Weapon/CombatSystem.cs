using UnityEngine;
using UnityEngine.Serialization;

public class CombatSystem : MonoBehaviour
{
    [Header("Réglages VFX")]
    public GameObject slashPrefab;
    public GameObject fireSlashPrefab;
    public GameObject electricitySlashPrefab;
    public GameObject waterSlashPrefab;
    
    public Transform slashSpawnPoint;
    public GameObject hitboxLight;
    public GameObject hitboxHeavy;
    
    private PlayerCombat playerCombat;
    public ElementHandler elementHandler;
    
    private int currentDamage;
    private bool heavy = false;


    public void setcurrentDamage(int damage)
    {
        currentDamage = damage;
    }

    public void setHeavy(string currentcombo)
    {
        if (currentcombo == "Heavy")
        {
            heavy = true;
        }
        else heavy = false;
    }
    
    void Start()
    {
        playerCombat = GetComponentInParent<PlayerCombat>();
        elementHandler = GetComponent<ElementHandler>();
    }

    public void TriggerSlash()
    {
        if (slashPrefab != null && slashSpawnPoint != null)
        {
            Quaternion finalRotation = transform.rotation * Quaternion.Euler(90, 0, 0);

            GameObject vfx;
            switch(elementHandler.GetType())
            {
                case ElementStates.ElementType.Physical : 
                    vfx = Instantiate(slashPrefab, slashSpawnPoint.position, finalRotation);
                    break;
                case ElementStates.ElementType.Fire :
                    vfx = Instantiate(fireSlashPrefab, slashSpawnPoint.position, finalRotation);
                    break;
                case ElementStates.ElementType.Water:
                    vfx = Instantiate(waterSlashPrefab, slashSpawnPoint.position, finalRotation);
                    break;
                case ElementStates.ElementType.Electricity:
                    vfx = Instantiate(electricitySlashPrefab, slashSpawnPoint.position, finalRotation);
                    break;
                default:
                    vfx = Instantiate(slashPrefab, slashSpawnPoint.position, finalRotation);
                    break;
            }

            if (playerCombat != null && heavy)
            {
                vfx.transform.localScale *= playerCombat.heavyScaleMultiplier;
                Heavy(currentDamage);
            }
            else Light(currentDamage);
            
            /*SlashHitbox hitbox = vfx.GetComponent<SlashHitbox>();
            if (hitbox != null)
            {
                hitbox.Setup(damage, playerCombat.combatStats, playerCombat.GetComponent<Health>());
            }
            else
            {
                Debug.LogWarning("Le prefab de Slash n'a pas le script 'SlashHitbox' !");
            }*/
            
            Destroy(vfx, 2f); 
        }
    }

    private void Heavy(int damage)
    {
        CharDamageHandler damageHandler = hitboxHeavy.GetComponent<CharDamageHandler>();
        DamageHandler.DamageInfo info = elementHandler.GetDamageInfo(damage);
        damageHandler.ActivateHitbox(info);
    }

    private void Light(int damage)
    {
        CharDamageHandler damageHandler  = hitboxLight.GetComponent<CharDamageHandler>();
        DamageHandler.DamageInfo info = elementHandler.GetDamageInfo(damage);
        damageHandler.ActivateHitbox(info);
    }

}