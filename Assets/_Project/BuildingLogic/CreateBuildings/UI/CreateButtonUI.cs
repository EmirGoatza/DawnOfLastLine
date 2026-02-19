using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreateButtonUI : MonoBehaviour
{
    [SerializeField] private Image background; 
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    
    // On stocke les données du bâtiment à créer
    public BuildingCreationData buildingData;

    public void Setup(BuildingCreationData data)
    {
        buildingData = data;
        
        // On remplit les éléments de l'UI avec les infos du ScriptableObject
        background.sprite = data.icon;
        titleText.text = data.buildingName;
        descriptionText.text = data.description;
        descriptionText.fontSize = 24;
        costText.text = data.cost.ToString();
    }

    public void SetSelected(bool selected)
    {
        // Change l'opacité (alpha) selon si le bouton est sélectionné ou non
        float alpha = selected ? 1f : 0.35f;

        background.color = new Color(background.color.r, background.color.g, background.color.b, alpha);
        titleText.color = new Color(titleText.color.r, titleText.color.g, titleText.color.b, alpha);
        descriptionText.color = new Color(descriptionText.color.r, descriptionText.color.g, descriptionText.color.b, alpha);
        costText.color = new Color(costText.color.r, costText.color.g, costText.color.b, alpha);
    }
}