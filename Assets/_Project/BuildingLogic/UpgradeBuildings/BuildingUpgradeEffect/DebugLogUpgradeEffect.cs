using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Debug Log Effect")]
public class DebugLogUpgradeEffect : BuildingUpgradeEffect
{
    [SerializeField] private string message = "Upgrade applied!";

    public override void Apply(GameObject building)
    {
        Debug.Log($"[Upgrade] {building.name} -> {message}");
    }
}
