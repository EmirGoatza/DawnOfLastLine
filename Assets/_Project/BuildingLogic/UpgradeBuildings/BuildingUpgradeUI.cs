using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BuildingUpgradeUI : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button firstSelectedButton;
    
    private SpawnBuilding currentBuilding;

    public void OpenMenu(SpawnBuilding building)
    {
        currentBuilding = building;
        menuPanel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
    }

    public void UpgradeLimit()
    {
        if (currentBuilding != null)
        {
            currentBuilding.limit += 5;
            CloseMenu();
        }
    }
}