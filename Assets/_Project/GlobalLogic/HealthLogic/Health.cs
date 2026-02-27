using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    public float regenerationRate = 0f; // En points de vie par seconde
    private float regenerationTimer = 0f;
    public bool isInvulnerable = false;

    public UnityEvent OnDeath;
    public UnityEvent<float, float> OnHealthChanged;

    [HideInInspector] public  ElementHandler elementHandler;

    public float MaxHealth
    {
        get => maxHealth;
        set
        {
            maxHealth = value;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    public float CurrentHealth
    {
        get => currentHealth;
        set
        {
            currentHealth = value;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    public float Regeneration
    {
        get => regenerationRate;
        set => regenerationRate = value;
    }

    public bool IsDead { get; private set; } = false;

    void Awake()
    {
        currentHealth = maxHealth;

        if (GetComponent<HealthDamagePopup>() == null)
        {
            gameObject.AddComponent<HealthDamagePopup>();
        }
        if (GetComponent<HealthAddedPopup>() == null)
        {
            gameObject.AddComponent<HealthAddedPopup>();
        }

        if (elementHandler == null)
        {
            elementHandler = GetComponent<ElementHandler>();
        }
    }

    void Update()
    {
        ApplyRegeneration();
        if(elementHandler.isBurning) ApplyBurn();
    }

    public float DamageToTake(DamageHandler.DamageInfo damageInfo)
    {
        float amount = damageInfo.damageAmount;
        float multiplier = elementHandler.DefenseValue(damageInfo.elementType);
        
        return amount * multiplier;
    }
    
    public void TakeDamage(DamageHandler.DamageInfo damageInfo)
    {
        if (IsDead || isInvulnerable) return;

        float amount = DamageToTake(damageInfo);
        if(elementHandler.isWet) amount *= elementHandler.wetMultiplier;
        
        CurrentHealth -= amount;
        // Debug.Log($"{gameObject.name} a maintenant {currentHealth} HP.");
        Debug.Log($"{damageInfo.damageAmount} damage dealt to {gameObject.name}");
        elementHandler.AddBuildup(damageInfo.elementType, 3.0f * damageInfo.damageAmount);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            IsDead = true;

            // Debug.Log($"{gameObject.name} meurt !");
            // On prévient tous ceux qui écoutent
            OnDeath?.Invoke();
        }
    }
    
    public void TakeDamage(DamageHandler.DamageInfo damageInfo, bool buildup)
    {
        if (IsDead) return;

        float amount = DamageToTake(damageInfo);
        if(elementHandler.isWet) amount *= elementHandler.wetMultiplier;
        
        CurrentHealth -= amount;
        // Debug.Log($"{gameObject.name} a maintenant {currentHealth} HP.");
        if(buildup) elementHandler.AddBuildup(damageInfo.elementType, 1.5f * damageInfo.damageAmount);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            IsDead = true;

            // Debug.Log($"{gameObject.name} meurt !");
            // On prévient tous ceux qui écoutent
            OnDeath?.Invoke();
        }
    }

    public void ResetHealth()
    {
        IsDead = false;
        CurrentHealth = maxHealth;
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }


    public void ApplyRegeneration()
    {
        if(regenerationRate <= 0) return;

        regenerationTimer += Time.deltaTime;
        if (regenerationTimer >= 1f)
        {
            Heal(regenerationRate);
            regenerationTimer = 0f;
        }
    }

    private float burnTickInterval = 0.5f; 
    private float nextBurnTick = 0f;

    private void ApplyBurn()
    {
        if (Time.time >= nextBurnTick)
        {
            nextBurnTick = Time.time + burnTickInterval;

            DamageHandler.DamageInfo damageInfo = new DamageHandler.DamageInfo();
            damageInfo.elementType = ElementStates.ElementType.Fire;
            damageInfo.damageAmount = elementHandler.burnDamage; 

            TakeDamage(damageInfo, false);
        }
    }

    public void ApplyShock(float amount, float radius, int maxJumps)
    {
        DamageHandler.DamageInfo damageInfo = new DamageHandler.DamageInfo();
        damageInfo.elementType = ElementStates.ElementType.Electricity;
        damageInfo.damageAmount = amount;
        TakeDamage(damageInfo, false);
        StartCoroutine(ChainShockCoroutine(transform.position, amount, radius, maxJumps, new HashSet<GameObject>()));
    }

    private IEnumerator ChainShockCoroutine(Vector3 position, float damage, float radius, int jumpsLeft, HashSet<GameObject> alreadyHit)
    {
        if (jumpsLeft <= 0 || damage <= 0f) yield break;

        Collider[] hits = Physics.OverlapSphere(position, radius);
        int limit = elementHandler.jumpLimit;
        foreach (var hit in hits)
        {
            
            if (!hit.CompareTag(gameObject.tag)) continue;
            if (alreadyHit.Contains(hit.gameObject)) continue;
            if (limit == 0) break;
            alreadyHit.Add(hit.gameObject);

            Health health = hit.GetComponent<Health>();
            if (health != null)
            {
                DamageHandler.DamageInfo damageInfo = new DamageHandler.DamageInfo();
                damageInfo.elementType = ElementStates.ElementType.Electricity;
                damageInfo.damageAmount = damage;

                health.TakeDamage(damageInfo, false);
                elementHandler.SpawnShockVFX(position, hit.transform.position);

                yield return new WaitForSeconds(0.5f);

                StartCoroutine(ChainShockCoroutine(hit.transform.position, damage * 0.7f, radius, jumpsLeft - 1, alreadyHit));
                limit--;
            }

        }
    }

}