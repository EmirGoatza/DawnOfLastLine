using UnityEngine;
using static ElementStates;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;


public class ElementHandler : MonoBehaviour
{
    
    private ElementType state;

    public float burnDamage;
    public GameObject lightningVFXPrefab;
    
    // --- Status buildup ---
    [Header("Status Buildup")]
    public float buildupDecayRate = 5f;       
    public float buildupThreshold = 100f;     
    public float effectDuration = 5f;     
    private Dictionary<ElementType, bool> canDecay = new Dictionary<ElementType, bool>();

    private Dictionary<ElementType, float> buildupAmounts = new();
    [HideInInspector] public bool isBurning = false;
    [HideInInspector] public bool isWet = false;

    [Header("Shock Values")] public float radius = 5f;
    public float shockDamage = 10f;
    public int jumps = 3 ;

    [Header("Wet Values")]
    public float wetMultiplier = 1.2f;
    public float slowMultiplier = 0.7f;

	[Header("Entry data")]
    public GameObject FireEntryfbx;
    public GameObject WaterEntryfbx;
    public GameObject ElectricityEntryfbx;
    public Transform bottom;

    [Header("State fbx")]
    private GameObject fireVFXPrefab;
    private GameObject waterVFXPrefab;
    private GameObject electricityVFXPrefab;
    private GameObject currentFbx;
    
    static SkillType ToType(ElementType type)
    {
        switch (type)
        {
            case ElementType.Fire:
                return SkillType.Fire;
            case ElementType.Water:
                return SkillType.Water;
            case ElementType.Electricity:
                return SkillType.Electricity;
            default:
                throw new ArgumentException($"No corresponding SkillType for {type}");
        }
    }

    public ElementType GetElementType()
    {
        return state;
    }  

    public DamageHandler.DamageInfo GetDamageInfo(float damage)
    {
        DamageHandler.DamageInfo info = new DamageHandler.DamageInfo();
        
        info.damageAmount  = damage;
        info.elementType = GetElementType();
        return info;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            state = ElementType.Physical;
        }
        else state = ElementType.Electricity;
        
        foreach (ElementType type in Enum.GetValues(typeof(ElementType)))
        {
            canDecay[type] = true;
        }
        
        FillFbx();
        ToggleFbx();
        
        switch (state)
        {
            case ElementType.Electricity:
                if(ElectricityEntryfbx != null) 
                    Instantiate(ElectricityEntryfbx,  bottom.position, bottom.rotation);
                break;
            case ElementType.Water:
                if (WaterEntryfbx != null)
                    Instantiate(WaterEntryfbx, bottom.position, bottom.rotation);
                break;
            case ElementType.Fire:
                if(FireEntryfbx != null)
                    Instantiate(FireEntryfbx, bottom.position, bottom.rotation);
                break;
        }
    }

    void Update()
    {
        DecayBuildup();

        if (gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            HandleInput();
        }
    }

private void HandleInput()
    {
        bool pressUp    = Input.GetKeyDown(KeyCode.I);
        bool pressLeft  = Input.GetKeyDown(KeyCode.J);
        bool pressDown  = Input.GetKeyDown(KeyCode.K);
        bool pressRight = Input.GetKeyDown(KeyCode.L);

        // Détection Manette (D-Pad)
        if (Gamepad.current != null)
        {
            pressUp    |= Gamepad.current.dpad.up.wasPressedThisFrame;
            pressLeft  |= Gamepad.current.dpad.left.wasPressedThisFrame;
            pressDown  |= Gamepad.current.dpad.down.wasPressedThisFrame;
            pressRight |= Gamepad.current.dpad.right.wasPressedThisFrame;
        }

        // Application de l'élément sélectionné
        if (pressUp)    TrySelectElement(ElementType.Fire);
        if (pressLeft)  TrySelectElement(ElementType.Water);
        if (pressRight) TrySelectElement(ElementType.Electricity);
        if (pressDown)  TrySelectElement(ElementType.Physical);
    }

    private void TrySelectElement(ElementType targetType)
    {
        if (targetType == ElementType.Physical)
        {
            if (state != ElementType.Physical)
            {
                state = targetType;
                ToggleFbx();

                Debug.Log("[ElementHandler] Élément sélectionné : Physique (Bas)");
            }
            return;
        }

        SkillType skill = ToType(targetType);
        var ppm = PlayerProgressManager.Instance;

        // Si l'élément est déjà débloqué, on l'équipe
        if (ppm.IsUnlocked(skill))
        {
            if (state != targetType)
            {
                state = targetType;
                ToggleFbx();

                Debug.Log($"[ElementHandler] Élément sélectionné : {targetType}");
            }
        }
        // Sinon, on tente de le débloquer
        else
        {
            Debug.Log($"[ElementHandler] Élément {targetType} non débloqué. Tentative d'achat avec les points de compétence...");

            if (ppm.TryUnlock(skill))
            {
                state = targetType;
                ToggleFbx();

                Debug.Log($"[ElementHandler] Succès ! Élément {targetType} débloqué et équipé !");
            }
            else
            {
                Debug.Log($"[ElementHandler] Échec : Pas assez de points pour débloquer {targetType}. Il faut {ppm.GetCost(skill)} points.");
            }
        }
    }


    void ChangeState(ElementType newState)
    {
        if (newState == ElementType.Physical)
        {
            state = newState;
            return;
        }

        if (gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            var ppm = PlayerProgressManager.Instance;
            var element = ToType(newState);

            if (!ppm.IsUnlocked(element) && !ppm.TryUnlock(element))
                return;
        }

        state = newState;
                ToggleFbx();
        
    }

    public void AddBuildup(ElementType type, float amount)
    {
        
        if (type == ElementType.Physical || type == state) return;
    
        if(type == ElementType.Water )
            buildupAmounts[ElementType.Fire] = Mathf.Max(0f, buildupAmounts[ElementType.Fire] - amount);


        if (!buildupAmounts.ContainsKey(type))
            buildupAmounts[type] = 0f;

        if (buildupAmounts[type] >= buildupThreshold) return;

        if (isBurning && type == ElementType.Fire || isWet && type == ElementType.Water) return;

        buildupAmounts[type] = Mathf.Min(buildupThreshold, buildupAmounts[type] + amount);
        Debug.Log($"Buildup {type} updated to {buildupAmounts[type]} on {gameObject.name}");

        // --- Freeze le decay pour 1 seconde ---
        canDecay[type] = false;
        StartCoroutine(UnfreezeDecay(type));        
        
        if (buildupAmounts[type] >= buildupThreshold)
        {
            switch (type)
            {
                case ElementType.Fire:
                    isBurning = true;
                    break;
                case ElementType.Water:
                    isWet = true;
                    break;
                case ElementType.Electricity:
                    Health health = GetComponent<Health>();
                    health.ApplyShock(shockDamage, radius,jumps);
                    buildupAmounts[type] = 0;
                    break;
            }
        }
            
    }

    public void DecayBuildup()
    {
        List<ElementType> keys = new List<ElementType>(buildupAmounts.Keys);

        foreach (var type in keys)
        {
            if (!canDecay[type]) 
                continue; // skip si gelé

            if (buildupAmounts[type] <= 0f)
                continue;

            buildupAmounts[type] -= buildupDecayRate * Time.deltaTime;
            buildupAmounts[type] = Mathf.Max(0f, buildupAmounts[type]);

            if (buildupAmounts[type] == 0f)
            {
                switch (type)
                {
                    case ElementType.Fire:
                        isBurning = false;
                        break;

                    case ElementType.Water:
                        isWet = false;
                        break;
                }
            }
        }
    }

    private IEnumerator UnfreezeDecay(ElementType type)
    {
        yield return new WaitForSeconds(1f);
        canDecay[type] = true;
    }
    

    public float DefenseValue(ElementType damageType)
    {
        // Physical prend toujours les dégâts normaux
        if (damageType == ElementType.Physical)
            return 1f;

        // Si le joueur est en Physical, tous les dégâts élémentaires font 1.2x
        if (state == ElementType.Physical)
            return 1.2f;

        // Faiblesses / résistances
        // Cycle : Eau -> Feu -> Electricité -> Eau
        if (IsWeakAgainst(damageType, state))
            return 1.5f;
        else if (IsWeakAgainst(state, damageType))
            return 0.5f;
    
        // Aucun bonus/malus
        return 1f;
    }

    // Helper pour savoir si 'a' est faible contre 'b'
    bool IsWeakAgainst(ElementType a, ElementType b)
    {
        
        return (a == ElementType.Water && b == ElementType.Fire) ||
               (a == ElementType.Fire && b == ElementType.Electricity) ||
               (a == ElementType.Electricity && b == ElementType.Water);
    }

    
    public void SpawnShockVFX(Vector3 source, Vector3 destination)
    {
        // Instancier le VFX **au point de destination**
        GameObject vfx = Instantiate(lightningVFXPrefab, destination, Quaternion.identity);
        Debug.Log("Spawning shock vfx...");
        
        // Calculer la direction **vers la source**
        Vector3 direction = source - destination; 
        float distance = direction.magnitude;

        // Aligner l’axe Y du prefab avec la direction
        vfx.transform.up = direction.normalized;

        // Ajuster la scale Y pour que l’éclair couvre toute la distance
        Vector3 scale = vfx.transform.localScale;
        scale.y = distance;
        vfx.transform.localScale = 0.5f * scale;
    }

        void FillFbx()
    {
        Transform fireVFX = null;
        Transform waterVFX = null;
        Transform electricityVFX = null;

        foreach (Transform child in GetComponentsInChildren<Transform>(true)) // true pour inclure les désactivés
        {
            if (child.CompareTag("Fire")) fireVFX = child;
            else if (child.CompareTag("Water")) waterVFX = child;
            else if (child.CompareTag("Electricity")) electricityVFX = child;
        }
        
        fireVFXPrefab = fireVFX != null ? fireVFX.gameObject : null;
        electricityVFXPrefab = electricityVFX != null ? electricityVFX.gameObject : null;
        waterVFXPrefab = waterVFX != null ? waterVFX.gameObject : null;
    }

    private void ToggleFbx()
    {
        if (currentFbx != null)
            currentFbx.SetActive(false);
        

        switch (state)
        {
            case ElementType.Fire:
                currentFbx = fireVFXPrefab;
                break;
            case  ElementType.Water:
                currentFbx = waterVFXPrefab;
                break;
            case ElementType.Electricity:
                currentFbx = electricityVFXPrefab;
                break;
            default: 
                currentFbx = null;
                break;
        }
        
        if(currentFbx != null)
            currentFbx.SetActive(true);
    }
    
}