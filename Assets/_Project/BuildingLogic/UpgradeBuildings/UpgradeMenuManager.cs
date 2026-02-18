using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class UpgradeMenuManager : MonoBehaviour
{
    public static UpgradeMenuManager Instance;

    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private float inputCooldown = 0.2f;

    private List<UpgradeButtonUI> buttons = new();
    private UpgradeBuilding currentBuilding;

    private int currentIndex = 0;
    private float lastInputTime;
    private bool stickInUse = false;
    private bool isActive = false;

    void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isActive) return;

        HandleNavigation();
        HandleSelection();
    }

    public void ShowMenu(UpgradeBuilding building, BuildingUpgradeData[] upgrades)
    {
        currentBuilding = building;

        gameObject.SetActive(true);
        isActive = true;

        SpawnButtons(upgrades);

        currentIndex = 0;
        HighlightCurrent();
    }

    public void HideMenu()
    {
        ClearButtons();
        isActive = false;
        gameObject.SetActive(false);
        currentBuilding = null;
    }

    void SpawnButtons(BuildingUpgradeData[] upgrades)
    {
        ClearButtons();

        foreach (var upgrade in upgrades)
        {
            GameObject go = Instantiate(buttonPrefab, contentParent);
            var ui = go.GetComponent<UpgradeButtonUI>();
            ui.Setup(upgrade);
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
        if (Time.time - lastInputTime < inputCooldown) return;

        float move = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) move = -1;
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) move = 1;
        }

        if (Gamepad.current != null)
        {
            float stick = Gamepad.current.leftStick.y.ReadValue();

            if (!stickInUse && Mathf.Abs(stick) > 0.5f)
            {
                move = stick < 0 ? 1 : -1;
                stickInUse = true;
            }
            else if (Mathf.Abs(stick) < 0.2f)
            {
                stickInUse = false;
            }
        }

        if (move != 0)
        {
            currentIndex = Mathf.Clamp(currentIndex + (int)move, 0, buttons.Count - 1);
            HighlightCurrent();
            lastInputTime = Time.time;
        }
    }

    void HandleSelection()
    {
        bool validate =
            (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame);

        if (validate && buttons.Count > 0)
        {
            var selectedUpgrade = buttons[currentIndex].upgradeData;
            currentBuilding.ApplyUpgrade(selectedUpgrade);
        }
    }

    void HighlightCurrent()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].SetSelected(i == currentIndex);
        }
    }
}
