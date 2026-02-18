using UnityEngine;

public class UpgradeBuilding : MonoBehaviour
{
    private GameManager gameManager;
    private Transform playerTransform;
    [SerializeField] private float detectionRange = 5f;

    [SerializeField] private BuildingUpgradeData[] availableUpgrades;

    private bool playerIsHere = false;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null || gameManager == null) return;

        bool inRange = ToolsSceneRange.IsWithinRange(transform, playerTransform, detectionRange);
        bool isPreparation = gameManager.currentPhase == GameManager.GamePhase.Preparation;

        if (isPreparation && inRange)
        {
            if (!playerIsHere)
            {
                playerIsHere = true;
                UpgradeMenuManager.Instance.ShowMenu(this, availableUpgrades);
            }
        }
        else if (playerIsHere)
        {
            playerIsHere = false;
            UpgradeMenuManager.Instance.HideMenu();
        }
    }

    public void ApplyUpgrade(BuildingUpgradeData upgrade)
    {
        upgrade.effect.Apply(gameObject);
    }
}