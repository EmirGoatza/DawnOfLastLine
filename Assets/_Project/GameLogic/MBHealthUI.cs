using UnityEngine;
using TMPro; // Requis pour utiliser TextMeshPro

public class MBHealthUI : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Le script Health de l'entité à suivre")]
    [SerializeField] private Health healthTarget;
    
    [Tooltip("Le composant TextMeshPro qui affichera le pourcentage")]
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Paramètres de Couleur")]
    [SerializeField] public Color highHealthColor = Color.green;
    [SerializeField] public Color mediumHealthColor = new Color(1f, 0.5f, 0f); // Orange
    [SerializeField] public Color lowHealthColor = Color.red;

    [Header("Seuils de pourcentage")]
    [Range(0f, 100f)] [SerializeField] private float mediumThreshold = 60f;
    [Range(0f, 100f)] [SerializeField] private float lowThreshold = 30f;

    private void OnEnable()
    {
        // On s'abonne à l'événement quand l'UI est activée
        if (healthTarget != null)
        {
            healthTarget.OnHealthChanged.AddListener(UpdateUI);
        }
    }

    private void OnDisable()
    {
        // On se désabonne quand l'UI est désactivée pour éviter les fuites de mémoire
        if (healthTarget != null)
        {
            healthTarget.OnHealthChanged.RemoveListener(UpdateUI);
        }
    }

    private void Start()
    {
        // Initialisation de l'affichage au lancement du jeu
        if (healthTarget != null)
        {
            UpdateUI(healthTarget.CurrentHealth, healthTarget.MaxHealth);
        }
    }

    /// <summary>
    /// Met à jour le texte et sa couleur. Appelée automatiquement quand la vie change.
    /// </summary>
    private void UpdateUI(float currentHealth, float maxHealth)
    {
        if (healthText == null || maxHealth <= 0) return;

        // 1. Calcul du pourcentage (de 0 à 100)
        float percentage = (currentHealth / maxHealth) * 100f;

        // 2. Mise à jour du texte (on arrondit à l'entier pour que ce soit plus propre)
        healthText.text = $"<mark=#C5C3BD> {Mathf.CeilToInt(percentage)}%  </mark>";

        // 3. Changement de la couleur en fonction des seuils
        if (percentage > mediumThreshold)
        {
            healthText.color = highHealthColor;
        }
        else if (percentage > lowThreshold)
        {
            healthText.color = mediumHealthColor;
        }
        else
        {
            healthText.color = lowHealthColor;
        }
    }
}