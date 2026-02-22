using UnityEngine;

/// <summary>
/// Configuration des compétences débloquables.
/// Crée un asset via : clic droit > Create > XPSystem > SkillConfig
/// Tous les coûts sont ajustable directement dans l'Inspector Unity.
/// </summary>
[CreateAssetMenu(fileName = "SkillConfig", menuName = "XPSystem/SkillConfig")]
public class SkillConfig : ScriptableObject
{
    [Header("─── Éléments ───────────────────────────────")]
    public SkillEntry fire        = new SkillEntry("Élément Feu",         5);
    public SkillEntry water       = new SkillEntry("Élément Eau",         5);
    public SkillEntry electricity = new SkillEntry("Élément Électricité", 5);

    [Header("─── Attaques Feu ─────────────────────────────")]
    public SkillEntry fireSpecial1 = new SkillEntry("Boule de Feu",  3);
    public SkillEntry fireSpecial2 = new SkillEntry("Éruption",      4);

    [Header("─── Attaques Eau ─────────────────────────────")]
    public SkillEntry waterSpecial1 = new SkillEntry("Tsunami",      3);
    public SkillEntry waterSpecial2 = new SkillEntry("Vague de Glace", 4);

    [Header("─── Attaques Électricité ──────────────────────")]
    public SkillEntry electricitySpecial1 = new SkillEntry("Éclair",   3);
    public SkillEntry electricitySpecial2 = new SkillEntry("Tempête",  4);

    [Header("─── Progression XP Infinie ──────────────────")]
    [Tooltip("XP de base requise pour le premier niveau")]
    public int baseXpRequired = 100;

    [Tooltip("Montant d'XP supplémentaire requis à chaque niveau")]
    public int xpIncreasePerLevel = 25;

    // NOUVEAU NOM ici pour régler le bug d'Unity
    [Tooltip("Points de compétence fixes gagnés à chaque niveau")]
    public int pointsGagnesParNiveau = 2;

    /// <summary>
    /// Retourne l'XP total nécessaire depuis le début pour atteindre un niveau donné.
    /// </summary>
    public int GetXPRequiredForLevel(int level)
    {
        if (level <= 1) return 0;
        int n = level - 1;
        return (n * baseXpRequired) + (n * (n - 1) / 2) * xpIncreasePerLevel;
    }

    /// <summary>
    /// Retourne l'XP nécessaire pour passer du niveau actuel au suivant.
    /// </summary>
    public int GetXPToNextLevel(int currentLevel)
    {
        return baseXpRequired + (currentLevel - 1) * xpIncreasePerLevel;
    }

    /// <summary>
    /// Points de compétence gagnés en passant au niveau `newLevel`.
    /// </summary>
    public int GetSkillPointsForLevel(int newLevel)
    {
        // On retourne la nouvelle variable propre
        return pointsGagnesParNiveau;
    }
}

/// <summary>
/// Entrée de compétence : nom affiché + coût en points.
/// </summary>
[System.Serializable]
public class SkillEntry
{
    public string displayName;
    public int    cost;

    public SkillEntry(string name, int cost)
    {
        this.displayName = name;
        this.cost        = cost;
    }
}
