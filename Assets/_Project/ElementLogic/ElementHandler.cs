using UnityEngine;
using static ElementStates;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ElementHandler : MonoBehaviour
{
    public ElementType state;
    public bool canSwitchElements = true;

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

    [Header("Shock Values")]
    public float radius = 5f;
    public float shockDamage = 10f;
    public int jumps = 3;
    public int jumpLimit = 20;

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
    private ManaSystem manaSystem;
    public Action<ElementType> OnSkillPointError;
    public Action<ElementType> OnElementChanged;

    static SkillType ToType(ElementType type)
    {
        switch (type)
        {
            case ElementType.Fire: return SkillType.Fire;
            case ElementType.Water: return SkillType.Water;
            case ElementType.Electricity: return SkillType.Electricity;
            default: throw new ArgumentException($"No corresponding SkillType for {type}");
        }
    }

    public ElementType GetElementType()
    {
        return state;
    }

    public DamageHandler.DamageInfo GetDamageInfo(float damage)
    {
        DamageHandler.DamageInfo info = new DamageHandler.DamageInfo();
        info.damageAmount = damage;
        info.elementType = GetElementType();
        return info;
    }

    void Start()
    {
        manaSystem = GetComponent<ManaSystem>();

        InitializeDictionaries();

        FillFbx();
        ToggleFbx();

        switch (state)
        {
            case ElementType.Electricity:
                if (ElectricityEntryfbx != null)
                {
                    GameObject vfx = Instantiate(ElectricityEntryfbx, bottom.position, bottom.rotation);
                    Destroy(vfx,3f);
                }
                break;
            case ElementType.Water:
                if (WaterEntryfbx != null)
                {
                    GameObject vfx = Instantiate(WaterEntryfbx, bottom.position, bottom.rotation);
                    Destroy(vfx, 3f);
                }
                break;
            case ElementType.Fire:
                if (FireEntryfbx != null)
                {
                    GameObject vfx = Instantiate(FireEntryfbx, bottom.position, bottom.rotation);
                    Destroy(vfx, 3f);
                }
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

        if (state != ElementType.Physical && manaSystem != null)
        {
            manaSystem.DrainMana();

            if (manaSystem.currentMana <= 0)
            {
                Debug.Log("Plus de mana ! Retour forcé à l'état Physique.");
                TrySelectElement(ElementType.Physical);
            }
        }
    }

    private void HandleInput()
    {
        if (!canSwitchElements) return;

        bool pressUp = Input.GetKeyDown(KeyCode.I);
        bool pressLeft = Input.GetKeyDown(KeyCode.J);
        bool pressDown = Input.GetKeyDown(KeyCode.K);
        bool pressRight = Input.GetKeyDown(KeyCode.L);

        if (Gamepad.current != null)
        {
            pressUp |= Gamepad.current.dpad.up.wasPressedThisFrame;
            pressLeft |= Gamepad.current.dpad.left.wasPressedThisFrame;
            pressDown |= Gamepad.current.dpad.down.wasPressedThisFrame;
            pressRight |= Gamepad.current.dpad.right.wasPressedThisFrame;
        }

        if (pressUp) TrySelectElement(ElementType.Fire);
        if (pressLeft) TrySelectElement(ElementType.Water);
        if (pressRight) TrySelectElement(ElementType.Electricity);
        if (pressDown) TrySelectElement(ElementType.Physical);
    }

    private void TrySelectElement(ElementType targetType)
    {
        if (targetType != ElementType.Physical && manaSystem != null && manaSystem.currentMana <= 0)
        {
            Debug.Log("[ElementHandler] Impossible d'équiper un élément : Pas de mana !");
            return;
        }

        if (targetType == ElementType.Physical)
        {
            if (state != ElementType.Physical)
            {
                state = targetType;
                ToggleFbx();
                OnElementChanged?.Invoke(state);
                Debug.Log("[ElementHandler] Élément sélectionné : Physique (Bas)");
            }
            return;
        }

        SkillType skill = ToType(targetType);
        var ppm = PlayerProgressManager.Instance;

        if (ppm.IsUnlocked(skill))
        {
            if (state != targetType)
            {
                state = targetType;
                ToggleFbx();
                OnElementChanged?.Invoke(state);
                Debug.Log($"[ElementHandler] Élément sélectionné : {targetType}");
            }
        }
        else
        {
            if (ppm.TryUnlock(skill))
            {
                state = targetType;
                ToggleFbx();
                OnElementChanged?.Invoke(state);
                Debug.Log($"[ElementHandler] Succès ! Élément {targetType} débloqué et équipé !");
            }
            else
            {
                Debug.Log("Pas assez de points de compétence pour débloquer !");
                OnSkillPointError?.Invoke(targetType);
            }
        }
    }

    public void AddBuildup(ElementType type, float amount)
    {
        if (gameObject.CompareTag("MainBuilding")) return;
        if (type == ElementType.Physical || type == state) return;
        if (type == ElementType.Water) buildupAmounts[ElementType.Fire] = Mathf.Max(0f, buildupAmounts[ElementType.Fire] - amount);
        if (!buildupAmounts.ContainsKey(type)) buildupAmounts[type] = 0f;
        if (buildupAmounts[type] >= buildupThreshold) return;
        if (isBurning && type == ElementType.Fire || isWet && type == ElementType.Water) return;

        buildupAmounts[type] = Mathf.Min(buildupThreshold, buildupAmounts[type] + amount);

        canDecay[type] = false;
        StartCoroutine(UnfreezeDecay(type));

        if (buildupAmounts[type] >= buildupThreshold)
        {
            switch (type)
            {
                case ElementType.Fire: isBurning = true; break;
                case ElementType.Water: isWet = true; break;
                case ElementType.Electricity:
                    Health health = GetComponent<Health>();
                    health.ApplyShock(shockDamage, radius, jumps);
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
            if (!canDecay[type]) continue;
            if (buildupAmounts[type] <= 0f) continue;

            buildupAmounts[type] -= buildupDecayRate * Time.deltaTime;
            buildupAmounts[type] = Mathf.Max(0f, buildupAmounts[type]);

            if (buildupAmounts[type] == 0f)
            {
                switch (type)
                {
                    case ElementType.Fire: isBurning = false; break;
                    case ElementType.Water: isWet = false; break;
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
        if (damageType == ElementType.Physical) return 1f;
        if (state == ElementType.Physical) return 1.2f;

        if (IsWeakAgainst(damageType, state)) return 1.5f;
        else if (IsWeakAgainst(state, damageType)) return 0.5f;

        return 1f;
    }

    bool IsWeakAgainst(ElementType a, ElementType b)
    {
        return (a == ElementType.Water && b == ElementType.Fire) ||
               (a == ElementType.Fire && b == ElementType.Electricity) ||
               (a == ElementType.Electricity && b == ElementType.Water);
    }

    public void SpawnShockVFX(Vector3 source, Vector3 destination)
    {
        if (lightningVFXPrefab == null) return;
        GameObject vfx = Instantiate(lightningVFXPrefab, destination, Quaternion.identity);
        Vector3 direction = source - destination;
        float distance = direction.magnitude;

        vfx.transform.up = direction.normalized;
        Vector3 scale = vfx.transform.localScale;
        scale.y = distance;
        vfx.transform.localScale = 0.3f * scale;
        Destroy(vfx, 2f);
    }

    void FillFbx()
    {
        Transform fireVFX = null;
        Transform waterVFX = null;
        Transform electricityVFX = null;

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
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
        if (currentFbx != null) currentFbx.SetActive(false);

        switch (state)
        {
            case ElementType.Fire: currentFbx = fireVFXPrefab; break;
            case ElementType.Water: currentFbx = waterVFXPrefab; break;
            case ElementType.Electricity: currentFbx = electricityVFXPrefab; break;
            default: currentFbx = null; break;
        }

        if (currentFbx != null) currentFbx.SetActive(true);
    }

    public void EnableElementSwitching(bool enable)
    {
        canSwitchElements = enable;
    }

    public void ResetAllEffects()
    {
        // Reset états
        isBurning = false;
        isWet = false;

        InitializeDictionaries();

        // Remet en physique par sécurité
        state = ElementType.Physical;
        ToggleFbx();

        OnElementChanged?.Invoke(state);
        Debug.Log("[ElementHandler] Tous les effets élémentaires ont été réinitialisés.");
    }

    public void CleanseEffects()
    {
        isBurning = false;
        isWet = false;

        InitializeDictionaries();

        Debug.Log("[ElementHandler] Les statuts (Brûlure, Mouillé, etc.) ont été purgés.");
    }
    
    void InitializeDictionaries()
    {
        buildupAmounts.Clear();
        canDecay.Clear();

        foreach (ElementType type in Enum.GetValues(typeof(ElementType)))
        {
            if (type == ElementType.Physical)
                continue;

            canDecay[type] = true;
            buildupAmounts[type] = 0f;
        }
    }

    public float GetBuildupPercentage(ElementType type)
    {
        if (buildupAmounts != null && buildupAmounts.ContainsKey(type))
        {
            return buildupAmounts[type] / buildupThreshold;
        }
        return 0f;
    }
}