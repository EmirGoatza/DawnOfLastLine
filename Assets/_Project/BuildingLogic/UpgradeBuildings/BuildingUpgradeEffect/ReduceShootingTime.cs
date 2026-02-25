using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Reduce Shooting Time Effect")]
public class ReduceShootingTimeEffect : BuildingUpgradeEffect
{
    [SerializeField] private int reductionAmount = 1;

    public override void Apply(GameObject building)
    {
        Cannon Cannon = building.GetComponent<Cannon>();
        if(Cannon != null)
        {
            Debug.Log($"[Upgrade] Applying Reduce Shooting Time Upgrade to {building.name}. Current cooldown: {Cannon.countdown}");
            Cannon.countdown = Mathf.Max(0, Cannon.countdown - reductionAmount);
            Debug.Log($"[Upgrade] {building.name} -> Shooting time reduced by {reductionAmount}. New cooldown: {Cannon.countdown}");
        }
        else
        {
            Debug.LogWarning($"[Upgrade] {building.name} does not have a Cannon component. Cannot apply Reduce Shooting Time Upgrade.");
        }
    }
}