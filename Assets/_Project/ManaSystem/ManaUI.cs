using UnityEngine;
using UnityEngine.UI;

public class ManaUI : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Le Slider UI qui servira de barre de mana")]
    public Slider manaSlider;
    
    [Tooltip("Référence au script ManaSystem du joueur")]
    public ManaSystem playerManaSystem;

    void Start()
    {
        if (playerManaSystem != null && manaSlider != null)
        {
            manaSlider.maxValue = playerManaSystem.maxMana;
            manaSlider.value = playerManaSystem.currentMana;
        }
    }

    void Update()
    {
        if (playerManaSystem != null && manaSlider != null)
        {
            manaSlider.maxValue = playerManaSystem.maxMana;
            manaSlider.value = playerManaSystem.currentMana;
        }
    }
}