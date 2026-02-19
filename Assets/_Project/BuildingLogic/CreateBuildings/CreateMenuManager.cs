using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CreateMenuManager : MonoBehaviour
{
    public static CreateMenuManager Instance;

    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private float wheelRadius = 200f;

    private List<CreateButtonUI> buttons = new();

    private CreateBuilding currentZone;

    private PlayerMoney playerMoney;

    private int currentIndex = -1;
    private bool isActive = false;

    public bool IsOpen => isActive;

    private CharMove playerMove;

    const float deadZone = 0.5f;

    [Header("Not enough money popup")]
    [SerializeField] private FloatingMessageUI floatingMessage;

    void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
        playerMoney = FindObjectOfType<PlayerMoney>();
    }

    void Update()
    {
        if (!isActive) return;

        HandleNavigation();
        HandleMouseNavigation();
        HandleSelection();
    }

    // On demande un tableau de BuildingCreationData
    public void ShowMenu(CreateBuilding zone, BuildingCreationData[] buildings)
    {
        currentZone = zone;

        gameObject.SetActive(true);
        isActive = true;

        SpawnButtons(buildings);

        currentIndex = -1;
        HighlightCurrent();

        playerMove = FindObjectOfType<CharMove>();
        if (playerMove != null)
        {
            playerMove.canMove = false;
            playerMove.ForceIdle();
        }

        Time.timeScale = 0.4f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void HideMenu()
    {
        ClearButtons();
        isActive = false;
        gameObject.SetActive(false);
        currentZone = null;

        if (playerMove != null)
            playerMove.canMove = true;

        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void SpawnButtons(BuildingCreationData[] buildings)
    {
        ClearButtons();

        int count = buildings.Length;
        if (count == 0) return;

        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            GameObject go = Instantiate(buttonPrefab, contentParent);

            // On récupère le composant CreateButtonUI
            var ui = go.GetComponent<CreateButtonUI>();
            ui.Setup(buildings[i]);

            RectTransform rt = go.GetComponent<RectTransform>();

            float angle = i * angleStep;
            float rad = angle * Mathf.Deg2Rad;

            Vector2 pos = new Vector2(
                Mathf.Cos(rad),
                Mathf.Sin(rad)
            ) * wheelRadius;

            rt.anchoredPosition = pos;

            buttons.Add(ui);
        }
    }

    void ClearButtons()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        buttons.Clear();
    }

    void HandleNavigation()
    {
        if (Gamepad.current == null) return;

        Vector2 stick = Gamepad.current.leftStick.ReadValue();

        if (stick.magnitude < deadZone)
        {
            if (currentIndex != -1)
            {
                currentIndex = -1;
                HighlightCurrent();
            }
            return;
        }

        float angle = Mathf.Atan2(stick.y, stick.x) * Mathf.Rad2Deg;

        if (angle < 0)
            angle += 360f;

        int index = Mathf.RoundToInt(angle / (360f / buttons.Count)) % buttons.Count;

        if (index != currentIndex)
        {
            currentIndex = index;
            HighlightCurrent();
        }
    }

    void HandleMouseNavigation()
    {
        if (!Input.mousePresent) return;

        for (int i = 0; i < buttons.Count; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                buttons[i].GetComponent<RectTransform>(),
                Input.mousePosition,
                null))
            {
                if (currentIndex != i)
                {
                    currentIndex = i;
                    HighlightCurrent();
                }
                break;
            }
        }
    }

    void HandleSelection()
    {
        bool released = false;

        // On garde les mêmes touches : Nord ou E
        if (Gamepad.current != null && Gamepad.current.buttonNorth.wasReleasedThisFrame)
            released = true;

        if (Keyboard.current != null && Keyboard.current.eKey.wasReleasedThisFrame)
            released = true;

        if (!released) return;

        if (currentIndex >= 0 && currentIndex < buttons.Count)
        {
            var selectedBuilding = buttons[currentIndex].buildingData;

            // On vérifie qu'on a l'argent
            if (playerMoney != null && playerMoney.Spend(selectedBuilding.cost))
            {
                // On appelle Build() sur notre zone
                currentZone.Build(selectedBuilding);
            }
            else
            {
                floatingMessage.Show("Pas assez d'argent pour cet achat!");
                HideMenu();
                return;
            }
        }

        HideMenu();
    }

    void HighlightCurrent()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].SetSelected(i == currentIndex);
        }
    }
}