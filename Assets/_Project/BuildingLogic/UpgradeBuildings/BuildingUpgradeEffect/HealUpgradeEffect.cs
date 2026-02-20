using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Heal Effect")]
public class HealUpgradeEffect : BuildingUpgradeEffect
{
    public override void Apply(GameObject building)
    {
        int healAmount = 20; 
        HealBuilding healBuilding = building.GetComponent<HealBuilding>();
        if(healBuilding != null)
        {
            Health buildingHealth = healBuilding.GetComponent<Health>();
            if (buildingHealth != null)
            {
                buildingHealth.Heal(healAmount);
            }
        }
        else
        {
            Debug.LogWarning($"[Upgrade] {building.name} does not have a HealBuilding component. Cannot apply Heal Upgrade.");
        }
    }
}
