using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image fillImage;
    [SerializeField] private Color fullHealthColor = Color.green;
    [SerializeField] private Color zeroHealthColor = Color.red;
    [SerializeField] private TMPro.TextMeshProUGUI healthText;
    [SerializeField] private bool showHealthText = true;

    [Header("Status Effects")]
    [SerializeField] private ElementHandler playerElementHandler;
    [SerializeField] private Image burningIcon; 
    [SerializeField] private Image wetIcon;     

    void Start()
    {
        if (playerHealth != null)
        {
            UpdateSlider(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            playerHealth.OnHealthChanged.AddListener(UpdateSlider);
        }
        if (healthText != null)
        {
            healthText.gameObject.SetActive(showHealthText);
        }
    }

    void Update()
    {
        UpdateStatusIcons();
    }

    private void UpdateStatusIcons()
    {
        if (playerElementHandler != null)
        {
            float fireBuildup = playerElementHandler.GetBuildupPercentage(ElementStates.ElementType.Fire);
            UpdateIconState(burningIcon, fireBuildup, playerElementHandler.isBurning);

            float waterBuildup = playerElementHandler.GetBuildupPercentage(ElementStates.ElementType.Water);
            UpdateIconState(wetIcon, waterBuildup, playerElementHandler.isWet);
        }
    }

    // --- Nouvelle méthode pour gérer l'opacité et le remplissage ---
    private void UpdateIconState(Image icon, float buildup, bool isActive)
    {
        if (icon == null) return;

        if (isActive)
        {
            icon.enabled = true;
            icon.fillAmount = buildup;
            SetAlpha(icon, 1f);
        }
        else if (buildup > 0f)
        {
            icon.enabled = true;
            icon.fillAmount = buildup;
            SetAlpha(icon, 0.4f);
        }
        else
        {
            icon.enabled = false;
        }
    }

    private void SetAlpha(Image img, float alpha)
    {
        Color color = img.color;
        color.a = alpha;
        img.color = color;
    }

    private void UpdateSlider(float current, float max)
    {
        slider.maxValue = max;
        slider.value = current;
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (showHealthText && healthText != null)
        {
            healthText.text = $"{playerHealth.CurrentHealth:0.##}/{playerHealth.MaxHealth:0.##}";
        }
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(UpdateSlider);
        }
    }
}