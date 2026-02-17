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

    [Header("─── Progression XP ──────────────────────────")]
    [Tooltip("XP nécessaire pour chaque niveau : index 0 = niveau 1→2, index 1 = niveau 2→3, etc.")]
    public int[] xpPerLevel = { 100, 250, 500, 900, 1400, 2000, 2700, 3500, 4500, 6000 };

    [Tooltip("Points de compétence gagnés à chaque niveau (même indexation)")]
    public int[] skillPointsPerLevel = { 2, 2, 3, 3, 3, 4, 4, 4, 5, 5 };

    /// <summary>
    /// Retourne l'XP total nécessaire pour atteindre un niveau donné.
    /// </summary>
    public int GetXPRequiredForLevel(int level)
    {
        if (level <= 1) return 0;
        int total = 0;
        for (int i = 0; i < level - 1 && i < xpPerLevel.Length; i++)
            total += xpPerLevel[i];
        return total;
    }

    /// <summary>
    /// Retourne l'XP nécessaire pour passer du niveau actuel au suivant.
    /// </summary>
    public int GetXPToNextLevel(int currentLevel)
    {
        int idx = currentLevel - 1;
        if (idx < 0 || idx >= xpPerLevel.Length) return int.MaxValue; // niveau max
        return xpPerLevel[idx];
    }

    /// <summary>
    /// Points de compétence gagnés en passant au niveau `newLevel`.
    /// </summary>
    public int GetSkillPointsForLevel(int newLevel)
    {
        int idx = newLevel - 2; // le gain est obtenu en atteignant le niveau
        if (idx < 0 || idx >= skillPointsPerLevel.Length) return 1;
        return skillPointsPerLevel[idx];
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
