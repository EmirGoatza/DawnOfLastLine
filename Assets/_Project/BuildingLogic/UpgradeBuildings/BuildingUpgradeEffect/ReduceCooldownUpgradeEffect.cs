using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Reduce Cooldown Effect")]
public class ReduceCooldownEffect : BuildingUpgradeEffect
{
    [SerializeField] private int reductionAmount = 1;

    public override void Apply(GameObject building)
    {
        SpawnBuilding spawnBuilding = building.GetComponent<SpawnBuilding>();
        if(spawnBuilding != null)
        {
            Debug.Log($"[Upgrade] Applying Reduce Cooldown Upgrade to {building.name}. Current cooldown: {spawnBuilding.countdown}");
            spawnBuilding.countdown = Mathf.Max(0, spawnBuilding.countdown - reductionAmount);
            Debug.Log($"[Upgrade] {building.name} -> Cooldown reduced by {reductionAmount}. New cooldown: {spawnBuilding.countdown}");
        }
        else
        {
            Debug.LogWarning($"[Upgrade] {building.name} does not have a SpawnBuilding component. Cannot apply Reduce Cooldown Upgrade.");
        }
    }
}
