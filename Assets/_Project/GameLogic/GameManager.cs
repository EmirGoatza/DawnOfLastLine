using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GamePhase { Preparation, Attack }

    [Header("Game State")]
    public GamePhase currentPhase = GamePhase.Preparation;

    [Header("Wave Management")]
    [SerializeField] private float preparationDuration = 10f;
    [SerializeField] private TMP_Text waveDisplayUI;
    public int currentWave = 0;
    private float preparationTimer;

    [SerializeField] private List<WaveManager> lanes;

    [Header("Player / Building")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform buildingTransform;
    [SerializeField] private float activationDistance = 5f;

    [Header("Game Over")]
    [SerializeField] private MainBuilding mainBuilding;
    [SerializeField] private float restartDelay = 2f;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TMP_Text gameOverText;

    [Header("Preparation UI")]
    [SerializeField] private TMP_Text preparationText;
    [SerializeField] private float blinkSpeed = 0.5f;


    [Header("Augment Selection")]
    [SerializeField] private AugmentSelectionUI augmentUI;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        preparationText.text = "Préparez-vous contre la horde...\nDébut dans " + Mathf.CeilToInt(preparationDuration) + " secondes";
        if (waveDisplayUI != null)
        {
            waveDisplayUI.text = "Manche : " + currentWave;
        }
        StartPreparationPhase();
    }

    void Update()
    {
        if (currentPhase == GamePhase.Preparation)
        {
            HandlePreparation();
        }
        else if (currentPhase == GamePhase.Attack)
        {
            CheckEndOfWave();
        }
    }

    void HandlePreparation()
    {
        // Si le menu d'augmentation est ouvert, on ne fait rien d'autre ici
        if (augmentUI.gameObject.activeSelf) return;

        preparationTimer -= Time.deltaTime;

        bool playerNear =
            Vector3.Distance(player.position, buildingTransform.position) <= activationDistance;

        /// Texte de préparation
        if (preparationText)
        {
            string baseText =
                "Préparez-vous contre la horde...\nDébut dans " +
                Mathf.CeilToInt(preparationTimer) + " secondes";

            if (playerNear)
            {
                float alpha = Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed));
                int alphaInt = Mathf.RoundToInt(alpha * 255);
                string alphaHex = alphaInt.ToString("X2");

                baseText += $"\n\n<color=#FFFF00{alphaHex}>Appuyez sur E ou Triangle pour appeler la horde en avance</color>";

            }

            preparationText.text = baseText;
        }

        /// Logique de début de la phase d'attaque
        bool timerFinished = preparationTimer <= 0f;


        bool inputPressed =
            Keyboard.current.eKey.wasPressedThisFrame ||
            (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame);

        bool inputPpresed = Keyboard.current.pKey.wasPressedThisFrame;

        if (timerFinished || (playerNear && inputPressed) || inputPpresed)
        {
            StartAttackPhase();
        }
    }

    void StartPreparationPhase()
    {
        currentPhase = GamePhase.Preparation;
        preparationTimer = preparationDuration;

        if (preparationText)
        {
            preparationText.gameObject.SetActive(true);
        }

        augmentUI.Show();
    }

    void StartAttackPhase()
    {
        currentWave++;
        currentPhase = GamePhase.Attack;

        if (waveDisplayUI != null)
        {
            waveDisplayUI.text = "Manche : " + currentWave;
        }

        if (preparationText) { preparationText.gameObject.SetActive(false); }

        foreach (var lane in lanes)
        {
            lane.StartWave(currentWave);
        }
    }

    void CheckEndOfWave()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            StartPreparationPhase();
        }
    }

    void OnEnable()
    {
        mainBuilding.OnCoreDestroyed += HandleGameOver;
    }

    void OnDisable()
    {
        mainBuilding.OnCoreDestroyed -= HandleGameOver;
    }

    void HandleGameOver()
    {
        if (gameOverUI) gameOverUI.SetActive(true);
        StartCoroutine(RestartGameRoutine());
    }

    IEnumerator RestartGameRoutine()
    {
        float remainingTime = restartDelay;

        while (remainingTime > 0f)
        {
            if (gameOverText)
            {
                gameOverText.text =
                    $"Game Over\nLa partie se relancera dans {remainingTime:F1} secondes";
            }

            remainingTime -= Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    void OnDrawGizmos()
    {
        if (buildingTransform == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(buildingTransform.position, activationDistance);
    }
}
