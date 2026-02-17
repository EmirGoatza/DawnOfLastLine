using UnityEngine;
using UnityEngine.EventSystems;

public class UpgradeMenuManager : MonoBehaviour
{
    public static UpgradeMenuManager Instance;
    [SerializeField] private GameObject firstButtonSelected;

    void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public void ShowMenu()
    {
        if (gameObject.activeSelf) return;

        gameObject.SetActive(true);
        if (firstButtonSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButtonSelected);
        }
    }

    public void HideMenu()
    {
        if (!gameObject.activeSelf) return;

        gameObject.SetActive(false);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}