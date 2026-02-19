using UnityEngine;

public abstract class SpecialBase : MonoBehaviour
{
    protected DamageHandler.DamageInfo damageInfo;
    protected PlayerStats playerStats;
    protected Health playerHealth;

    // Méthode appelée par le CombatSystem lors de l'instanciation
    public virtual void Initialize(DamageHandler.DamageInfo info, PlayerStats stats, Health health)
    {
        damageInfo = info;
        playerStats = stats;
        playerHealth = health;
        
        Execute();
    }

    // Chaque élément définira sa propre logique ici
    protected abstract void Execute();
}