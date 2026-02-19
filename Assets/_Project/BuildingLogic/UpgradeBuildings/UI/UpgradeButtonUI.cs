using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButtonUI : MonoBehaviour
{
    [SerializeField] private Image background; 
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    
    public BuildingUpgradeData upgradeData;

    public void Setup(BuildingUpgradeData data)
    {
        upgradeData = data;
        background.sprite = data.icon;
        titleText.text = data.upgradeName;
        descriptionText.text = data.description;
        descriptionText.fontSize = 24;
        costText.text = data.cost.ToString();
    }

    public void SetSelected(bool selected)
    {
        float alpha = selected ? 1f : 0.35f;

        background.color = new Color(background.color.r, background.color.g, background.color.b, alpha);
        titleText.color = new Color(titleText.color.r, titleText.color.g, titleText.color.b, alpha);
        descriptionText.color = new Color(descriptionText.color.r, descriptionText.color.g, descriptionText.color.b, alpha);
        costText.color = new Color(costText.color.r, costText.color.g, costText.color.b, alpha);
    }
}
