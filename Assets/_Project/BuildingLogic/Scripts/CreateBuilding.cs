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

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        
        // On cherche le joueur par son Tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        // Si le joueur n'est pas là, ou qu'on a déjà construit un bâtiment, on arrête
        if (playerTransform == null || gameManager == null || isBuilt) return;

        // On calcule la distance
        bool inRange = ToolsSceneRange.IsWithinRange(transform, playerTransform, detectionRange);
        
        bool isPreparation = gameManager.currentPhase == GameManager.GamePhase.Preparation;

        bool holdInput =
            (Gamepad.current != null && Gamepad.current.buttonNorth.isPressed) ||
            (Keyboard.current != null && Keyboard.current.eKey.isPressed);

        // Si le menu est fermé, on reset le flag
        if (CreateMenuManager.Instance != null && !CreateMenuManager.Instance.IsOpen)
        {
            playerIsHere = false;
        }

        // ouverture : maintien
        if (isPreparation && inRange && holdInput)
        {
            if (!playerIsHere)
            {
                playerIsHere = true;
                CreateMenuManager.Instance.ShowMenu(this, availableBuildings);
            }
        }

        // fermeture automatique si on sort de zone
        if (playerIsHere && (!inRange || !isPreparation))
        {
            playerIsHere = false;
            CreateMenuManager.Instance.HideMenu();
        }
    }

    // Fonction pour construire
    public void Build(BuildingCreationData buildingData)
    {
        GameObject spawnedBuilding = Instantiate(buildingData.buildingPrefab, transform.position, transform.rotation);

        // On cherche le script UpgradeBuilding sur ce nouveau bâtiment
        UpgradeBuilding upgradeScript = spawnedBuilding.GetComponent<UpgradeBuilding>();

        // Si on l'a trouvé, on lui transmet le prix
        if (upgradeScript != null)
        {
            upgradeScript.originalCost = buildingData.cost; 
        }
        
        isBuilt = true; // On bloque la zone
        
        if (visualZone != null) 
        {
            visualZone.SetActive(false); // On cache la petite zone transparente
        }
    }
}