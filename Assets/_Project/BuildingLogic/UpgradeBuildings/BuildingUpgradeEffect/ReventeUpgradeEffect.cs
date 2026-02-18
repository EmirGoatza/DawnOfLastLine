using UnityEngine;

[CreateAssetMenu(menuName = "Building/Effects/Revente Effect")]
public class ReventeUpgradeEffect : BuildingUpgradeEffect
{
        [SerializeField] private int prixrevente = 20;
    public override void Apply(GameObject building)
    {
        PlayerMoney playerMoney = FindObjectOfType<PlayerMoney>();
        if (playerMoney != null)
        {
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
