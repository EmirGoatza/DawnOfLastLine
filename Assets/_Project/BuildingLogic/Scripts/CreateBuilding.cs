using UnityEngine;
using UnityEngine.InputSystem;

public class CreateBuilding : MonoBehaviour
{
    private GameManager gameManager;
    private Transform playerTransform; // Pour stocker la position du joueur

    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private BuildingCreationData[] availableBuildings;
    [SerializeField] private GameObject visualZone;

    private bool playerIsHere = false;
    private bool isBuilt = false; // Pour empêcher de construire par-dessus

    private GameObject currentBuilding;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();

        // On cherche le joueur par son Tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (isBuilt && currentBuilding == null)
        {
            isBuilt = false; // La zone redevient libre !
        }

        // Si le joueur n'est pas là, ou qu'on a déjà construit un bâtiment, on arrête
        if (playerTransform == null || gameManager == null || isBuilt) return;

        // On calcule la distance
        bool inRange = ToolsSceneRange.IsWithinRange(transform, playerTransform, detectionRange);


        bool holdInput =
            (Gamepad.current != null && Gamepad.current.buttonNorth.isPressed) ||
            (Keyboard.current != null && Keyboard.current.eKey.isPressed);

        // Si le menu est fermé, on reset le flag
        if (CreateMenuManager.Instance != null && !CreateMenuManager.Instance.IsOpen)
        {
            playerIsHere = false;
        }

        // ouverture : maintien
        if (inRange && holdInput)
        {
            if (!playerIsHere)
            {
                playerIsHere = true;
                CreateMenuManager.Instance.ShowMenu(this, availableBuildings);
            }
        }

        // fermeture automatique si on sort de zone
        if (playerIsHere && !inRange)
        {
            playerIsHere = false;
            CreateMenuManager.Instance.HideMenu();
        }
    }

    // Fonction pour construire
    public void Build(BuildingCreationData buildingData)
    {
        Quaternion rotation = transform.rotation;
        Debug.Log($"Spawning building {buildingData.buildingPrefab.name} at {transform.position} with rotation {rotation}");

        Quaternion rotationOffset = Quaternion.Euler(buildingData.spawnRotationOffset);

        GameObject spawnedBuilding = Instantiate(
            buildingData.buildingPrefab,
            transform.position + buildingData.spawnOffset,
            rotation * rotationOffset
        );

        currentBuilding = spawnedBuilding;

        UpgradeBuilding upgradeScript = spawnedBuilding.GetComponent<UpgradeBuilding>();

        if (upgradeScript != null)
        {
            upgradeScript.originalCost = buildingData.cost;
        }

        isBuilt = true;
    }
}