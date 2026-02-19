using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Revente Effect")]
public class ReventeUpgradeEffect : BuildingUpgradeEffect
{
    public override void Apply(GameObject building)
    {
        PlayerMoney playerMoney = FindObjectOfType<PlayerMoney>();
        UpgradeBuilding upgradeBuilding = building.GetComponent<UpgradeBuilding>();

        if (playerMoney != null && upgradeBuilding != null)
        {
            int prixrevente = Mathf.RoundToInt(upgradeBuilding.originalCost * 0.7f);
            playerMoney.Add(prixrevente);
            Destroy(building);
            Debug.Log($"[Upgrade] Revente Upgrade applied. Player money increased by {prixrevente}. New amount: {playerMoney.CurrentAmount}");
        }
        else
        {
            Debug.LogWarning($"[Upgrade] No PlayerMoney component found in the scene. Cannot apply Revente Upgrade.");
        }

    }
}
