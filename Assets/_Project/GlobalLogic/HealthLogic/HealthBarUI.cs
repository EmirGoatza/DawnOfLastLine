using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Vector3 offset = new Vector3(0, 5f, 0); 
    
    [Header("Status Effects")]
    [SerializeField] private Image burningIcon; 
    [SerializeField] private Image wetIcon;     

    private Health healthComponent;
    private ElementHandler elementHandler;
    private Transform targetTransform;
    private Transform mainCameraTransform;

    void Awake()
    {
        healthComponent = GetComponentInParent<Health>();
        elementHandler = GetComponentInParent<ElementHandler>();

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
        
        if (healthComponent != null)
        {
            targetTransform = healthComponent.transform;
            healthComponent.OnHealthChanged.AddListener(UpdateSlider);
            PositionAboveParent();
        }
    }

    void Start()
    {
        if (healthComponent != null)
        {
            UpdateSlider(healthComponent.CurrentHealth, healthComponent.MaxHealth);
        }
    }

    void LateUpdate()
    {
        if (targetTransform != null)
        {
            PositionAboveParent();
            RotateTowardsCamera();
        }
        UpdateStatusIcons();
    }

    private void UpdateStatusIcons()
    {
        if (elementHandler != null)
        {
            float fireBuildup = elementHandler.GetBuildupPercentage(ElementStates.ElementType.Fire);
            UpdateIconState(burningIcon, fireBuildup, elementHandler.isBurning);

            float waterBuildup = elementHandler.GetBuildupPercentage(ElementStates.ElementType.Water);
            UpdateIconState(wetIcon, waterBuildup, elementHandler.isWet);
        }
    }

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

    private void PositionAboveParent()
    {
        transform.position = targetTransform.position + offset;
    }

    private void RotateTowardsCamera()
    {
        if (mainCameraTransform != null)
        {
            transform.LookAt(transform.position + mainCameraTransform.forward);
        }
    }

    private void UpdateSlider(float current, float max)
    {
        slider.maxValue = max;
        slider.value = current;
    }

    void OnDestroy()
    {
        if (healthComponent != null)
        {
            healthComponent.OnHealthChanged.RemoveListener(UpdateSlider);
        }
    }
}