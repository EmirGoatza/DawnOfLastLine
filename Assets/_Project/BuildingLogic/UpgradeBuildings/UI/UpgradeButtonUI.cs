using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButtonUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text takenCountText;

    public BuildingUpgradeData upgradeData;

    public void Setup(BuildingUpgradeData data, UpgradeBuilding building)
    {
        upgradeData = data;
        background.sprite = data.icon;
        titleText.text = data.upgradeName;
        descriptionText.text = data.description;
        descriptionText.fontSize = 24;
        costText.text = data.cost.ToString();


        //TODO: éventuellement modifier le texte pour afficher concrètement ce que fait l'upgrade,
        // Genre pour le nombre de troupes, dire que ça fait spawn déjà N troupes
        if (upgradeData.effect.GetType() != typeof(AnnulerUpgradeEffect) &&
            upgradeData.effect.GetType() != typeof(ReventeUpgradeEffect))
        {
            UpdateTakenCount(building);
        }
        else
        {
            takenCountText.text = "";
        }
    }

    public void SetSelected(bool selected)
    {
        float alpha = selected ? 1f : 0.35f;

        background.color = new Color(background.color.r, background.color.g, background.color.b, alpha);
        titleText.color = new Color(titleText.color.r, titleText.color.g, titleText.color.b, alpha);
        descriptionText.color = new Color(descriptionText.color.r, descriptionText.color.g, descriptionText.color.b, alpha);
        costText.color = new Color(costText.color.r, costText.color.g, costText.color.b, alpha);
    }

    public void UpdateTakenCount(UpgradeBuilding building)
    {
        int taken = building.GetUpgradeCount(upgradeData);
        takenCountText.text = $"Pris {taken} fois";
    }
}
