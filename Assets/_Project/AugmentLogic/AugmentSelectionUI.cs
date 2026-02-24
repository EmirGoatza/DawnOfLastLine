using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class AugmentSelectionUI : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private RectTransform augmentPanel;
    [SerializeField] private CanvasGroup canvasGroup;
    private List<GameObject> cardPrefabs = new List<GameObject>(); // remplie automatiquement à partir du dossier "Resources/AugmentCards"
    [SerializeField] private int numberOfCardsToSpawn = 3;
    [SerializeField] private GameObject player;
    [SerializeField] private float inputCooldown = 0f;

    private List<AugmentCardUI> cards = new List<AugmentCardUI>();
    private int currentIndex = 0;
    private float lastInputTime;
    private bool isActive = false;
    private bool stickInUse = false;


    [Header("FadeIn/FadeOut")]
    [SerializeField] private float fadeInDuration = 3f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    [Header("Debug")]
    [SerializeField] private bool forceFirstCard = false;
    [SerializeField] private string forcedCardName;

    private void LoadAllPrefabs()
    {
        if (cardPrefabs.Count > 0) return; // Déjà chargé

        GameObject[] loadedPrefabs = Resources.LoadAll<GameObject>("Augments");
        cardPrefabs.AddRange(loadedPrefabs);

        if (cardPrefabs.Count == 0)
        {
            Debug.LogError("Aucun prefab d'Augment trouvé dans Resources/Augments !");
        }
        else
        {
            Debug.Log($"Nombre d'Augments chargés : {cardPrefabs.Count}");
        }
    }

    void Update()
    {
        if (!isActive) return;

        HandleNavigation();
        HandleSelection();
    }

    public void Show()
    {
        Debug.Log("Affichage de l'UI de sélection d'Augment");
        UpgradeMenuManager.Instance.HideMenu();
        if (cardPrefabs.Count == 0)
        {
            LoadAllPrefabs();
        }
        GenerateCards();

        gameObject.SetActive(true);
        isActive = true;
        currentIndex = 0;
        HighlightCurrent();

        ElementHandler elementHandler = player.GetComponent<ElementHandler>();
        if (elementHandler != null)
            elementHandler.EnableElementSwitching(false);


        // On lance le fondu
        StartCoroutine(FadeIn());
    }

    public void Hide()
    {
        isActive = false;
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeInDuration);
            Time.timeScale = 1f - canvasGroup.alpha;
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        Time.timeScale = 0f;
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeOutDuration);
            Time.timeScale = Mathf.Clamp01(elapsed / fadeOutDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        Time.timeScale = 1f;

        ElementHandler elementHandler = player.GetComponent<ElementHandler>();
        if (elementHandler != null)
        {
            elementHandler.EnableElementSwitching(true);
        }
        gameObject.SetActive(false);
    }


    private void GenerateCards()
    {
        // Nettoyage
        foreach (Transform child in augmentPanel)
        {
            Destroy(child.gameObject);
        }
        cards.Clear();

        List<GameObject> pool = new List<GameObject>(cardPrefabs);

        // -----------------------------
        // Force une carte si spécifié
        // -----------------------------
        if (forceFirstCard && !string.IsNullOrEmpty(forcedCardName))
        {
            Debug.LogWarning("Attention, carte forcée utilisée dans AugmentSelectionUI !");
            GameObject forcedPrefab = pool.Find(p => p.name == forcedCardName);

            if (forcedPrefab != null)
            {
                GameObject forcedCardObj = Instantiate(forcedPrefab, augmentPanel);
                forcedCardObj.transform.localScale = Vector3.one;

                AugmentCardUI forcedUI = forcedCardObj.GetComponent<AugmentCardUI>();
                if (forcedUI != null)
                {
                    cards.Add(forcedUI);
                }

                pool.Remove(forcedPrefab);
            }
            else
            {
                Debug.LogWarning($"Carte forcée '{forcedCardName}' introuvable !");
            }
        }

        // -----------------------------
        // Génération aléatoire du reste
        // -----------------------------
        while (cards.Count < numberOfCardsToSpawn && pool.Count > 0)
        {
            int randomIndex = Random.Range(0, pool.Count);
            GameObject cardObj = Instantiate(pool[randomIndex], augmentPanel);
            cardObj.transform.localScale = Vector3.one;

            AugmentCardUI cardUI = cardObj.GetComponent<AugmentCardUI>();
            if (cardUI != null)
            {
                cards.Add(cardUI);
            }

            pool.RemoveAt(randomIndex);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(augmentPanel);
    }

    void HandleNavigation()
    {
        if (Time.unscaledTime - lastInputTime < inputCooldown) return;

        float move = 0f;

        // ===== KEYBOARD =====
        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) move = 1;
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) move = -1;
        }

        // ===== GAMEPAD =====
        if (Gamepad.current != null)
        {
            // ---- DPAD (flèches manette) ----
            if (Gamepad.current.dpad.right.wasPressedThisFrame)
                move = 1;

            if (Gamepad.current.dpad.left.wasPressedThisFrame)
                move = -1;

            // ---- STICK ----
            float stick = Gamepad.current.leftStick.x.ReadValue();

            if (!stickInUse && Mathf.Abs(stick) > 0.5f)
            {
                move = Mathf.Sign(stick);
                stickInUse = true;
            }
            else if (Mathf.Abs(stick) < 0.2f)
            {
                stickInUse = false;
            }
        }

        if (move != 0)
        {
            currentIndex = Mathf.Clamp(currentIndex + (int)move, 0, cards.Count - 1);
            HighlightCurrent();
            lastInputTime = Time.unscaledTime;
        }
    }


    void HandleSelection()
    {
        bool validate = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                        (Gamepad.current != null && (Gamepad.current.buttonNorth.wasPressedThisFrame || Gamepad.current.buttonSouth.wasPressedThisFrame));

        if (validate && cards.Count > 0)
        {
            AugmentData data = cards[currentIndex].augmentData;
            if (data != null && data.effect != null)
            {
                data.effect.Apply(player);
            }
            Hide();
        }
    }

    void HighlightCurrent()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].SetSelected(i == currentIndex);
        }
    }
}