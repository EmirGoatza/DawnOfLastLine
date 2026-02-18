using UnityEngine;
using static ElementStates;
using System;


public class ElementHandler : MonoBehaviour
{
    
    private ElementType state;
    private ElementEffect effect;

    public float burnDamage;

    SkillType toType(ElementType type)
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

    public ElementType GetType()
    {
        return state;
    }

    public ElementEffect GetEffect()
    {
        return effect;
    }

    public DamageHandler.DamageInfo GetDamageInfo(float damage)
    {
        DamageHandler.DamageInfo info = new DamageHandler.DamageInfo();
        
        info.damageAmount  = damage;
        info.elementType = GetType();
        return info;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        state = ElementType.Physical;
        effect = ElementEffect.None;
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
            var element = toType(newState);

            if (!ppm.IsUnlocked(element) && !ppm.TryUnlock(element))
                return;
        }

        state = newState;
    }


    void ApplyEffect(ElementEffect newEffect)
    {
        effect = newEffect;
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

}
