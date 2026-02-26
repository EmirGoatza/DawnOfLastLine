using UnityEngine;
using System;

public class ManaSystem : MonoBehaviour
{
    [Header("Mana Settings")]
    public float maxMana = 100f;
    public float currentMana;
    
    [Header("Regen & Costs")]
    public float passiveRegenRate = 5f;
    public float elementDrainRate = 10f;
    public float specialAttackCost = 25f;

    public Action OnManaEmpty;

    void Start()
    {
        currentMana = maxMana;
    }

    void Update()
    {
        RegenMana();
    }

    private void RegenMana()
    {
        if (currentMana < maxMana)
        {
            currentMana += passiveRegenRate * Time.deltaTime;
            currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        }
    }

    public void DrainMana()
    {
        if (currentMana > 0)
        {
            currentMana -= elementDrainRate * Time.deltaTime;
            
            if (currentMana <= 0)
            {
                currentMana = 0;
                OnManaEmpty?.Invoke();
            }
        }
    }

    public bool TryConsumeManaForSpecial()
    {
        if (currentMana >= specialAttackCost)
        {
            currentMana -= specialAttackCost;
            if(currentMana <= 0)
                currentMana = 1;
            return true;
        }
        return false;
    }
}