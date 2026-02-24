using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

[Serializable]
public class CrossElementUI
{
    public ElementStates.ElementType type;
    public Image iconImage;
    public TextMeshProUGUI costText;
    
    [HideInInspector] public Color baseColor; 
    [HideInInspector] public Coroutine blinkCoroutine;
    [HideInInspector] public RectTransform rectTransform;
}

public class CrossUI : MonoBehaviour
{
    [Header("Configuration de la Croix")]
    public CrossElementUI fireUI;
    public CrossElementUI waterUI;
    public CrossElementUI electricityUI;
    public CrossElementUI physicalUI;

    [Header("Feedback Achat Impossible")]
    public Color errorColor = Color.red;
    public float blinkDuration = 0.5f;

    [Header("Feedback Équipé / Non-Équipé")]
    public float activeScale = 1.3f;
    public float inactiveScale = 0.8f;
    public float activeAlpha = 1f;
    public float inactiveAlpha = 0.4f;

    [Header("Références")]
    public ElementHandler elementHandler;
    private PlayerProgressManager ppm;

    void Start()
    {
        ppm = PlayerProgressManager.Instance;

        // Assigne les types et récupère les composants
        InitializeUI(fireUI, ElementStates.ElementType.Fire);
        InitializeUI(waterUI, ElementStates.ElementType.Water);
        InitializeUI(electricityUI, ElementStates.ElementType.Electricity);
        InitializeUI(physicalUI, ElementStates.ElementType.Physical);

        // Abonnement aux événements
        if (ppm != null) ppm.OnSkillUnlocked += HandleSkillUnlocked;
        
        if (elementHandler != null) 
        {
            elementHandler.OnSkillPointError += TriggerRedBlink;
            elementHandler.OnElementChanged += UpdateActiveElement;
        }

        RefreshAllCosts();
        
        // Initialiser l'état visuel (taille/opacité) au lancement
        if (elementHandler != null)
        {
            UpdateActiveElement(elementHandler.GetElementType());
        }
    }

    void OnDestroy()
    {
        if (ppm != null) ppm.OnSkillUnlocked -= HandleSkillUnlocked;
        if (elementHandler != null) 
        {
            elementHandler.OnSkillPointError -= TriggerRedBlink;
            elementHandler.OnElementChanged -= UpdateActiveElement;
        }
    }

    private void InitializeUI(CrossElementUI ui, ElementStates.ElementType type)
    {
        ui.type = type;
        if (ui.iconImage != null)
        {
            ui.baseColor = ui.iconImage.color;
            ui.baseColor.a = 1f; // On sauvegarde la couleur de base sans transparence
            ui.rectTransform = ui.iconImage.GetComponent<RectTransform>();
        }
    }

    private void HandleSkillUnlocked(SkillType skill)
    {
        RefreshAllCosts();
    }

    public void RefreshAllCosts()
    {
        if (ppm == null) return;

        UpdateElementCost(fireUI, SkillType.Fire);
        UpdateElementCost(waterUI, SkillType.Water);
        UpdateElementCost(electricityUI, SkillType.Electricity);
        
        if (physicalUI.costText != null) physicalUI.costText.gameObject.SetActive(false);
    }

    private void UpdateElementCost(CrossElementUI ui, SkillType skillType)
    {
        if (ui.costText == null) return;

        bool isUnlocked = ppm.IsUnlocked(skillType);
        
        if (isUnlocked)
        {
            ui.costText.gameObject.SetActive(false);
        }
        else
        {
            ui.costText.gameObject.SetActive(true);
            ui.costText.text = ppm.GetCost(skillType).ToString();
        }
    }

    private void UpdateActiveElement(ElementStates.ElementType activeType)
    {
        SetElementActiveState(fireUI, activeType == fireUI.type);
        SetElementActiveState(waterUI, activeType == waterUI.type);
        SetElementActiveState(electricityUI, activeType == electricityUI.type);
        SetElementActiveState(physicalUI, activeType == physicalUI.type);
    }

    private void SetElementActiveState(CrossElementUI ui, bool isActive)
    {
        if (ui.iconImage == null || ui.rectTransform == null) return;

        // Gestion de la taille
        float targetScale = isActive ? activeScale : inactiveScale;
        ui.rectTransform.localScale = new Vector3(targetScale, targetScale, 1f);

        // Gestion de la transparence (Seulement si on n'est pas en train de clignoter)
        if (ui.blinkCoroutine == null)
        {
            Color color = ui.baseColor;
            color.a = isActive ? activeAlpha : inactiveAlpha;
            ui.iconImage.color = color;
        }
    }

    public void TriggerRedBlink(ElementStates.ElementType type)
    {
        CrossElementUI targetUI = GetUIForElement(type);
        
        if (targetUI != null && targetUI.iconImage != null)
        {
            if (targetUI.blinkCoroutine != null) StopCoroutine(targetUI.blinkCoroutine);
            targetUI.blinkCoroutine = StartCoroutine(BlinkRoutine(targetUI));
        }
    }

    private CrossElementUI GetUIForElement(ElementStates.ElementType type)
    {
        switch (type)
        {
            case ElementStates.ElementType.Fire: return fireUI;
            case ElementStates.ElementType.Water: return waterUI;
            case ElementStates.ElementType.Electricity: return electricityUI;
            case ElementStates.ElementType.Physical: return physicalUI;
            default: return null;
        }
    }

    private IEnumerator BlinkRoutine(CrossElementUI ui)
    {
        // On calcule quelle devrait être sa transparence actuelle pour y retourner doucement
        bool isActive = (elementHandler != null && elementHandler.GetElementType() == ui.type);
        Color targetColor = ui.baseColor;
        targetColor.a = isActive ? activeAlpha : inactiveAlpha;

        ui.iconImage.color = errorColor;
        float elapsed = 0f;

        while (elapsed < blinkDuration)
        {
            elapsed += Time.deltaTime;
            ui.iconImage.color = Color.Lerp(errorColor, targetColor, elapsed / blinkDuration);
            yield return null;
        }

        ui.iconImage.color = targetColor;
        ui.blinkCoroutine = null; // On libère la coroutine
    }
}