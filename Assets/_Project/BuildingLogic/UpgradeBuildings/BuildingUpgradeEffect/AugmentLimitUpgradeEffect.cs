using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Augment Limit Effect")]
public class AugmentLimitUpgradeEffect : BuildingUpgradeEffect
{
    [SerializeField] private int additionalAugments = 1;

    public override void Apply(GameObject building)
    {
        SpawnBuilding spawnBuilding = building.GetComponent<SpawnBuilding>();
        if (spawnBuilding != null)
        {
            Debug.Log($"[Upgrade] Applying Augment Limit Upgrade to {building.name}. Current limit: {spawnBuilding.limit}");
            spawnBuilding.limit += additionalAugments;
            Debug.Log($"[Upgrade] {building.name} -> Augment limit increased by {additionalAugments}. New limit: {spawnBuilding.limit}");
        }
        else
        {
            Debug.LogWarning($"[Upgrade] {building.name} does not have a SpawnBuilding component. Cannot apply Augment Limit Upgrade.");
        }
    }
}
