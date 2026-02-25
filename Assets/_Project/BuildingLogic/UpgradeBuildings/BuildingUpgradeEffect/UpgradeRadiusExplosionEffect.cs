using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Upgrade Radius Explosion Effect")]
public class UpgradeRadiusExplosionEffect : BuildingUpgradeEffect
{
    [SerializeField] private float radiusIncrease = 1f;

    public override void Apply(GameObject building)
    {
        Cannon Cannon = building.GetComponent<Cannon>();
        if(Cannon != null)
        {
            Debug.Log($"[Upgrade] Applying Upgrade Radius Explosion Effect to {building.name}. Current radius: {Cannon.explosionRadius}");
            Cannon.explosionRadius += radiusIncrease;
            Debug.Log($"[Upgrade] {building.name} -> Radius increased by {radiusIncrease}. New radius: {Cannon.explosionRadius}");
        }
        else
        {
            Debug.LogWarning($"[Upgrade] {building.name} does not have a Cannon component. Cannot apply Upgrade Radius Explosion Effect.");
        }
    }
}