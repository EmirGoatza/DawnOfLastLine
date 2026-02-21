using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class UpgradeBuilding : MonoBehaviour
{
    private GameManager gameManager;
    private Transform playerTransform;
    [SerializeField] private float detectionRange = 5f;

    [SerializeField] private BuildingUpgradeData[] availableUpgrades;
    [Header("Informations de base")]
    public int originalCost;

    private bool playerIsHere = false;

    private Dictionary<BuildingUpgradeData, int> upgradesTaken = new();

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

        bool holdInput =
            (Gamepad.current != null && Gamepad.current.buttonNorth.isPressed) ||
            (Keyboard.current != null && Keyboard.current.eKey.isPressed);

        // Si le menu est fermé, on reset le flag
        if (!UpgradeMenuManager.Instance.IsOpen)
        {
            playerIsHere = false;
        }

        // OUVERTURE : maintien
        if (isPreparation && inRange && holdInput)
        {
            if (!playerIsHere)
            {
                playerIsHere = true;
                UpgradeMenuManager.Instance.ShowMenu(this, availableUpgrades);
            }
        }

        // FERMETURE automatique si on sort de zone
        if (playerIsHere && (!inRange || !isPreparation))
        {
            playerIsHere = false;
            UpgradeMenuManager.Instance.HideMenu();
        }
    }



    public void ApplyUpgrade(BuildingUpgradeData upgrade)
    {
        upgrade.effect.Apply(gameObject);
        if (!upgradesTaken.ContainsKey(upgrade))
            upgradesTaken[upgrade] = 0;

        upgradesTaken[upgrade]++;
    }


    public int GetUpgradeCount(BuildingUpgradeData upgrade)
    {
        if (upgradesTaken.TryGetValue(upgrade, out int count))
            return count;
        return 0;
    }

}