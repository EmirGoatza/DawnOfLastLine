using UnityEngine;
using UnityEngine.Serialization;

public class CombatSystem : MonoBehaviour
{
    [Header("Réglages Attaques Spéciales")]
    public GameObject physicalSpecialPrefab;
    public GameObject fireSpecialPrefab;
    public GameObject waterSpecialPrefab;
    public GameObject electricitySpecialPrefab;

    [Header("Réglages VFX")]
    public GameObject slashPrefab;
    public GameObject fireSlashPrefab;
    public GameObject electricitySlashPrefab;
    public GameObject waterSlashPrefab;
    
    [Header("Position et taille")]
    public Transform slashSpawnPoint;
    public float SpecialoffsetY;
    public GameObject hitboxLight;
    public GameObject hitboxHeavy;
    
    private PlayerCombat playerCombat;
    public ElementHandler elementHandler;
    
    private int currentDamage;
    private bool heavy = false;

    private Quaternion slashRotation = Quaternion.identity;
    private float slashSpeed = 1f;
    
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
            Quaternion finalRotation = transform.rotation * Quaternion.Euler(90, 0, 0) * slashRotation;

            GameObject vfx;
            switch(elementHandler.GetElementType())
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
            
            ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.playbackSpeed = slashSpeed;
            }

            slashSpeed = 1f;
            slashRotation = Quaternion.identity;
            
            Destroy(vfx, 2f); 
        }
    }

    public void TriggerSpecial()
{
    GameObject prefabToSpawn = null;

    // Sélectionne le bon prefab en fonction de l'élément actif
    switch (elementHandler.GetElementType())
    {
        case ElementStates.ElementType.Physical:
            prefabToSpawn = physicalSpecialPrefab;
            break;
        case ElementStates.ElementType.Fire:
            prefabToSpawn = fireSpecialPrefab;
            break;
        case ElementStates.ElementType.Water:
            prefabToSpawn = waterSpecialPrefab;
            break;
        case ElementStates.ElementType.Electricity:
            prefabToSpawn = electricitySpecialPrefab;
            break;
    }

        if (prefabToSpawn != null && slashSpawnPoint != null)
        {
            // Instancie l'attaque spéciale
            Vector3 offsetY = new(0, SpecialoffsetY, 0);
            Quaternion correctedRotation = transform.rotation * Quaternion.Euler(0, -90, 0);
            GameObject specialVfx = Instantiate(prefabToSpawn, slashSpawnPoint.position - offsetY, correctedRotation);

            // Initialise l'attaque via l'interface commune
            SpecialBase specialLogic = specialVfx.GetComponent<SpecialBase>();

            if (specialLogic != null)
            {
                DamageHandler.DamageInfo info = elementHandler.GetDamageInfo(currentDamage);
                Health playerHealth = playerCombat.GetComponent<Health>();

                // Passe les informations vitales à l'attaque
                specialLogic.Initialize(info, playerCombat.combatStats, playerHealth);
            }
            else
            {
                Debug.LogWarning("Le prefab d'attaque spéciale n'a pas de script héritant de SpecialBase !");
            }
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

    public void SetupSlashSpeed(float speed)
    {
        slashSpeed = speed;
    }

    public void SetupSlashRotation()
    {
        slashRotation = Quaternion.Euler(0f, 180f, 0f);
    }
}